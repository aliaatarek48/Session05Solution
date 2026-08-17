namespace Demo05.Partial
{
    internal partial class Report
    {
        public DateTime DateTime { get; set; } = DateTime.Now;
        partial void OnGenerated()
        {
            Console.WriteLine("Report Generation Completed");
            Console.WriteLine($"Ended At : {DateTime}");
        }
    }
}
