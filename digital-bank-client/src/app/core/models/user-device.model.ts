export interface GetUserDeviceDto {
  id: number;
  deviceName: string;
  deviceType: string;
  ipAddress?: string;
  isTrusted: boolean;
  lastLoginAt: string;
}
