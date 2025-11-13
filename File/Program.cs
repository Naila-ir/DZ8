using File.Classes;
using File.Enumes;

class Program
{
    static void Main()
    {
        List<Person> team = new List<Person>
        {
            new Person("Alice"),
            new Person("Bob"),
            new Person("Charlie"),
            new Person("Diana"),
            new Person("Eve"),
            new Person("Frank"),
            new Person("Grace"),
            new Person("Hank"),
            new Person("Ivy"),
            new Person("Jack")
        };
        Person customer = new Person("Manager");
        Person teamLead = team[0];
        Project project = new Project("Website Redesign", DateTime.Now.AddDays(30), customer, teamLead);

        project.AddTask(new TaskItem("Create mockups", DateTime.Now.AddDays(5), teamLead));
        project.AddTask(new TaskItem("Develop front-end", DateTime.Now.AddDays(15), teamLead));
        project.AddTask(new TaskItem("Setup backend", DateTime.Now.AddDays(20), teamLead));
        project.AddTask(new TaskItem("Testing", DateTime.Now.AddDays(25), teamLead));
        project.AddTask(new TaskItem("Deploy to production", DateTime.Now.AddDays(30), teamLead));

        for (int i = 0; i < project.Tasks.Count; i++)
        {
            project.Tasks[i].TakeInWork(team[i]);
            project.Tasks[i].CreateReport($"Отчет по задаче {project.Tasks[i].Description}");
            project.Tasks[i].ApproveReport();
        }

        project.Status = ProjectStatus.InProgress;
        project.CheckAndCloseProject();
        Console.WriteLine($"Проект: {project.Description} - Статус: {project.Status}");
        project.ShowTasks();
    }
}
