namespace DigitalBank.Application.DTOs.Beneficiaries
{
    public class GetBeneficiaryDto
    {
        public int Id { get; set; }
        public string Nickname { get; set; }
        public string AccountNumber { get; set; }
        public string FullName { get; set; }
    }
}
