namespace Session03OOP.Polymorphism.Overriding
{
    internal class PartTimeEmployee : Employee
    {
        public decimal HourlyRate { get; }
        public int HoursWorked { get; }

        public PartTimeEmployee(int id, string name, decimal hourlyRate, int hoursWorked) : base(id, name)
        {
            if (hourlyRate < 0)
                throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Rate cannot be negative.");
            if (hoursWorked < 0)
                throw new ArgumentOutOfRangeException(nameof(hoursWorked), "Hours cannot be negative.");

            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        // Notice: this child does NOT hide PrintInfo().
        // So parent.PrintInfo() is the only version that exists here 



        // ---- OVERRIDING ----
        // Completely different formula from the parent and from the sibling
        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
}
