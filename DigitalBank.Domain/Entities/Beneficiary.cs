using DigitalBank.Domain.Common;

namespace DigitalBank.Domain.Entities
{
    public class Beneficiary : BaseEntity
    {
        public int OwnerId { get; set; }
        public int BeneficiaryUserId { get; set; }
        public string Nickname { get; set; }
        public string AccountNumber { get; set; }

        
        public User Owner { get; set; }
        public User BeneficiaryUser { get; set; }
    }
}
