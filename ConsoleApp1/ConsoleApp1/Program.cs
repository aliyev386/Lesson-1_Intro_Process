using System.Diagnostics;

class Program
{
    public static void Processes()
    {
        {
            string[] options =
            {
                @"|  Note Pad  |",
                @"|  Paint  |",
                @"|  Calculator  |",
                @"|  Chrome  |"
            };
            int selectIndex = 0;
            ConsoleKey key;
            do
            {
                Console.Clear();
                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine($"> {options[i]}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  {options[i]}");
                        Console.ResetColor();
                    }

                }
                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectIndex = (selectIndex == 0) ? options.Length - 1 : selectIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectIndex = (selectIndex == options.Length - 1) ? 0 : selectIndex + 1;
                }

            } while (key != ConsoleKey.Enter);
            Console.Clear();

            if (selectIndex == 0)
            {
                Process.Start("notepad");
                Options();
            }
            else if(selectIndex == 1)
            {
                Process.Start("mspaint");
                Options();
            }
            else if(selectIndex == 2)
            {
                Process.Start("calc");
                Options();
            }
            else if(selectIndex == 3)
            {
                Process.Start(@"C:\Program Files\Google\Chrome\Application\chrome.exe");
                Options();
            }

        }
    }
    public static void Tasks()
    {

        var process = Process.GetProcesses();
        Console.WriteLine($"\t\t\tSay: {Process.GetProcesses().Count()}");
        Console.WriteLine("#======================================================================================================#");
        Console.WriteLine($"|   {"ProcessName",-37} | {"Id",-8} | {"HandleCount",-10} | {"Threads.Count",-8} | {"MachineName",-15}   |");
        Console.WriteLine("#======================================================================================================#");
        foreach (var item in process)
        {
            Console.WriteLine($"|   {item.ProcessName,-37} | {item.Id,-8} | {item.HandleCount,-11} | {item.Threads.Count,-13} | {Environment.MachineName,-15}   |");
        }
        Console.WriteLine("#======================================================================================================#");

    }
    public static void EntProcess() 
    {
        var process = Process.GetProcesses()
            .Where(p => !string.IsNullOrEmpty(p.MainWindowTitle)) // bunu elemeyde meksedim sehfen basqa vacib aplicationu silmemeyimizdir 
            .ToList();
        Console.WriteLine("#======================================================================================================#");
        Console.WriteLine($"|   {"ProcessName",-37} | {"Id",-8} | {"HandleCount",-10} | {"Threads.Count",-8} | {"MachineName",-15}   |");
        Console.WriteLine("#======================================================================================================#");
        foreach (var item in process)
        {
            Console.WriteLine($"|   {item.ProcessName,-37} | {item.Id,-8} | {item.HandleCount,-11} | {item.Threads.Count,-13} | {Environment.MachineName,-15}   |");
        }
        Console.WriteLine("#======================================================================================================#");
        Console.Write("Enter id close: ");
        int id = int.Parse(Console.ReadLine());
        foreach (var item in process)
        {
            if(id == item.Id)
            {
                item.Kill();
                Options();
                return;
            }
        }
    }
    public static void Options()
    {
        string[] options =
        {
                @"|  Create process  |",
                @"|  End process  |"
            };
        int selectIndex = 0;
        ConsoleKey key;
        do
        {
            Console.Clear();
            Program.Tasks();
            for (int i = 0; i < options.Length; i++)
            {
                if (i == selectIndex)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"> {options[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"  {options[i]}");
                    Console.ResetColor();
                }

            }
            key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.UpArrow)
            {
                selectIndex = (selectIndex == 0) ? options.Length - 1 : selectIndex - 1;
            }
            else if (key == ConsoleKey.DownArrow)
            {
                selectIndex = (selectIndex == options.Length - 1) ? 0 : selectIndex + 1;
            }

        } while (key != ConsoleKey.Enter);
        Console.Clear();

        if (selectIndex == 0)
        {
            Processes();
        }
        if (selectIndex == 1)
        {
            EntProcess();
        }
    }
    public static void Main(string[] args)
    {
        Options();

    }   

}