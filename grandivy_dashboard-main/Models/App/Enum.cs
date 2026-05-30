
namespace Grandivydashboard.Models.App;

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

public enum RoundStatus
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
    Withdrawal,
    Win,
    Lose,
    Player,
    Alert
}