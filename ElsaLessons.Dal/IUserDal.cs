using System.Threading.Tasks;

namespace ElsaLessons.Dal
{
    public interface IUserDal
    {
        Task<UserDto> GetAsync(string userName, string password);
    }
}
