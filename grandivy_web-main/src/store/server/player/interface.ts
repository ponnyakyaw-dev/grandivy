type PlayerStatus = "Active" | "Banned" | "Pending" | "Inactive";

export interface CurrentPlayerType {
  "@odata.context": string;
  Id: string;
  Username: string;
  Name: string;
  FundPassword: string;
  CreatedAt: string;
  IsLocked: boolean;
  Status: PlayerStatus;
  Wallet: WalletType;
}

interface WalletType {
  Id: string;
  PlayerId: string;
  Balance: number;
  WalletAddress: string;
  CreatedAt: string;
}

export interface BettingAmount {
  data: number;
}

export interface PlayerActivityPayload {
  type: "Login" | "Logout";
  ipAddress: string;
}

export interface ModifyPasswordPayload {
  playerId: string;
  oldPassword: string;
  newPassword: string;
  confirmPassword: string;
}

export interface UpdatePlayer {
  Username?: string;
  Name?: string;
  FundPassword?: string;
  Status?: 0;
  WalletAddress?: string;
}

export interface UpdatePlayerWallet {
  walletAddress: string;
  walletId: string;
}
