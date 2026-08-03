namespace Session03OOP.Polymorphism.Overriding
{
    internal class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; }
        public decimal Bonus { get; }

        public FullTimeEmployee(int id, string name, decimal monthlySalary, decimal bonus) : base(id, name)
        {
            if (monthlySalary < 0)
                throw new ArgumentOutOfRangeException(nameof(monthlySalary), "Salary cannot be negative.");
            if (bonus < 0)
                throw new ArgumentOutOfRangeException(nameof(bonus), "Bonus cannot be negative.");

            MonthlySalary = monthlySalary;
            Bonus = bonus;
        }

        // ---- HIDING ----
        // 'new' does NOT replace Employee.PrintInfo(), it only hides it.
        // The parent version still exists and still runs whenever the
        // reference type is Employee.
        public new void PrintInfo()
        {
            Console.WriteLine($"  [Full-Time] #{Id} {Name} | {MonthlySalary:N2} + {Bonus:N2} bonus");
        }

        // ---- OVERRIDING ----
        // 'override' truly replaces the parent version. It runs no matter
        // what the reference type is, because Employee marked it virtual.
        public override decimal CalculateSalary()
        {
            return MonthlySalary + Bonus;
        }
    }
}
