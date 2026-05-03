export interface GetAccountDto {
  id: number;
  accountNumber: string;
  iban: string;
  accountType: string;
  accountStatus: string;
  balance: number;
  currencyCode: string;
  openedAt: string;
}
