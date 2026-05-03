namespace DigitalBank.Application.DTOs.Support
{
    public class GetMessageDto
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public bool IsFromAgent { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
