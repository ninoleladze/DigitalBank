export interface GetTransactionDto {
  id: number;
  referenceNumber: string;
  amount: number;
  currencyCode: string;
  transactionType: string;
  transactionStatus: string;
  description?: string;
  note?: string;
  processedAt?: string;
  createdAt: string;
}
