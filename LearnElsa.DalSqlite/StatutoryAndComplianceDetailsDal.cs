using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearnElsa.BusinessLibrary;

namespace LearnElsa.DalSqlite
{
    public class StatutoryAndComplianceDetailsDal : IStatutoryAndComplianceDetailsDal
    {
        private readonly LearnElsaDbContext _ctx;
        private readonly ITenantResolver<TenantInfo> _tenantResolver;

        public StatutoryAndComplianceDetailsDal(LearnElsaDbContext ctx, ITenantResolver<TenantInfo> tenantResolver)
        {
            _ctx = ctx;
            _tenantResolver = tenantResolver;
        }

        private async Task<string> GetTenantIdAsync()
        {
            var tenant = await _tenantResolver.GetTenantAsync();
            return tenant?.Id ?? string.Empty;
        }

        public async Task<StatutoryAndComplianceDetailsDto> FetchAsync()
        {
            var entity = await _ctx.StatutoryDetails.AsNoTracking().FirstOrDefaultAsync();
            return entity == null ? new StatutoryAndComplianceDetailsDto() : ToDto(entity);
        }

        public async Task InsertAsync(StatutoryAndComplianceDetailsDto data)
        {
            data.TenantId = await GetTenantIdAsync();
            data.TimeStamp = GenerateNewTimeStamp();
            var entity = ToEntity(data);
            _ctx.StatutoryDetails.Add(entity);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(StatutoryAndComplianceDetailsDto data)
        {
            var entity = await _ctx.StatutoryDetails.FirstOrDefaultAsync();
            if (entity == null) return;

            UpdateEntityFromDto(entity, data);
            entity.TimeStamp = GenerateNewTimeStamp();
            data.TimeStamp = entity.TimeStamp;

            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync()
        {
            var entity = await _ctx.StatutoryDetails.FirstOrDefaultAsync();
            if (entity != null)
            {
                _ctx.StatutoryDetails.Remove(entity);
                await _ctx.SaveChangesAsync();
            }
        }

        private static StatutoryAndComplianceDetailsDto ToDto(StatutoryAndComplianceDetailsEntity x) => new()
        {
            TenantId = x.TenantId,
            TPIN = x.TPIN,
            NAPSAAccountNumber = x.NAPSAAccountNumber,
            NHIMAAccountNumber = x.NHIMAAccountNumber,
            TimeStamp = x.TimeStamp
        };

        private static StatutoryAndComplianceDetailsEntity ToEntity(StatutoryAndComplianceDetailsDto x) => new()
        {
            TenantId = x.TenantId,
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
