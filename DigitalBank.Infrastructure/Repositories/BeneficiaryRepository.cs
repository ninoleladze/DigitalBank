using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class BeneficiaryRepository : Repository<Beneficiary>, IBeneficiaryRepository
    {
        public BeneficiaryRepository(AppDbContext db) : base(db) { }

        public List<Beneficiary> GetByOwnerId(int ownerId) =>
            _db.Beneficiaries
                .Include(b => b.BeneficiaryUser)
                .Where(b => b.OwnerId == ownerId && !b.IsDeleted)
                .ToList();

        public override Beneficiary? GetById(int id) =>
            _db.Beneficiaries.Include(b => b.BeneficiaryUser).FirstOrDefault(b => b.Id == id && !b.IsDeleted);

        public bool Exists(int ownerId, int beneficiaryUserId) =>
            _db.Beneficiaries.Any(b => b.OwnerId == ownerId && b.BeneficiaryUserId == beneficiaryUserId && !b.IsDeleted);
    }
}
