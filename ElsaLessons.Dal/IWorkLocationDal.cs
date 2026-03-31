using System.Collections.Generic;
using System.Threading.Tasks;

namespace ElsaLessons.Dal
{
    public interface IWorkLocationDal
    {
        Task<WorkLocationDto> GetAsync(int id);
        Task<List<WorkLocationDto>> FetchAsync(string organisationId);
        Task<List<WorkLocationDto>> FetchAsync();
        Task InsertAsync(WorkLocationDto data);
        Task UpdateAsync(WorkLocationDto data);
        Task DeleteAsync(int id);
    }
}
