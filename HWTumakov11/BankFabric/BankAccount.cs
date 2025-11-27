namespace HWTumakov11.BankFabric
{
    internal class BankAccount
    {
        public Guid Id { get ; }
        private decimal _balance;
        private BankAccountType? _type;
        internal BankAccount()
        {
            Id = Guid.NewGuid();
            _balance = 0;
            _type = null;
        }
        internal BankAccount(decimal balance)
        {
            Id = Guid.NewGuid();
            _balance = balance;
            _type = null;
        }
        internal BankAccount(BankAccountType type)
        {
            Id = Guid.NewGuid();
            _balance = 0;
            _type = type;
        }
        internal  BankAccount(decimal balance, BankAccountType type)
        {
            Id = Guid.NewGuid();
            _type = type;
            _balance = balance;
        }
        public void Info()
        {
            Console.WriteLine($"баланс {_balance}, тип {_type}, гуид {Id}");
        }
        public static bool operator ==(BankAccount acc1, BankAccount acc2)
        {
            return acc1.Id == acc2.Id;
        }
        public static bool operator !=(BankAccount acc1, BankAccount acc2)
        {
            return acc1.Id != acc2.Id;
        }
        public static bool Equals(BankAccount acc1, BankAccount acc2)
        {
            return acc1 == acc2;
        }
        public Guid GetHashCode()
        {
            return Id; 
        }
        public string ToString()
        {
            return $"баланс {_balance}, тип {_type}, гуид {Id}";
        }
    }
}
