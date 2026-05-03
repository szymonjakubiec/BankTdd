namespace BankTdd.Core.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public decimal Principal { get; set; }
        public string BankAccountNumber { get; set; }
        public decimal InterestRate { get; set; }
        public decimal InterestAmount => Principal * InterestRate;
        public decimal TotalAmountDue => Principal + InterestAmount;

    }
}