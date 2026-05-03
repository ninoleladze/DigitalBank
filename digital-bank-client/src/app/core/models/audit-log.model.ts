export interface GetAuditLogDto {
  id: number;
  action: string;
  ipAddress?: string;
  details?: string;
  createdAt: string;
}
