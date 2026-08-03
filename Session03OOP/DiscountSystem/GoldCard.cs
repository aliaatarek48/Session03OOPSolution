namespace Session03OOP.DiscountSystem
{
    internal class GoldCard : DiscountCard
    {
        public GoldCard(string ownerName) : base(ownerName, 0.20m)
        {
        }

        // The base percentage logic already does exactly what Gold needs.
        // Describe() also works as-is: "20 % off".
    }
}