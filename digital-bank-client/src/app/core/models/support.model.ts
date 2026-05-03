export interface GetTicketDto {
  id: number;
  ticketNumber: string;
  subject: string;
  category: string;
  ticketStatus: string;
  createdAt: string;
  resolvedAt?: string;
  messages: GetMessageDto[];
}

export interface GetMessageDto {
  id: number;
  message: string;
  isFromAgent: boolean;
  createdAt: string;
}
