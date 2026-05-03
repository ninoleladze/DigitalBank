export interface GetAdminStatsDto {
  totalUsers: number;
  pendingKyc: number;
  totalAccounts: number;
  totalBalance: number;
  activeLoans: number;
  pendingLoans: number;
  totalLoanOutstanding: number;
  openTickets: number;
}

export interface GetAdminUserDto {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  role: string;
  isVerified: boolean;
  isKycVerified: boolean;
  accountCount: number;
  createdAt: string;
}

export interface GetAdminLoanDto {
  id: number;
  userId: number;
  userName: string;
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

export interface GetAdminTicketDto {
  id: number;
  userId: number;
  userName: string;
  ticketNumber: string;
  subject: string;
  category: string;
  ticketStatus: string;
  createdAt: string;
  resolvedAt?: string;
  messages: GetAdminMessageDto[];
}

export interface GetAdminMessageDto {
  id: number;
  message: string;
  isFromAgent: boolean;
  senderName: string;
  createdAt: string;
}
