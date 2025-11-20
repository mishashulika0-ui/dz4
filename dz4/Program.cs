namespace dz4
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Введите число которое должна угадать программа (от 0 до 100): ");
            int userValue = int.Parse(Console.ReadLine());
            while (userValue < 0 || userValue > 100)
            {
                Console.WriteLine("Число должно быть в диапазоне от 0 до 100!");
                Console.Write("Введите число которое должна угадать программа (от 0 до 100): ");
                userValue = int.Parse(Console.ReadLine());
            }

            int maxValue = 100;
            int minValue = 0;
            Random random = new Random();
            int programmValue = 0;
            string userTip = string.Empty;

            while (true)
            {
                programmValue = random.Next(minValue, maxValue + 1);
                Console.Write("Программа думает что загаданное число - " + programmValue
                    + ".\nЭто число больше/меньше/равно?: ");
                userTip = Console.ReadLine();

                while (userTip != "больше" && userTip != "меньше" && userTip != "равно")
                {
                    Console.Write("Введите 'больше', 'меньше' или 'равно': ");
                    userTip = Console.ReadLine();
                }

                if (userTip == "равно")
                {
                    break;
                }
                else if (userTip == "меньше")
                {
                    maxValue = programmValue - 1;
                }
                else
                {
                    minValue = programmValue + 1;
                }

                if (minValue > maxValue)
                {
                    Console.WriteLine("Подсказки противоречат друг другу. Игра завершена.");
                    break;
                }
            }

            //int n = 25;
            //char ok = '.';
            //char red = 'R';

            //char[,] a = new char[n, n];
            //char[,] b = new char[n, n];
            //int[,] timer = new int[n, n];

            //for (int i = 0; i < n; i++)
            //    for (int j = 0; j < n; j++)
            //        a[i, j] = ok;

            //int x = random.Next(n);
            //int y = random.Next(n);
            //a[x, y] = red;
            //timer[x, y] = 3;

            //while (true)
            //{
            //    Console.Clear();
            //    Draw(a, red);

            //    Console.WriteLine("\nНажмите Enter для следующего шага");
            //    Console.ReadLine();

            //    for (int i = 0; i < n; i++)
            //        for (int j = 0; j < n; j++)
            //            b[i, j] = a[i, j];

            //    for (int i = 0; i < n; i++)
            //    {
            //        for (int j = 0; j < n; j++)
            //        {
            //            if (b[i, j] == red)
            //            {
            //                DoInfect(a, timer, i - 1, j, n, ok, red);
            //                DoInfect(a, timer, i + 1, j, n, ok, red);
            //                DoInfect(a, timer, i, j - 1, n, ok, red);
            //                DoInfect(a, timer, i, j + 1, n, ok, red);
            //            }
            //        }
            //    }

            //    for (int i = 0; i < n; i++)
            //        for (int j = 0; j < n; j++)
            //            if (timer[i, j] > 0)
            //            {
            //                timer[i, j]--;
            //                if (timer[i, j] == 0)
            //                    a[i, j] = ok;
            //            }
            //}


            int[] arr = { 5, 3, -2, 7, -1, 4 };
            CheckAndFix(arr);

            Console.Write("Массив после исправления: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();

            while (true)//это четвертое задание, третье я пропустил
            {
                double num1;
                Console.Write("Введите первое число: ");
                try
                {
                    num1 = Convert.ToDouble(Console.ReadLine());
                }
                catch
                {
                    Console.Write("\nОшибка! Введите корректное число.\n");
                    continue;
                }

                Console.Write(
                    "\nВыберите операцию:\n" +
                    "1 - Сложение (+)\n" +
                    "2 - Вычитание (-)\n" +
                    "3 - Умножение (*)\n" +
                    "4 - Деление (/)\n" +
                    "5 - Остаток от деления (%)\n" +
                    "6 - Квадрат числа\n" +
                    "7 - Квадратный корень\n" +
                    "8 - Выход\n"
                );

                int choice;
                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.Write("\nОшибка! Введите число от 1 до 8.\n");
                    continue;
                }

                if (choice < 1 || choice > 8)
                {
                    Console.Write("\nОшибка! Выберите число от 1 до 8.\n");
                    continue;
                }

                double num2 = 0;
                if (choice >= 1 && choice <= 5)
                {
                    Console.Write("Введите второе число: ");
                    try
                    {
                        num2 = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.Write("\nОшибка! Введите корректное число.\n");
                        continue;
                    }
                }

                if (choice == 1)
                {
                    Console.Write("\nРезультат: " + (num1 + num2) + "\n");
                }
                else if (choice == 2)
                {
                    Console.Write("\nРезультат: " + (num1 - num2) + "\n");
                }
                else if (choice == 3)
                {
                    Console.Write("\nРезультат: " + (num1 * num2) + "\n");
                }
                else if (choice == 4)
                {
                    if (num2 != 0)
                    {
                        Console.Write("\nРезультат: " + (num1 / num2) + "\n");
                    }
                    else
                    {
                        Console.Write("\nОшибка! Деление на ноль.\n");
                    }
                }
                else if (choice == 5)
                {
                    if (num2 != 0)
                    {
                        Console.Write("\nРезультат: " + (num1 % num2) + "\n");
                    }
                    else
                    {
                        Console.Write("\nОшибка! Деление на ноль.\n");
                    }
                }
                else if (choice == 6)
                {
                    Console.Write("\nРезультат: " + (num1 * num1) + "\n");
                }
                else if (choice == 7)
                {
                    if (num1 >= 0)
                    {
                        Console.Write("\nРезультат: " + Math.Sqrt(num1) + "\n");
                    }
                    else
                    {
                        Console.Write("\nОшибка! Невозможно извлечь корень из отрицательного числа.\n");
                    }
                }
                else if (choice == 8)
                {
                    return;
                }

                Console.Write("\nНажмите Enter, чтобы продолжить");
                Console.ReadLine();
            }

        }

        static void DoInfect(char[,] a, int[,] timer, int x, int y, int n, char ok, char red)
        {
            if (x < 0 || x >= n || y < 0 || y >= n)
                return;

            if (a[x, y] == ok)
            {
                a[x, y] = red;
                timer[x, y] = 3; 
            }
        }

        static void Draw(char[,] a, char red)
        {
            int n = a.GetLength(0);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (a[i, j] == red)
                        Console.ForegroundColor = ConsoleColor.Red;
                    else
                        Console.ForegroundColor = ConsoleColor.Gray;

                    Console.Write(a[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.ResetColor();
        }

        static void CheckAndFix(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] < 0 && i > 0)
                {
                    arr[i] = arr[i - 1];
                }
        }
    }
}
