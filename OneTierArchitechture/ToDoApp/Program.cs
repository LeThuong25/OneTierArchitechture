using OneTierArchitechture.ToDoApp;
using System.Text;
using ToDoApp;

public class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        new TodoUI().Run();
    }
}