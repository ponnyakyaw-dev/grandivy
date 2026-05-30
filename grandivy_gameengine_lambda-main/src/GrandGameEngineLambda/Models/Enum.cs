
namespace GrandGameEngineLambda.Models;

public enum PlayerStatus
{
    Active,
    Banned,
    Pending,
    Inactive
}

public enum GameType
{
    Odd,
    Even,
    Big,
    Small
}


public enum GameStatus
{
    Active,
    ComingSoon
}

public enum GameInstanceStatus
{
    Pending,
    Completed
}

public enum BetStatus
{
    Win,
    Lose,
    Pending,
    Cancel
}
public enum RoundStatus
{
    Pending,
    Completed
}


public enum TransactionType
{
    Deposit,
    Withdrawal,
    Bet,
    Adjustment,
    Bonus,
    SystemError,
    TransferAmount
}

public enum TransactionStatus
{
    Pending,
    Success,
    Failure,
    Reject
}

public enum WinableState
{
    Odd,
    Even,
    Big,
    Small
}

public enum NotificationType
{
    Deposit,
    Withdraw,
    Win,
    Lose,
    Player,
    Alert
}

public enum GameRoomType
{
    all,
    specialNumber
}