using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text;
using System.Threading.Tasks;

namespace LearnElsa.DalSqlite
{
    public class BankDal : IBankDal
    {
        private readonly LearnElsaDbContext _ctx;

        public BankDal(LearnElsaDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<BankAccountDto> FetchAsync(string bankId, string accountNumber)
        {
            var entity = await _ctx.BankAccounts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.BankId == bankId && x.AccountNumber == accountNumber);
            return entity == null ? new BankAccountDto() : ToDto(entity);
        }

        public async Task InsertAsync(BankAccountDto data)
        {
            data.TimeStamp = GenerateNewTimeStamp();
            var entity = ToEntity(data);
            _ctx.BankAccounts.Add(entity);
            await _ctx.SaveChangesAsync();
            data.TimeStamp = entity.TimeStamp;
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
            BankId = x.BankId,
            AccountNumber = x.AccountNumber,
            BranchId = x.BranchId,
            AccountName = x.AccountName,
            TimeStamp = x.TimeStamp
        };

        private static BankAccountEntity ToEntity(BankAccountDto x) => new()
        {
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
