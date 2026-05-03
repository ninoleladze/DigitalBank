using DigitalBank.Application.DTOs.Beneficiaries;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Beneficiaries
{
    public interface IBeneficiaryService
    {
        Result<GetBeneficiaryDto> AddBeneficiary(int userId, AddBeneficiaryDto req);
        Result<List<GetBeneficiaryDto>> GetMyBeneficiaries(int userId);
        Result<GetBeneficiaryDto> GetBeneficiaryById(int userId, int beneficiaryId);
        Result<string> RemoveBeneficiary(int userId, int beneficiaryId);
    }
}
