using Csla;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    public partial class StatutoryAndComplianceDetailsCreator :
        ReadOnlyBase<StatutoryAndComplianceDetailsCreator>
    {
        public partial StatutoryAndComplianceDetails Result { get; private set; }

        [Fetch]
        private async Task FetchAsync([Inject] IChildDataPortal<StatutoryAndComplianceDetails> portal)
        {
            Result = await portal.CreateChildAsync();
        }

        [Fetch]
        private async Task FetchAsync(string organisationId,
            [Inject] IChildDataPortal<StatutoryAndComplianceDetails> portal)
        {
            Result = await portal.FetchChildAsync(organisationId);

        }
    }
}
