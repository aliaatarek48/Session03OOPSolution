namespace Session03OOP.Polymorphism.OverLoading
{
    internal class Money
    {
        public decimal Amount { get; }
        public string Currency { get; }
        public Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }

        // Overload the + operator so we can write: total = price + tax
        // Must be public, static, and return the same type
        public static Money operator +(Money a, Money b)
        {
            if (a.Currency != b.Currency)
                throw new InvalidOperationException("Cannot add different currencies!");

            return new Money(a.Amount + b.Amount, a.Currency);
        }
        public override string ToString()
        {
            return $"{Amount} {Currency}";
        }
    }
}
