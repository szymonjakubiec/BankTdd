namespace BankTdd.Core.Entities
{
    public class Operation
    {
        public int Id { get; set; }
        public string BankAccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}