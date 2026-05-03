export interface GetStandingOrderDto {
  id: number;
  accountId: number;
  toAccountNumber: string;
  amount: number;
  description?: string;
  frequency: string;
  startDate: string;
  endDate?: string;
  nextRunDate: string;
  isActive: boolean;
}
