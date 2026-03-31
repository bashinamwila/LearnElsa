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
    public class BankDal : IBankDal
    {
        private readonly LearnElsaDbContext _ctx;
        private readonly ITenantResolver<TenantInfo> _tenantResolver;

        public BankDal(LearnElsaDbContext ctx, ITenantResolver<TenantInfo> tenantResolver)
        {
            _ctx = ctx;
            _tenantResolver = tenantResolver;
        }

        private async Task<string> GetTenantIdAsync()
        {
            var tenant = await _tenantResolver.GetTenantAsync();
            return tenant?.Id ?? string.Empty;
        }

        public async Task<BankAccountDto> FetchAsync(string bankId, string accountNumber)
        {
            var entity = await _ctx.BankAccounts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.BankId == bankId && x.AccountNumber == accountNumber);
            return entity == null ? new BankAccountDto() : ToDto(entity);
        }

        public async Task InsertAsync(BankAccountDto data)
        {
            data.TenantId = await GetTenantIdAsync();
            data.TimeStamp = GenerateNewTimeStamp();
            var entity = ToEntity(data);
            _ctx.BankAccounts.Add(entity);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(BankAccountDto data)
        {
            var entity = await _ctx.BankAccounts
                .FirstOrDefaultAsync(x => x.BankId == data.BankId && x.AccountNumber == data.AccountNumber);
            if (entity == null) return;

            UpdateEntityFromDto(entity, data);
            entity.TimeStamp = GenerateNewTimeStamp();
            data.TimeStamp = entity.TimeStamp;

            await _ctx.SaveChangesAsync();
        }

        private static BankAccountDto ToDto(BankAccountEntity x) => new()
        {
            TenantId = x.TenantId,
            BankId = x.BankId,
            AccountNumber = x.AccountNumber,
            BranchId = x.BranchId,
            AccountName = x.AccountName,
            TimeStamp = x.TimeStamp
        };

        private static BankAccountEntity ToEntity(BankAccountDto x) => new()
        {
            TenantId = x.TenantId,
            BankId = x.BankId,
            AccountNumber = x.AccountNumber,
            BranchId = x.BranchId,
            AccountName = x.AccountName,
            TimeStamp = x.TimeStamp
        };

        private static void UpdateEntityFromDto(BankAccountEntity entity, BankAccountDto dto)
        {
            entity.BranchId = dto.BranchId;
            entity.AccountName = dto.AccountName;
        }

        private byte[] GenerateNewTimeStamp() => Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());
    }
}
