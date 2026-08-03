namespace Session03OOP.Polymorphism.OverLoading
{
    internal class Logger
    {
        // Simple log — just a message
        public void Log(string message)
        {
            Console.WriteLine($"  [LOG] {message}");
        }

        // Log with severity level
        public void Log(string message, string level)
        {
            Console.WriteLine($"  [{level.ToUpper()}] {message}");
        }

        // Log with level + timestamp
        public void Log(string message, string level, DateTime time)
        {
            Console.WriteLine($"  [{level.ToUpper()} {time:HH:mm:ss}] {message}");
        }
    }
}
