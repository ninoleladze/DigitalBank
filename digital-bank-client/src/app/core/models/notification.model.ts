export interface GetNotificationDto {
  id: number;
  notificationType: string;
  title: string;
  message: string;
  isRead: boolean;
  readAt?: string;
  createdAt: string;
}
