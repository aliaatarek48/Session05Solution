namespace Demo05.Partial
{
    internal partial class Report
    {
        public Report(string title)
        {
            Title = title;
        }

        public string Title { get; set; }

        public void Generate()
        {
            Console.WriteLine($"Report for {Title}");
            Console.WriteLine($"Start Time : {DateTime}");
            OnGenerated(); // To Complete Generation of Report 
        }

        partial void OnGenerated();

    }
}
