List<string> tasks = new List<string>();

while (true)
{
    Console.WriteLine("\n=== To-Do App ===");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View Tasks");
    Console.WriteLine("3. Delete Task");
    Console.WriteLine("4. Exit");

    Console.Write("Choose an option: ");
    string choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Enter task: ");
        string task = Console.ReadLine();

        tasks.Add(task);

        Console.WriteLine("Task added!");
    }
    else if (choice == "2")
    {
        Console.WriteLine("\nTasks:");

        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
    }
    else if (choice == "3")
    {
        Console.Write("Enter task number to delete: ");
        int taskNumber = Convert.ToInt32(Console.ReadLine());

        if (taskNumber > 0 && taskNumber <= tasks.Count)
        {
            tasks.RemoveAt(taskNumber - 1);
            Console.WriteLine("Task deleted!");
        }
        else
        {
            Console.WriteLine("Invalid task number.");
        }
    }
    else if (choice == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid option.");
    }
}