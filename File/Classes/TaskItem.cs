using File.Enumes;

namespace File.Classes
{
    public class TaskItem
    {
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public Person Initiator { get; set; }
        public Person Executor { get; set; }
        public Enumes.TaskStatus Status { get; set; }
        public Report TaskReport { get; set; }

        public TaskItem(string description, DateTime deadline, Person initiator)
        {
            Description = description;
            Deadline = deadline;
            Initiator = initiator;
            Status = Enumes.TaskStatus.Assigned;
        }

        /// <summary> Взять задачу в работу </summary>
        public void TakeInWork(Person executor)
        {
            Executor = executor;
            Status = Enumes.TaskStatus.InWork;
        }

        /// <summary> Делегировать задачу другому </summary>
        public void Delegate(Person newExecutor)
        {
            Executor = newExecutor;
            Status = Enumes.TaskStatus.Assigned;
        }

        /// <summary> Отклонить задачу </summary>
        public void Reject()
        {
            Executor = null;
            Status = Enumes.TaskStatus.Assigned;
        }

        /// <summary> Создать отчет </summary>
        public void CreateReport(string text)
        {
            TaskReport = new Report(text, Executor);
            Status = Enumes.TaskStatus.Review;
        }

        /// <summary> Проверка отчета </summary>
        public void ApproveReport()
        {
            Status = Enumes.TaskStatus.Done;
        }
        public void ShowTask()
        {
            string executorName = Executor != null ? Executor.Name : "Не назначен";
            Console.WriteLine($"{Description} | Статус: {Status} | Исполнитель: {executorName}");
        }
    }
}
