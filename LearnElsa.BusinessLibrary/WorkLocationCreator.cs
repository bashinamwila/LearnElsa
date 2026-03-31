using Csla;
using System;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    [Serializable]
    public partial class WorkLocationCreator : ReadOnlyBase<WorkLocationCreator>
    {
        public partial WorkLocation Result { get; private set; }

        [Fetch]
        private async Task FetchAsync([Inject] IChildDataPortal<WorkLocation> portal)
        {
            Result = await portal.CreateChildAsync();
        }
    }
}
