export interface GetCardDto {
  id: number;
  cardNumber: string;
  cardHolderName: string;
  cardType: string;
  cardStatus: string;
  expiryDate: string;
  dailyLimit: number;
  creditLimit?: number;
  isVirtual: boolean;
}
