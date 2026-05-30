type TransactionStatus = "Pending" | "Success" | "Failure" | "Reject";

export interface DepositPayload {
  Amount: number;
  PaymentAddress: string;
  PaymentMethod: string;
  ImageUrl: string | File;
}

export interface WithdrawPaymentPayload {
  Amount: number;
  PaymentMethod: string;
  PaymentAddress: string;
}

export interface TransferPayload {
  amount: number;
  transferFrom: string;
  transferTo: string;
}

export interface TransactionTypeRecord {
  Id: string;
  PlayerId: string;
  TransactionType: TransactionType;
  Amount: number;
  Status: TransactionStatus;
  TransactionTime: Date;
  Evident: null;
  PaymentMethod: string;
  PaymentAddress: string;
  CreatedAt: Date;
  UpdatedAt: Date;
  AgentId?: string;
}

export interface PlayerTransactionAmount {
  Username: string;
  Name: string;
  InvitationId: string; // UUID
  Password: string; // Encrypted
  PasswordSalt: string;
  FundPassword: string;
  LastLoginAt: string; // ISO timestamp
  FailedLoginAttempts: number;
  IsLocked: boolean;
  LockoutEnd: string | null;
  Status: number;
  Transfer: boolean;
  Id: string; // UUID
  CreatedAt: string; // ISO timestamp
  transactions: TransactionTypeRecord[];
}
