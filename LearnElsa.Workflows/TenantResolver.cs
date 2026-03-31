using Elsa.Common.Multitenancy;
using System.Threading.Tasks;

namespace LearnElsa.Workflows
{
    public class TenantResolver : ITenantResolver
    {
        private readonly LearnElsa.BusinessLibrary.ITenantResolver<LearnElsa.BusinessLibrary.TenantInfo> _tenantResolver;

        public TenantResolver(LearnElsa.BusinessLibrary.ITenantResolver<LearnElsa.BusinessLibrary.TenantInfo> tenantResolver)
        {
            _tenantResolver = tenantResolver;
        }

        public async Task<TenantResolverResult> ResolveAsync(TenantResolverContext context)
        {
            var tenant = await _tenantResolver.GetTenantAsync();
            if (tenant != null)
            {
                return new TenantResolverResult
                {
                    TenantId = tenant.Id
                };
            }

            return new TenantResolverResult();
        }
    }
}
