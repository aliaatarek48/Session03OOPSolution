namespace Session03OOP.DiscountSystem
{
    internal class DiscountCard
    {
        // Read-only: set once in the constructor, never changed after
        public string OwnerName { get; }

        // Readable by anyone, writable only by this class and its subclasses
        public decimal DiscountRate { get; protected set; }

        public DiscountCard(string ownerName, decimal rate)
        {
            if (string.IsNullOrWhiteSpace(ownerName))
                throw new ArgumentException("Owner name is required.", nameof(ownerName));

            if (rate < 0m || rate > 1m)
                throw new ArgumentOutOfRangeException(
                    nameof(rate), "Rate must be between 0 and 1.");

            OwnerName = ownerName;
            DiscountRate = rate;
        }

        // Default behavior: percentage off the price
        public virtual decimal ApplyDiscount(decimal price)
        {
            if (price < 0m)
                throw new ArgumentOutOfRangeException(nameof(price));

            return price - (price * DiscountRate);
        }

        // How this card's discount reads to a human
        public virtual string Describe() => $"{DiscountRate:P0} off";
    }

}
