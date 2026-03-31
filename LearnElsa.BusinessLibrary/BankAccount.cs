using Csla;
using ElsaLessons.Dal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    [Serializable]
    public partial class BankAccount :
        BusinessBase<BankAccount>
    {
        [Required]
        public partial string BankId { get; set; }
        [Required]
        public partial string AccountNumber { get; set; }

        public partial int BranchId { get; set; }
        [Required]
        public partial string AccountName { get; set; }

        public partial byte[] TimeStamp { get; private set; }

        [Create]
        [RunLocal]
        private void Create() { }

        [Insert]
        private async Task InsertAsync([Inject] IBankDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new BankAccountDto
                {
                    BankId = BankId,
                    AccountNumber = AccountNumber,
                    BranchId = BranchId,
                    AccountName = AccountName
                };
                await dal.InsertAsync(data);
                TimeStamp = data.TimeStamp;
            }
        }

        [Update]
        private async Task UpdateAsync([Inject] IBankDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new BankAccountDto
                {
                    BankId = BankId,
                    AccountNumber = AccountNumber,
                    BranchId = BranchId,
                    AccountName = AccountName,
                    TimeStamp = TimeStamp
                };
                await dal.UpdateAsync(data);
                TimeStamp = data.TimeStamp;
            }
        }

        [Fetch]
        private async Task FetchAsync(string bankId, string accountNumber, [Inject] IBankDal dal)
        {
            var data = await dal.FetchAsync(bankId, accountNumber);
            using (BypassPropertyChecks)
            {
                BankId = data.BankId;
                AccountNumber = data.AccountNumber;
                BranchId = data.BranchId;
                AccountName = data.AccountName;
                TimeStamp = data.TimeStamp;
            }
        }
    }
}
