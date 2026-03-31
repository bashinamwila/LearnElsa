using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    public interface ITenantResolver<T> where T : ITenantInfo
    {
        Task<T?> GetTenantAsync();
    }
}
