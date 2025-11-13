namespace File.Classes
{
    public class Report
    {
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public Person Executor { get; set; }
        public Report(string text, Person executor)
        {
            Text = text;
            Executor = executor;
            Date = DateTime.Now;
        }
        public void ShowReport()
        {
            Console.WriteLine($"{Date:dd.MM.yyyy HH:mm:ss} — {Executor.Name}: {Text}");
        }
    }
}
