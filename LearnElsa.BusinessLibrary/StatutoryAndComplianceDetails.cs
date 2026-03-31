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
    public partial class StatutoryAndComplianceDetails :
        BusinessBase<StatutoryAndComplianceDetails>
    {
        [Required]
        public partial string TPIN { get; set; }
        [Required]
        public partial string NAPSAAccountNumber { get; set; }
        [Required]
        public partial string NHIMAAccountNumber { get; set; }

        public partial byte[] TimeStamp { get; private set; }

        [Create]
        [RunLocal]
        private void Create() { }

        [Fetch]
        private async Task FetchAsync([Inject] IStatutoryAndComplianceDetailsDal dal)
        {
            var data = await dal.FetchAsync();
            using (BypassPropertyChecks)
            {
                TPIN = data.TPIN;
                NAPSAAccountNumber = data.NAPSAAccountNumber;
                NHIMAAccountNumber = data.NHIMAAccountNumber;
                TimeStamp = data.TimeStamp;
            }
        }

        [Insert]
        private async Task InsertAsync([Inject] IStatutoryAndComplianceDetailsDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new StatutoryAndComplianceDetailsDto
                {
                    TPIN = TPIN,
                    NAPSAAccountNumber = NAPSAAccountNumber,
                    NHIMAAccountNumber = NHIMAAccountNumber
                };
                await dal.InsertAsync(data);
                TimeStamp = data.TimeStamp;
            }
        }

        [Update]
        private async Task UpdateAsync([Inject] IStatutoryAndComplianceDetailsDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new StatutoryAndComplianceDetailsDto
                {
                    TPIN = TPIN,
                    NAPSAAccountNumber = NAPSAAccountNumber,
                    NHIMAAccountNumber = NHIMAAccountNumber,
                    TimeStamp = TimeStamp
                };
                await dal.UpdateAsync(data);
                TimeStamp = data.TimeStamp;
            }
        }
    }
}
