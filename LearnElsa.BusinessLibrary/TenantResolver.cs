using Csla;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    public class TenantResolver(ApplicationContext appCtx, IDataPortal<TenantInfo> portal) : ITenantResolver<TenantInfo>
    {
        private TenantInfo? _tenant;

        public async Task<TenantInfo?> GetTenantAsync()
        {
            if (_tenant == null)
            {
                var user = appCtx.Principal;
                if (user != null && user.Identity?.IsAuthenticated == true)
                {
                    var claim = user.FindFirst("TenantId");
                    if (claim != null)
                    {
                        _tenant = await portal.FetchAsync(claim.Value);
                    }
                }
            }
            return _tenant;
        }
    }
}
