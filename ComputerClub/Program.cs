using System;

namespace ComputerClub
{
    internal class Program
    {
        static string[] computers =
        {
            "Свободно",
            "Свободно",
            "Свободно",
            "Свободно",
            "Свободно"
        };
        static int completedSessions = 0;

        static long totalRevenue = 0;
        const int MinutesPerBlock = 15;
        const int PricePerBlock = 30;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Компьютерный клуб";

            while (true)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("         КОМПЬЮТЕРНЫЙ КЛУБ");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine("1.Показать зал");
                Console.WriteLine("2.Начать сеанс");
                Console.WriteLine("3.Завершить сеанс");
                Console.WriteLine("4.Показать отчёт");
                Console.WriteLine("0.Выход");
                Console.WriteLine();
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowHall();
                        break;

                    case "2":
                        StartSession();
                        break;

                    case "3":
                        FinishSession();
                        break;

                    case "4":
                        ShowReport();
                        break;

                    case "0":
                        Console.WriteLine("\nЗавершение работы программы...");
                        return;

                    default:
                        Console.WriteLine("\nОшибка! Выберите пункт от 0 до 4.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowHall()
        {
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("             КОМПЬЮТЕРНЫЙ ЗАЛ");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine("+-—————+———————+");
            Console.WriteLine("| Компьютер | Состояние |");
            Console.WriteLine("+-—————+———————+");

            for (int i = 0; i < computers.Length; i++)
            {
                Console.WriteLine($"| № {i + 1,-12} | {computers[i],-19} |");
            }

            Console.WriteLine("+-—————+———————+");

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
        static void StartSession()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("             НАЧАЛО СЕАНСА");
                Console.WriteLine("========================================");
                Console.WriteLine();

                for (int i = 0; i < computers.Length; i++)
                {
                    Console.WriteLine($"Компьютер №{i + 1}: {computers[i]}");
                }

                Console.WriteLine();
                Console.Write("Введите номер компьютера(0 - отмена): ");

                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("\nОшибка! Необходимо ввести целое число.");
                    Console.ReadKey();
                    continue;
                }

                if (number == 0)
                {
                    return;
                }

                if (number < 1 || number > computers.Length)
                {
                    Console.WriteLine($"\nОшибка! Номер должен быть от 1 до {computers.Length}.");
                    Console.ReadKey();
                    continue;
                }

                if (computers[number - 1] != "Свободно")
                {
                    Console.WriteLine("\nОшибка! Этот компьютер уже занят.");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("\nВведите ник игрока: ");
                string nick = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(nick))
                {
                    Console.WriteLine("\nОшибка! Ник не может быть пустым.");
                    Console.ReadKey();
                    continue;
                }

                bool playerExists = false;

                for (int i = 0; i < computers.Length; i++)
                {
                    if (string.Equals(
                        computers[i],
                        nick,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        playerExists = true;
                        break;
                    }
                }

                if (playerExists)
                {
                    Console.WriteLine("\nОшибка! Этот игрок уже занимает компьютер.");
                    Console.ReadKey();
                    continue;
                }

                computers[number - 1] = nick;

                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          СЕАНС УСПЕШНО НАЧАТ!");
                Console.WriteLine("========================================");
                Console.WriteLine($"Компьютер: №{number}");
                Console.WriteLine($"Игрок: {nick}");

                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();

                return;
            }
        }
        static void FinishSession()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("           ЗАВЕРШЕНИЕ СЕАНСА");
                Console.WriteLine("========================================");
                Console.WriteLine();

                for (int i = 0; i < computers.Length; i++)
                {
                    Console.WriteLine($"Компьютер №{i + 1}: {computers[i]}");
                }

                Console.WriteLine();
                Console.Write("Введите номер компьютера(0 - отмена): ");

                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("\nОшибка! Необходимо ввести целое число.");
                    Console.ReadKey();
                    continue;
                }

                if (number == 0)
                {
                    return;
                }

                if (number < 1 || number > 5)
                {
                    Console.WriteLine("\nОшибка! Номер должен быть от 1 до 5.");
                    Console.ReadKey();
                    continue;
                }

                if (computers[number - 1] == "Свободно")
                {
                    Console.WriteLine("\nОшибка! Этот компьютер свободен.");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("\nВведите продолжительность сеанса в минутах: ");

                string minutesInput = Console.ReadLine() ?? "";

                if (!int.TryParse(minutesInput, out int minutes))
                {
                    Console.WriteLine("\nОшибка! Введите целое число минут.");
                    Console.ReadKey();
                    continue;
                }

                if (minutes <= 0)
                {
                    Console.WriteLine("\nОшибка! Продолжительность должна быть больше нуля.");
                    Console.ReadKey();
                    continue;
                }

                long payment = CalculatePayment(minutes);

                totalRevenue += payment;
                completedSessions++;

                string playerNick = computers[number - 1];
                computers[number - 1] = "Свободно";

                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          СЕАНС ЗАВЕРШЁН!");
                Console.WriteLine("========================================");

                Console.WriteLine($"Игрок: {playerNick}");
                Console.WriteLine($"Компьютер: №{number}");
                Console.WriteLine($"Продолжительность: {minutes}мин.");
                Console.WriteLine($"Стоимость: {payment} ₽");

                Console.WriteLine();
                Console.WriteLine("Компьютер освобождён.");
                Console.WriteLine("Оплата добавлена в выручку.");

                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();

                return;
            }
        }
        static void ShowReport()
        {
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("             ОТЧЁТ ЗА СМЕНУ");
            Console.WriteLine("========================================");
            Console.WriteLine();

            int freeComputers = 0;
            int occupiedComputers = 0;

            for (int i = 0; i < computers.Length; i++)
            {
                if (computers[i] == "Свободно")
                {
                freeComputers++;
            }
                else
            {
                occupiedComputers++;
            }
        }


        Console.WriteLine("СОСТОЯНИЕ ЗАЛА");
        Console.WriteLine("-—————————————");
        Console.WriteLine($"Свободных компьютеров: {freeComputers}");
        Console.WriteLine($"Занятых компьютеров: {occupiedComputers}");
            double occupancyRate = (double)occupiedComputers / computers.Length * 100;
            Console.WriteLine($"Загрузка зала: {occupancyRate:F1}%");
        Console.WriteLine();


        Console.WriteLine("ФИНАНСОВАЯ ИНФОРМАЦИЯ");
        Console.WriteLine("-—————————————");
        Console.WriteLine($"Завершённых сеансов: { completedSessions}");
        Console.WriteLine($"Общая выручка: { totalRevenue} ₽");

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey();
        }

        static long CalculatePayment(int minutes)
        {
            return ((long)minutes + MinutesPerBlock - 1) / MinutesPerBlock * PricePerBlock;
        }
    }
}