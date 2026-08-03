namespace Session03OOP.DiscountSystem
{
    internal class DiscountCard
    {
        private decimal discountRate;

        // Read-only property — can read but not set from outside
        public decimal DiscountRate => discountRate;
        public string OwnerName { get; }
        public DiscountCard(string ownerName, decimal rate)
        {
            OwnerName = ownerName;
            discountRate = rate;
        }

        // Protected — only child classes can use this
        protected void SetDiscountRate(decimal rate) => discountRate = rate;

        // Virtual — child classes can change how discount is calculated
        public virtual decimal ApplyDiscount(decimal price)
        {
            // Default: percentage discount
            return price - (price * discountRate);
        }
    }
}
