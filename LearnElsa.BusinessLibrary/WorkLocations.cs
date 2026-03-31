using Csla;
using ElsaLessons.Dal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [Serializable]
    public class WorkLocations :
        BusinessListBase<WorkLocations, WorkLocation>
    {
        [Create]
        [RunLocal]
        private void Create() { }

        [Fetch]
        private async Task FetchAsync(string organisationId, [Inject] IWorkLocationDal dal,
            [Inject] IChildDataPortal<WorkLocation> portal)
        {
            var data = await dal.FetchAsync(organisationId);
            foreach (var item in data)
            {
                // Note: WorkLocation needs a child fetch if it's used as a child
                // or we can use portal.FetchChildAsync if we implement it.
                // For now, assuming standard FetchAsync pattern.
                Add(await portal.FetchChildAsync(item));
            }
        }

        [Fetch]
        private async Task FetchAsync( [Inject] IWorkLocationDal dal,
            [Inject] IChildDataPortal<WorkLocation> portal)
        {
            var data = await dal.FetchAsync();
            foreach (var item in data)
            {
                // Note: WorkLocation needs a child fetch if it's used as a child
                // or we can use portal.FetchChildAsync if we implement it.
                // For now, assuming standard FetchAsync pattern.
                Add(await portal.FetchChildAsync(item));
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }

    }
}
