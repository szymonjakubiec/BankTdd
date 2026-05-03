namespace BankTdd.Core.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<BankAccount> BankAccountList { get; set; }

        public Client()
        {
            BankAccountList = new List<BankAccount>()
            {
                new BankAccount
                {
                    Id = 1,
                    Number = "123451"
                }
            };
        }

    }
}