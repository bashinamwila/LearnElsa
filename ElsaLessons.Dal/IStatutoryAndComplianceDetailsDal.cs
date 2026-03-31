using System.Threading.Tasks;

namespace ElsaLessons.Dal
{
    public interface IStatutoryAndComplianceDetailsDal
    {
        Task<StatutoryAndComplianceDetailsDto> FetchAsync(string organisationId);
        Task InsertAsync(StatutoryAndComplianceDetailsDto data);
        Task UpdateAsync(StatutoryAndComplianceDetailsDto data);
        Task DeleteAsync(string organisationId);
    }
}
