using Csla;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    public partial class BankAccountCreator : ReadOnlyBase<BankAccountCreator>
    {
        public partial BankAccount Result { get; private set; }


        [Fetch]
        private async Task FetchAsync([Inject] IChildDataPortal<BankAccount> portal)
        {
            Result = await portal.CreateChildAsync();
        }

        [Fetch]
        private async Task FetchAsync(string organisationId,
            [Inject] IChildDataPortal<BankAccount> portal)
        {
            Result = await portal.CreateChildAsync(organisationId);

        }
    }
}
