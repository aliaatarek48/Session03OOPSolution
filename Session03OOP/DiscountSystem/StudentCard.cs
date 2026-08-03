namespace Session03OOP.DiscountSystem
{
    internal class StudentCard : DiscountCard
    {
        public decimal FlatDiscount { get; }

        // Rate is 0 because this card does not use percentage logic at all
        public StudentCard(string ownerName, decimal flatDiscount)
            : base(ownerName, 0m)
        {
            if (flatDiscount < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(flatDiscount), "Flat discount cannot be negative.");

            FlatDiscount = flatDiscount;
        }

        public override decimal ApplyDiscount(decimal price)
        {
            if (price < 0m)
                throw new ArgumentOutOfRangeException(nameof(price));

            // A price can never go negative
            if (price <= FlatDiscount)
                return 0m;

            return price - FlatDiscount;
        }

        public override string Describe() => $"{FlatDiscount} EGP off";
    }
}
