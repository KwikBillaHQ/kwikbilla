using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class PayoutAccount : BaseEntity
    {
        public Guid MerchantId { get; set; }
        public string? BankName { get; set; } = default!;
        public string BankCode { get; set; } = default!;
        public string AccountNumber { get; set; } = default!;
        public string AccountName { get; set; } = default!;
        public string? SubaccountCode { get; set; } 
        public DateTime? SubaccountCreatedAt { get; set; }
        public int SubaccountAttempts { get; private set; }
        public DateTime? NextSubaccountAttemptAt { get; private set; }
        public bool CanReceivePayments => SubaccountCode is not null;

        private PayoutAccount() { }

        public static PayoutAccount Create(
            Guid merchantId, 
            string accountNumber, 
            string accountName,
            string bankCode,
            string? bankName)
        {
            return new PayoutAccount
            {
                MerchantId = merchantId,
                BankName = bankName,
                BankCode = bankCode,
                AccountNumber = accountNumber,
                AccountName = accountName,
            };
        }

        public void SetSubAccount(string subAccountCode)
        {
            SubaccountCode = subAccountCode;
            SubaccountCreatedAt = DateTime.UtcNow;
        }

        public void SetBankName(string bank)
        {
            BankName = bank;
        }

        public void RecordSubaccountFailure()
        {
            SubaccountAttempts++;
            NextSubaccountAttemptAt = DateTime.UtcNow.AddMinutes(2 * SubaccountAttempts);
        }
    }
}