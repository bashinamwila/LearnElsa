using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LearnElsa.DalSqlite
{
    public class OrganisationDal : IOrganisationDal
    {
        private readonly LearnElsaDbContext _ctx;

        public OrganisationDal(LearnElsaDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<OrganisationDto> FetchAsync(string tenantId)
        {
            var entity = await _ctx.Organisations.AsNoTracking().FirstOrDefaultAsync(x => x.TenantId == tenantId);
            if (entity == null) return null!;

            return new OrganisationDto
            {
                OrganisationId = entity.TenantId,
                OrganisationName = entity.OrganisationName,
                TimeStamp = entity.TimeStamp
            };
        }
    }
}
