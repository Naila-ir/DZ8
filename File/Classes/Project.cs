using File.Enumes;

namespace File.Classes
{
    public class Project
    {
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public Person Initiator { get; set; }
        public Person TeamLead { get; set; }
        public ProjectStatus Status { get; set; }
        public List<TaskItem> Tasks { get; set; }
        public Project(string description, DateTime deadline, Person initiator, Person teamLead)
        {
            Description = description;
            Deadline = deadline;
            Initiator = initiator;
            TeamLead = teamLead;
            Status = ProjectStatus.Project;
            Tasks = new List<TaskItem>();
        }

        public void AddTask(TaskItem task)
        {
            if (Status == ProjectStatus.Project)
                Tasks.Add(task);
            else
                Console.WriteLine("Нельзя добавлять задачи в проект, который уже в работе или закрыт.");
        }

        public void ShowTasks()
        {
            Console.WriteLine($"\nЗадачи проекта \"{Description}\":");
            foreach (var t in Tasks)
            {
                t.ShowTask();
            }
        }

        public void CheckAndCloseProject()
        {
            foreach (var t in Tasks)
            {
                if (t.Status != Enumes.TaskStatus.Done)
                    return;
            }
            Status = ProjectStatus.Closed;
        }
    }
}
