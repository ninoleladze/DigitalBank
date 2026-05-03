export interface GetLoanDto {
  id: number;
  loanType: string;
  loanStatus: string;
  principalAmount: number;
  interestRate: number;
  termMonths: number;
  monthlyPayment: number;
  totalAmount: number;
  remainingBalance: number;
  startDate?: string;
  endDate?: string;
  createdAt: string;
}

export interface GetLoanPaymentDto {
  id: number;
  loanId: number;
  amount: number;
  paidAt: string;
}
