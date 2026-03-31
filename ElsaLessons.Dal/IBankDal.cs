using System.Threading.Tasks;

namespace ElsaLessons.Dal
{
    public interface IBankDal
    {
        Task<BankAccountDto> FetchAsync(string bankId, string accountNumber);
        Task InsertAsync(BankAccountDto data);
        Task UpdateAsync(BankAccountDto data);
    }

    public class BankAccountDto
    {
        public string TenantId { get; set; } = string.Empty;
        public string BankId { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }
}
