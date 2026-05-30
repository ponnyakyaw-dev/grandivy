type BetStatusEnum = "Win" | "Lose" | "Pending" | "Cancel";

type RoundStatus = "Pending" | "Completed";

export type GameRoomType = "all" | "specialNumber";

export interface GameDataType {
  Name: string;
  GameType: number;
  Status: number;
  Image: string;
  Id: string;
  CreatedAt: string;
  Rooms: RoomType[];
}

export interface RoomType {
  GameId: string;
  BalanceRequirement: string;
  MinBet: number;
  Name: string;
  Sort: number;
  Image: string;
  MaximumBettingAmount: number;
  Id: string;
  CreatedAt: string;
  Rounds?: GameRoundType[];
}

export interface RoomOdataType extends RoomType {
  "@odata.context": string;
}

export interface GameRoundType {
  StartTime: string;
  RoundNumber: number;
  RoomId: string;
  EndTime: string;
  DrawTime: string;
  Result: string;
  RoundStatus: RoundStatus;
  Id: string;
  CreatedAt: string;
  Room?: RoomType;
}

interface GameTablesType {
  SubRoomId: string;
  FirstLayoutName: string;
  FirstOdds: number;
  FirstRule: string;
  SecondLayoutName: string;
  SecondOdds: number;
  SecondRule: string;
  Sort: number;
  Id: string;
  CreatedAt: string;
  SubRoom: SubRoomType;
  // Rounds?: GameRoundType[];
}

export interface SubRoomType {
  RoomId: string;
  Name: string;
  Sort: number;
  GameRules: string;
  GameModel: string;
  Id: string;
  CreatedAt: string;
  GameRoomType: GameRoomType;
  GameTables?: GameTablesType[];
  Room?: RoomType;
}

export interface BetTypeForRecord {
  PlayerId: string;
  RoundId: string;
  GameTableName: string;
  BetRule: string;
  Amount: number;
  Odd: number;
  BetStatus: BetStatusEnum;
  Payout: number;
  Id: string;
  CreatedAt: string;
  SubRoom: SubRoomType;
  Round: GameRoundType;
}

export interface AllGameType {
  Id: string;
  Name: string;
  GameType: string;
  Status: string;
  Image: string;
}

export interface GameIdByType {
  "@odata.context": string;
  Name: string;
  GameType: number;
  Status: number;
  Image: string;
  Id: string;
  CreatedAt: string;
  Rooms: GameRoomById[];
}

export interface GameRoomById {
  GameId: string;
  BalanceRequirement: number;
  MinBet: number;
  Name: string;
  Sort: number;
  Image: string;
  Id: string;
  CreatedAt: string;
  MaximumBettingAmount: number;
}

export interface BettingRecordType {
  data: BetTypeForRecord[];
  count: number;
  totalBettingCount: number;
  totalWinAmount: number;
  totalAmount: number;
  totalLoseAmount: number;
  totalProfit: number;
}

export interface ParamsType {
  fromDate?: string;
  toDate?: string;
  page?: number;
  pageSize?: number;
}

export interface BettingGamePayload {
  PlayerId: string;
  RoundId: string;
  GameTableName: string;
  BetRule: string;
  Amount: number;
  Odd: number;
  SubRoomId: string;
}

export interface ODataRoomResponse {
  "@odata.context": string;
  "@odata.count": number;
  value: RoomType[];
}
