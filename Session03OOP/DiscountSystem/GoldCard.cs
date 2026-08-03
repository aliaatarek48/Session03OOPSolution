namespace Session03OOP.DiscountSystem
{
    internal class GoldCard : DiscountCard
    {
        public GoldCard(string ownerName) : base(ownerName, 0.20m)
        {

        }

        // No override needed — base logic works fine (20% off)
    }
}