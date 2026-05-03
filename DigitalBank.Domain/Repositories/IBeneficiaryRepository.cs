using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface IBeneficiaryRepository : IRepository<Beneficiary>
    {
        List<Beneficiary> GetByOwnerId(int ownerId);
        bool Exists(int ownerId, int beneficiaryUserId);
    }
}
