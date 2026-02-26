using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

class SimpleProcessManager
{

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1 - Список процессов");
            Console.WriteLine("2 - Завершить процесс (по ID)");
            Console.WriteLine("3 - Запустить приложение");
            Console.WriteLine("4 - Информация о процессе (ID или имя)");
            Console.WriteLine("5 - Последние 5 строк вывода");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 5)
            {
                Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                continue;
            }

            Console.Clear();

            switch (choice)
            {
                case 1:
                    ListProcesses();
                    break;
                case 2:
                    KillProcess();
                    break;
                case 3:
                    StartProcess();
                    break;
                case 4:
                    ShowInfo();
                    break;      
                   /* case 5:
                    ShowOutput();
                        break;*/

                case 0:
                    return;
            }
        }
    }

    static void ListProcesses()
    {
        Console.WriteLine($"{"ID",-8} {"Имя",-20} {"Запуск",-22} {"Приоритет",-10}");

        foreach (var p in Process.GetProcesses())
        {
            try
            {
                Console.WriteLine($"{p.Id,-8} {p.ProcessName,-20} {p.StartTime,-22} {p.BasePriority,-10}");
            }
            catch { }
        }
    }

    static void KillProcess()
    {
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Введите корректный ID.");
            return;
        }

        try
        {
            var p = Process.GetProcessById(id);

            if (p.MainWindowHandle != IntPtr.Zero) // тут поверяем есть у процесса открыто главное окно то его можно закрыть вежливо
            {
                if (!p.CloseMainWindow())
                    p.Kill();
            }
            else
            {
                p.Kill();
            }

            Console.WriteLine("Процесс завершён.");
        }
        catch
        {
            Console.WriteLine("Процесс не найден.");
        }
    }

    static void StartProcess()
    {
        Console.Write("Введите путь к приложению (например notepad) ");
        string path = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("Путь не указан.");
            return;
        }
        try
        {
            Process.Start(path);
            Console.WriteLine("Процесс запущен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

    }

    static void ShowInfo()
    {
        Console.Write("Введите ID или имя процесса: ");
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return;

        if (int.TryParse(input, out int id))
        {
            try
            {
                PrintInfo(Process.GetProcessById(id));
            }
            catch
            {
                Console.WriteLine("Процесс не найден.");
            }
        }
        else
        {
            var procs = Process.GetProcessesByName(input);
            if (procs.Length == 0)
            {
                Console.WriteLine("Процесс(ы) не найдены.");
            }

            foreach (var p in procs)
            {
                PrintInfo(p);
            }
        }
    }

    static void PrintInfo(Process p)
    {
        try
        {
            var time = DateTime.Now - p.StartTime;
            long mem = p.WorkingSet64 / 1024 / 1024; //объем памяти в байтах(перевод байтах в мегабайты)

            Console.WriteLine($"ID: {p.Id}");
            Console.WriteLine($"Имя: {p.ProcessName}");
            Console.WriteLine($"Работает: {time}");
            Console.WriteLine($"Память: {mem} МБ");
            Console.WriteLine($"Потоков: {p.Threads.Count}");
        }
        catch { }
    }
  

}