using System.Threading.Tasks;

namespace ElsaLessons.Dal
{
    public interface IStatutoryAndComplianceDetailsDal
    {
        Task<StatutoryAndComplianceDetailsDto> FetchAsync();
        Task InsertAsync(StatutoryAndComplianceDetailsDto data);
        Task UpdateAsync(StatutoryAndComplianceDetailsDto data);
        Task DeleteAsync();
    }
}
