using Csla;
using System;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [Serializable]
    public class WorkLocationUpdater : CommandBase<WorkLocationUpdater>
    {
        [Execute]
        private async Task ExecuteAsync(WorkLocation location, [Inject] IChildDataPortal<WorkLocation> portal)
        {
            // CSLA.NET internally will know which method to call (insert or update)
            await portal.UpdateChildAsync(location);
        }
    }
}
