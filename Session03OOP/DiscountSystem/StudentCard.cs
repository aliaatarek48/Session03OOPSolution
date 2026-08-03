namespace Session03OOP.DiscountSystem
{
    internal class StudentCard : DiscountCard
    {
        public decimal FlatDiscount { get; }
        public StudentCard(string ownerName, decimal flatDiscount) : base(ownerName, 0)
        {
            FlatDiscount = flatDiscount;
        }

        // Override: completely different logic — flat amount off instead of percentage
        public override decimal ApplyDiscount(decimal price)
        {
            if (price <= FlatDiscount) return 0; // Can't go negative
            return price - FlatDiscount;
        }
    }
}
