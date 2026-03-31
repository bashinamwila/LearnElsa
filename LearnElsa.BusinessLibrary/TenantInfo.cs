using Csla;
using ElsaLessons.Dal;
using System;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    [Serializable]
    public partial class TenantInfo : ReadOnlyBase<TenantInfo>, ITenantInfo
    {
        public partial string Id { get; private set; }
        public partial string Name { get; private set; }

        [Fetch]
        private async Task FetchAsync(string id, [Inject] IOrganisationDal dal)
        {
            var dto = await dal.FetchAsync(id);
            if (dto != null)
            {
                Id = dto.OrganisationId;
                Name = dto.OrganisationName;
            }
        }
    }
}
