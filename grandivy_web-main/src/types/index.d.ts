interface ApiResponse<T> {
  data: T;
  message: string;
}

interface ODataResponse<T> {
  "@odata.context"?: string;
  "@odata.count"?: number;
  "@odata.nextLink"?: string;
  value: T;
}

interface OdataUserResponse {
  "@odata.context": string;
  Username: string;
  Name: string;
  InvitationId: string;
  Password: string;
  PasswordSalt: string;
  FundPassword: string;
  LastLoginAt: string;
  FailedLoginAttempts: number;
  IsLocked: boolean;
  LockoutEnd: null;
  Status: 0;
  Transfer: false;
  Id: string;
  CreatedAt: string;
  Wallet: {
    PlayerId: string;
    Balance: number;
    WalletAddress: string;
    Id: string;
    CreatedAt: string;
  };
}

type TransactionType =
  | "Deposit"
  | "Withdrawal"
  | "Bet"
  | "Adjustment"
  | "Bonus"
  | "SystemError"
  | "TransferAmount";

type TransactionStatus = "Pending" | "Success" | "Failure" | "Reject";
