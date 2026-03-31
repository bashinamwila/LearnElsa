using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text;
using System.Threading.Tasks;

namespace LearnElsa.DalSqlite
{
    public class StatutoryAndComplianceDetailsDal : IStatutoryAndComplianceDetailsDal
    {
        private readonly LearnElsaDbContext _ctx;

        public StatutoryAndComplianceDetailsDal(LearnElsaDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<StatutoryAndComplianceDetailsDto> FetchAsync(string organisationId)
        {
            var entity = await _ctx.StatutoryDetails.AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrganisationId == organisationId);
            return entity == null ? new StatutoryAndComplianceDetailsDto { OrganisationId = organisationId } : ToDto(entity);
        }

        public async Task InsertAsync(StatutoryAndComplianceDetailsDto data)
        {
            data.TimeStamp = GenerateNewTimeStamp();
            var entity = ToEntity(data);
            _ctx.StatutoryDetails.Add(entity);
            await _ctx.SaveChangesAsync();
            data.TimeStamp = entity.TimeStamp;
        }

        public async Task UpdateAsync(StatutoryAndComplianceDetailsDto data)
        {
            var entity = await _ctx.StatutoryDetails
                .FirstOrDefaultAsync(x => x.OrganisationId == data.OrganisationId);
            if (entity == null) return;

            UpdateEntityFromDto(entity, data);
            entity.TimeStamp = GenerateNewTimeStamp();
            data.TimeStamp = entity.TimeStamp;

            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(string organisationId)
        {
            var entity = await _ctx.StatutoryDetails.FirstOrDefaultAsync(x => x.OrganisationId == organisationId);
            if (entity != null)
            {
                _ctx.StatutoryDetails.Remove(entity);
                await _ctx.SaveChangesAsync();
            }
        }

        private static StatutoryAndComplianceDetailsDto ToDto(StatutoryAndComplianceDetailsEntity x) => new()
        {
            OrganisationId = x.OrganisationId,
            TPIN = x.TPIN,
            NAPSAAccountNumber = x.NAPSAAccountNumber,
            NHIMAAccountNumber = x.NHIMAAccountNumber,
            TimeStamp = x.TimeStamp
        };

        private static StatutoryAndComplianceDetailsEntity ToEntity(StatutoryAndComplianceDetailsDto x) => new()
        {
            OrganisationId = x.OrganisationId,
            TPIN = x.TPIN,
            NAPSAAccountNumber = x.NAPSAAccountNumber,
            NHIMAAccountNumber = x.NHIMAAccountNumber,
            TimeStamp = x.TimeStamp
        };

        private static void UpdateEntityFromDto(StatutoryAndComplianceDetailsEntity entity, StatutoryAndComplianceDetailsDto dto)
        {
            entity.TPIN = dto.TPIN;
            entity.NAPSAAccountNumber = dto.NAPSAAccountNumber;
            entity.NHIMAAccountNumber = dto.NHIMAAccountNumber;
        }

        private byte[] GenerateNewTimeStamp() => Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());
    }
}
