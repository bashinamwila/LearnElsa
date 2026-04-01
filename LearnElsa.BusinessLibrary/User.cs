using Csla;
using ElsaLessons.Dal;
using System;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    [Serializable]
    public partial class User : ReadOnlyBase<User>
    {
        public partial string UserId { get; private set; }
        public partial string UserName { get; private set; }
        public partial string TenantId { get; private set; }
        public partial string OrganisationName { get; private set; }

        [Fetch]
        private async Task FetchAsync(string userName, string password, [Inject] IUserDal dal)
        {
            var dto = await dal.GetAsync(userName, password);
            if (dto != null)
            {
                UserId = dto.UserId;
                UserName = dto.UserName;
                TenantId = dto.TenantId;
                OrganisationName = dto.OrganisationName;
            }
        }
    }
}
