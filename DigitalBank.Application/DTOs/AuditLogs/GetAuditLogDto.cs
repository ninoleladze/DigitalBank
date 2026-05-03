namespace DigitalBank.Application.DTOs.AuditLogs
{
    public class GetAuditLogDto
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public string? IpAddress { get; set; }
        public string? Details { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
