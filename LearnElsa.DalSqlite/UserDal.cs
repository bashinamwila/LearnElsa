using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LearnElsa.DalSqlite
{
    public class UserDal : IUserDal
    {
        private readonly LearnElsaDbContext _ctx;

        public UserDal(LearnElsaDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<UserDto> GetAsync(string userName, string password)
        {
            var query = from u in _ctx.Users.AsNoTracking()
                        join o in _ctx.Organisations.AsNoTracking() on u.TenantId equals o.TenantId
                        where u.UserName == userName && u.Password == password
                        select new UserDto
                        {
                            UserId = u.UserId,
                            UserName = u.UserName,
                            Password = u.Password,
                            TenantId = u.TenantId,
                            OrganisationName = o.OrganisationName
                        };

            return await query.FirstOrDefaultAsync() ?? null!;
        }
    }
}
