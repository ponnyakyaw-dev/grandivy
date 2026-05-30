using System.Data;
using System.Globalization;
using System.Text.Json;
using Amazon.Lambda.Core;
using Microsoft.EntityFrameworkCore;
using GrandGameEngineLambda.Data;
using GrandGameEngineLambda.Models;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace GrandGameEngineLambda;

public class Function
{
    public void FunctionHandler(ILambdaContext lambdaContext)
    {
        lambdaContext.Logger.LogInformation("=== Lambda Function Started ===");
        lambdaContext.Logger.LogInformation($"Request ID: {lambdaContext.AwsRequestId}");
        lambdaContext.Logger.LogInformation($"Remaining Time: {lambdaContext.RemainingTime.TotalSeconds} seconds");

        string connectionString = Environment.GetEnvironmentVariable("GrandConnectionString")!.ToString();
        lambdaContext.Logger.LogInformation("Database connection string retrieved from environment variable");

        var optionsBuilder = new DbContextOptionsBuilder<DbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


        using var context = new DataContext(optionsBuilder.Options);
        lambdaContext.Logger.LogInformation("Database context initialized successfully");

        // Retrieve Round data
        lambdaContext.Logger.LogInformation("Querying pending rounds from database...");
        var rounds = context.Rounds.Where(r => r.RoundStatus == (int)RoundStatus.Pending)
                        .Include(r => r.Bets)
                            .ThenInclude(b => b.Player)
                                .ThenInclude(p => p.Wallet)
                        .Include(r => r.Room)
                            .ThenInclude(r => r.SubRooms)
                                .ThenInclude(sr => sr.GameTables)
                        .ToList();
        lambdaContext.Logger.LogInformation($"Found {rounds.Count} pending rounds to process");

        foreach (var round in rounds)
        {
            int pendingBets = 0, evaluatedBets = 0, skippedBets = 0;

            try
            {
                lambdaContext.Logger.LogInformation($"Processing Round ID: {round.Id}, Room ID: {round.RoomId}, Round Number: {round.RoundNumber}");
                lambdaContext.Logger.LogInformation($"Round Result: {round.Result}, Total Bets: {round.Bets.Count}");

                foreach (var bet in round.Bets)
                {
                    if (bet.BetStatus == BetStatus.Pending)
                    {
                        pendingBets++;
                        lambdaContext.Logger.LogInformation($"Evaluating Bet ID: {bet.Id}, Player ID: {bet.PlayerId}, Amount: {bet.Amount}, Odd: {bet.Odd}");

                        if (bet.BetRule == null)
                        {
                            lambdaContext.Logger.LogWarning($"Bet ID: {bet.Id} has null BetRule, skipping evaluation");
                            skippedBets++;
                            continue;
                        }

                        // Use BetRule and GameConfig from JSON files
                        var betRule = JsonSerializer.Deserialize<BetRule>(bet.BetRule);
                        lambdaContext.Logger.LogInformation($"Bet Rule deserialized: {bet.BetRule}");
                        // var gameRule = JsonSerializer.Deserialize<GameRule>(round.SubRoom.GameRules!);

                        // This is actual result from the round
                        var results = round.Result!.Split(',').Select(decimal.Parse).ToArray();
                        lambdaContext.Logger.LogInformation($"Round results parsed: [{string.Join(", ", results)}]");

                        // Replace placeholders in the rule with actual results
                        object[] objs = results.Cast<object>().ToArray();
                        string finalRule = string.Format(betRule!.Rule, objs);
                        lambdaContext.Logger.LogInformation($"Final evaluation rule: {finalRule}");

                        // Now evaluate the rule using DataTable.Compute
                        try
                        {
                            // Use DataTable.Compute to evaluate the finalRule
                            var table = new DataTable();
                            var result = table.Compute(finalRule, null);
                            var isWin = Convert.ToBoolean(result);

                            lambdaContext.Logger.LogInformation($"Bet ID: {bet.Id}, Evaluation Result: {finalRule} = {isWin}");

                            if (isWin)
                            {
                                decimal previousBalance = bet.Player.Wallet!.Balance;

                                //Update Wallet First
                                bet.Player.Wallet!.Balance -= bet.Amount;

                                // Update bet status to Win
                                bet.BetStatus = BetStatus.Win;
                                bet.Payout = bet.Amount * bet.Odd;

                                // Update player's wallet
                                bet.Player.Wallet!.Balance += bet.Payout;
                                context.Update(bet.Player.Wallet!);

                                lambdaContext.Logger.LogInformation($"BET WIN - Player ID: {bet.PlayerId}, Bet Amount: {bet.Amount}, Payout: {bet.Payout}, Previous Balance: {previousBalance}, New Balance: {bet.Player.Wallet!.Balance}");

                                //Create winning Transaction
                                var transaction = new Transaction
                                {
                                    Id = Guid.NewGuid(),
                                    PlayerId = bet.PlayerId,
                                    RelateId = bet.Id,
                                    TransactionType = TransactionType.Bet,
                                    Amount = bet.Payout,
                                    Status = TransactionStatus.Success,
                                    PaymentMethod = "System",
                                    PaymentAddress = "Internal",
                                    TransactionTime = DateTime.UtcNow
                                };
                                context.Transactions.Add(transaction);
                                lambdaContext.Logger.LogInformation($"Win transaction created: ID {transaction.Id}, Amount: {transaction.Amount}");

                            }
                            else
                            {
                                decimal previousBalance = bet.Player.Wallet!.Balance;

                                // Update bet status to Lose
                                bet.BetStatus = BetStatus.Lose;
                                // Update player's wallet
                                bet.Player.Wallet!.Balance -= bet.Amount;
                                context.Update(bet.Player.Wallet!);

                                lambdaContext.Logger.LogInformation($"BET LOSE - Player ID: {bet.PlayerId}, Bet Amount: {bet.Amount}, Previous Balance: {previousBalance}, New Balance: {bet.Player.Wallet!.Balance}");

                                // Create losing transaction record
                                var transaction = new Transaction
                                {
                                    Id = Guid.NewGuid(),
                                    PlayerId = bet.PlayerId,
                                    RelateId = bet.Id,
                                    TransactionType = TransactionType.Bet,
                                    Amount = -bet.Amount,
                                    Status = TransactionStatus.Success,
                                    PaymentMethod = "System",
                                    PaymentAddress = "Internal",
                                    TransactionTime = DateTime.UtcNow
                                };
                                context.Transactions.Add(transaction);
                                lambdaContext.Logger.LogInformation($"Lose transaction created: ID {transaction.Id}, Amount: {transaction.Amount}");

                            }

                            // Update the bet
                            context.Update(bet);
                            evaluatedBets++;
                            lambdaContext.Logger.LogInformation($"Bet ID: {bet.Id} successfully evaluated and updated");
                        }
                        catch (Exception ex)
                        {
                            lambdaContext.Logger.LogError($"Error evaluating rule for Bet ID: {bet.Id} - Error: {ex.Message}, StackTrace: {ex.StackTrace}");
                            skippedBets++;
                            continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lambdaContext.Logger.LogError($"Error processing round ID: {round.Id} - Error: {ex.Message}, StackTrace: {ex.StackTrace}");
                continue;
            }

            // Update round status to Completed if all bets are evaluated
            lambdaContext.Logger.LogInformation($"Round ID: {round.Id} Summary - Pending Bets: {pendingBets}, Evaluated: {evaluatedBets}, Skipped: {skippedBets}");

            round.RoundStatus = RoundStatus.Completed;
            round.EndTime = DateTime.UtcNow;
            context.Update(round);
            context.SaveChanges();

            lambdaContext.Logger.LogInformation($"Round ID: {round.Id} marked as Completed and saved to database");
        }

        lambdaContext.Logger.LogInformation("=== Starting New Round Creation Phase ===");

        var Rooms = context.Rooms
                        .Include(r => r.SubRooms)
                        .ToList();
        lambdaContext.Logger.LogInformation($"Found {Rooms.Count} rooms to process for new round creation");

        var runningNumber = context.RunningNumbers.Add(new RunningNumber
        {
            CreatedAt = DateTime.UtcNow
        });
        context.SaveChanges();
        lambdaContext.Logger.LogInformation($"Generated running number ID: {runningNumber.Entity.Id}");

        int roomsProcessed = 0, roundsCreated = 0, roomsSkipped = 0;

        foreach (var Room in Rooms)
        {
            //Check Room has SubRooms
            if (Room.SubRooms.Count != 0)
            {
                try
                {
                    lambdaContext.Logger.LogInformation($"Processing Room ID: {Room.Id}, Name: {Room.Name}, SubRooms Count: {Room.SubRooms.Count}");

                    if (Room.SubRooms.First().GameRules == null)
                    {
                        lambdaContext.Logger.LogWarning($"Room ID: {Room.Id} has null GameRules, skipping");
                        roomsSkipped++;
                        continue;
                    }

                    string[] subRoomResult = [];
                    var gameRule = JsonSerializer.Deserialize<GameRule>(Room.SubRooms.First().GameRules!);
                    lambdaContext.Logger.LogInformation($"Game rules for Room ID: {Room.Id} - TotalBalls: {gameRule!.TotalBalls}, Min: {gameRule.Min}, Max: {gameRule.Max}");

                    subRoomResult = new string[gameRule!.TotalBalls];
                    for (int i = 0; i < gameRule.TotalBalls; i++)
                    {
                        // Generate random number within the range
                        var randomNumber = new Random().Next(gameRule.Min, gameRule.Max);
                        subRoomResult[i] = randomNumber.ToString(CultureInfo.InvariantCulture);
                    }

                    string resultString = string.Join(",", subRoomResult);
                    lambdaContext.Logger.LogInformation($"Generated result for Room ID: {Room.Id}: [{resultString}]");

                    // Create new round with results
                    var newRound = new Round
                    {
                        Id = Guid.NewGuid(),
                        RoomId = Room.Id,
                        Result = subRoomResult.Length > 0 ? resultString : null,
                        RoundStatus = (int)RoundStatus.Pending,
                        StartTime = DateTime.UtcNow,
                        EndTime = DateTime.UtcNow.AddMinutes(5),
                        DrawTime = DateTime.UtcNow.AddMinutes(5),
                        RoundNumber = runningNumber.Entity.Id,
                    };
                    context.Rounds.Add(newRound);
                    roundsCreated++;
                    lambdaContext.Logger.LogInformation($"New Round created - ID: {newRound.Id}, Room ID: {Room.Id}, Round Number: {newRound.RoundNumber}, Result: {newRound.Result}");
                }
                catch (Exception ex)
                {
                    lambdaContext.Logger.LogError($"Error creating new round for Room ID: {Room.Id} - Error: {ex.Message}, StackTrace: {ex.StackTrace}");
                    roomsSkipped++;
                    continue;
                }
            }
            else
            {
                lambdaContext.Logger.LogWarning($"Room ID: {Room.Id} has no SubRooms, skipping");
                roomsSkipped++;
            }

            roomsProcessed++;
            context.SaveChanges();
        }

        lambdaContext.Logger.LogInformation($"New Round Creation Summary - Rooms Processed: {roomsProcessed}, Rounds Created: {roundsCreated}, Rooms Skipped: {roomsSkipped}");

        lambdaContext.Logger.LogInformation("=== Lambda Function Completed Successfully ===");
        lambdaContext.Logger.LogInformation($"Total Execution Time: {30 - lambdaContext.RemainingTime.TotalSeconds} seconds");
    }
}
