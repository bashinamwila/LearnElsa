using System.Threading.Tasks;

namespace ElsaLessons.Dal
{
    public interface IOrganisationDal
    {
        Task<OrganisationDto> FetchAsync(string organisationId);
    }
}
