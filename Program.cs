using System;

namespace PracticalWork2
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ПРАКТИЧЕСКАЯ РАБОТА №2 ===");
                Console.WriteLine("1. Ряды (вычисление cos(x))");
                Console.WriteLine("2. Счастливый билет");
                Console.WriteLine("3. Сокращение дроби");
                Console.WriteLine("4. Угадай число");
                Console.WriteLine("5. Кофейный аппарат");
                Console.WriteLine("6. Лабораторный опыт");
                Console.WriteLine("7. Колонизация Марса");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите задание: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Task1();
                        break;
                    case "2":
                        Task2();
                        break;
                    case "3":
                        Task3();
                        break;
                    case "4":
                        Task4();
                        break;
                    case "5":
                        Task5();
                        break;
                    case "6":
                        Task6();
                        break;
                    case "7":
                        Task7();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        // ЗАДАНИЕ 1: Ряды (cos(x))
        static void Task1()
        {
            Console.WriteLine("=== ЗАДАНИЕ 1: Вычисление cos(x) через ряд Маклорена ===");
            
            try
            {
                // Ввод данных
                Console.Write("Введите x: ");
                double x = double.Parse(Console.ReadLine());
                
                Console.Write("Введите точность e (e < 0.01): ");
                double epsilon = double.Parse(Console.ReadLine());
                
                if (epsilon >= 0.01)
                {
                    Console.WriteLine("Ошибка: точность должна быть меньше 0.01");
                    return;
                }

                // Вычисление с точностью
                double result = CalculateCos(x, epsilon);
                double exactValue = Math.Cos(x);
                double error = Math.Abs(result - exactValue);
                
                Console.WriteLine($"\nРезультат с точностью {epsilon}: {result:F6}");
                Console.WriteLine($"Точное значение cos({x}): {exactValue:F6}");
                Console.WriteLine($"Погрешность: {error:E2}");

                // Вычисление n-го члена
                Console.Write("\nВведите номер члена ряда (n): ");
                int n = int.Parse(Console.ReadLine());
                
                double nthTerm = GetCosNthTerm(x, n);
                Console.WriteLine($"Значение {n}-го члена ряда: {nthTerm:E6}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: неверный формат ввода!");
            }
        }

        static double CalculateCos(double x, double epsilon)
        {
            double sum = 1.0; // первый член ряда (n=0)
            double term = 1.0;
            int n = 1;
            
            // Нормализуем x в диапазон [-2π, 2π] для лучшей сходимости
            x = x % (2 * Math.PI);

            while (Math.Abs(term) > epsilon)
            {
                // Формула ряда Маклорена для cos(x): (-1)^n * x^(2n) / (2n)!
                term = Math.Pow(-1, n) * Math.Pow(x, 2 * n) / Factorial(2 * n);
                sum += term;
                n++;
                
                // Защита от бесконечного цикла
                if (n > 1000) break;
            }
            
            return sum;
        }

        static double GetCosNthTerm(double x, int n)
        {
            // n-й член ряда для cos(x) (нумерация с 0)
            return Math.Pow(-1, n) * Math.Pow(x, 2 * n) / Factorial(2 * n);
        }

        static double Factorial(int n)
        {
            double result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        // ЗАДАНИЕ 2: Счастливый билет
        static void Task2()
        {
            Console.WriteLine("=== ЗАДАНИЕ 2: Счастливый билет ===");
            
            try
            {
                Console.Write("Введите шестизначный номер билета: ");
                int ticket = int.Parse(Console.ReadLine());
                
                if (ticket < 100000 || ticket > 999999)
                {
                    Console.WriteLine("Ошибка: номер должен быть шестизначным!");
                    return;
                }

                // Извлекаем цифры без использования строк и массивов
                int digit1 = ticket / 100000;
                int digit2 = (ticket / 10000) % 10;
                int digit3 = (ticket / 1000) % 10;
                int digit4 = (ticket / 100) % 10;
                int digit5 = (ticket / 10) % 10;
                int digit6 = ticket % 10;

                int sumFirst = digit1 + digit2 + digit3;
                int sumLast = digit4 + digit5 + digit6;

                bool isLucky = sumFirst == sumLast;
                
                Console.WriteLine($"Сумма первых трех цифр: {sumFirst}");
                Console.WriteLine($"Сумма последних трех цифр: {sumLast}");
                Console.WriteLine($"Билет счастливый: {isLucky}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: неверный формат ввода!");
            }
        }

        // ЗАДАНИЕ 3: Сокращение дроби
        static void Task3()
        {
            Console.WriteLine("=== ЗАДАНИЕ 3: Сокращение дроби ===");
            
            try
            {
                Console.Write("Введите числитель M: ");
                int m = int.Parse(Console.ReadLine());
                
                Console.Write("Введите знаменатель N: ");
                int n = int.Parse(Console.ReadLine());
                
                if (n == 0)
                {
                    Console.WriteLine("Ошибка: знаменатель не может быть равен 0!");
                    return;
                }

                // Обрабатываем отрицательные числа
                int sign = 1;
                if (m < 0 && n < 0)
                {
                    m = -m;
                    n = -n;
                }
                else if (m < 0)
                {
                    m = -m;
                    sign = -1;
                }
                else if (n < 0)
                {
                    n = -n;
                    sign = -1;
                }

                int gcd = FindGCD(m, n);
                int numerator = m / gcd;
                int denominator = n / gcd;

                // Применяем знак к числителю
                numerator *= sign;

                Console.WriteLine($"Исходная дробь: {m * sign}/{n}");
                Console.WriteLine($"Сокращенная дробь: {numerator}/{denominator}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: неверный формат ввода!");
            }
        }

        static int FindGCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // ЗАДАНИЕ 4: Угадай число
        static void Task4()
        {
            Console.WriteLine("=== ЗАДАНИЕ 4: Угадай число ===");
            Console.WriteLine("Загадайте число от 0 до 63. Я угадаю его за 6 вопросов!");
            Console.WriteLine("Отвечайте '1' (да) или '0' (нет)");

            int lower = 0;
            int upper = 63;
            int result = 0;

            for (int i = 5; i >= 0; i--)
            {
                int guess = lower + (1 << i); // 2^i
                Console.Write($"Ваше число больше или равно {guess}? (1/0): ");
                
                string answer = Console.ReadLine();
                if (answer == "1")
                {
                    lower = guess;
                    result |= (1 << i);
                }
            }

            Console.WriteLine($"\nЯ думаю, вы загадали число: {result}");
            Console.WriteLine("Я угадал? (нажмите любую клавишу)");
            Console.ReadKey();
        }

        // ЗАДАНИЕ 5: Кофейный аппарат
        static void Task5()
        {
            Console.WriteLine("=== ЗАДАНИЕ 5: Кофейный аппарат ===");
            
            try
            {
                Console.Write("Введите количество воды (мл): ");
                int water = int.Parse(Console.ReadLine());
                
                Console.Write("Введите количество молока (мл): ");
                int milk = int.Parse(Console.ReadLine());

                int americanoCount = 0;
                int latteCount = 0;
                int totalRevenue = 0;

                const int AMERICANO_WATER = 300;
                const int AMERICANO_PRICE = 150;
                
                const int LATTE_WATER = 30;
                const int LATTE_MILK = 270;
                const int LATTE_PRICE = 170;

                while (true)
                {
                    Console.WriteLine($"\nОстаток - Вода: {water} мл, Молоко: {milk} мл");
                    Console.WriteLine("Выберите напиток:");
                    Console.WriteLine("1 - Американо (300 мл воды, 150 руб)");
                    Console.WriteLine("2 - Латте (30 мл воды, 270 мл молока, 170 руб)");
                    Console.WriteLine("0 - Завершить работу");
                    Console.Write("Ваш выбор: ");

                    string choice = Console.ReadLine();

                    if (choice == "0") break;

                    switch (choice)
                    {
                        case "1":
                            if (water >= AMERICANO_WATER)
                            {
                                water -= AMERICANO_WATER;
                                americanoCount++;
                                totalRevenue += AMERICANO_PRICE;
                                Console.WriteLine("Ваш американо готов!");
                            }
                            else
                            {
                                Console.WriteLine("Не хватает воды для американо!");
                            }
                            break;
                            
                        case "2":
                            if (water >= LATTE_WATER && milk >= LATTE_MILK)
                            {
                                water -= LATTE_WATER;
                                milk -= LATTE_MILK;
                                latteCount++;
                                totalRevenue += LATTE_PRICE;
                                Console.WriteLine("Ваш латте готов!");
                            }
                            else if (water < LATTE_WATER)
                            {
                                Console.WriteLine("Не хватает воды для латте!");
                            }
                            else
                            {
                                Console.WriteLine("Не хватает молока для латте!");
                            }
                            break;
                            
                        default:
                            Console.WriteLine("Неверный выбор!");
                            break;
                    }

                    // Проверка, хватит ли ингредиентов на любой напиток
                    bool canMakeAmericano = water >= AMERICANO_WATER;
                    bool canMakeLatte = water >= LATTE_WATER && milk >= LATTE_MILK;
                    
                    if (!canMakeAmericano && !canMakeLatte)
                    {
                        Console.WriteLine("\nИнгредиенты закончились!");
                        break;
                    }
                }

                // Отчет
                Console.WriteLine("\n=== ОТЧЕТ ===");
                Console.WriteLine($"Остаток воды: {water} мл");
                Console.WriteLine($"Остаток молока: {milk} мл");
                Console.WriteLine($"Приготовлено американо: {americanoCount}");
                Console.WriteLine($"Приготовлено латте: {latteCount}");
                Console.WriteLine($"Общий доход: {totalRevenue} руб.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: неверный формат ввода!");
            }
        }

        // ЗАДАНИЕ 6: Лабораторный опыт
        static void Task6()
        {
            Console.WriteLine("=== ЗАДАНИЕ 6: Лабораторный опыт ===");
            
            try
            {
                Console.Write("Введите количество бактерий (N): ");
                int bacteria = int.Parse(Console.ReadLine());
                
                Console.Write("Введите количество капель антибиотика (X): ");
                int antibioticDrops = int.Parse(Console.ReadLine());

                if (bacteria <= 0 || antibioticDrops < 0)
                {
                    Console.WriteLine("Ошибка: значения должны быть положительными!");
                    return;
                }

                int hour = 0;
                int killEffect = 10; // начальная эффективность

                Console.WriteLine("\nЧас | Бактерий до размножения | После размножения | После антибиотика");
                Console.WriteLine("----|--------------------------|-------------------|-------------------");

                while (bacteria > 0 && antibioticDrops > 0 && killEffect > 0)
                {
                    hour++;
                    int beforeReproduction = bacteria;
                    
                    // Размножение бактерий
                    bacteria *= 2;
                    int afterReproduction = bacteria;
                    
                    // Действие антибиотика
                    int killed = Math.Min(bacteria, killEffect * antibioticDrops);
                    bacteria -= killed;
                    if (bacteria < 0) bacteria = 0;

                    Console.WriteLine($"{hour,3} | {beforeReproduction,24} | {afterReproduction,17} | {bacteria,17}");

                    // Уменьшение эффективности антибиотика
                    killEffect--;
                }

                Console.WriteLine($"\nФинальный результат: {bacteria} бактерий через {hour} часов");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: неверный формат ввода!");
            }
        }

        // ЗАДАНИЕ 7: Колонизация Марса
        static void Task7()
        {
            Console.WriteLine("=== ЗАДАНИЕ 7: Колонизация Марса ===");
            
            try
            {
                Console.Write("Введите количество модулей (n): ");
                int n = int.Parse(Console.ReadLine());
                
                Console.Write("Введите ширину модуля (a): ");
                int a = int.Parse(Console.ReadLine());
                
                Console.Write("Введите высоту модуля (b): ");
                int b = int.Parse(Console.ReadLine());
                
                Console.Write("Введите ширину поля (w): ");
                int w = int.Parse(Console.ReadLine());
                
                Console.Write("Введите высоту поля (h): ");
                int h = int.Parse(Console.ReadLine());

                int maxD = FindMaxProtectionThickness(n, a, b, w, h);
                
                if (maxD >= 0)
                {
                    Console.WriteLine($"Максимальная толщина защиты: {maxD} м");
                    Console.WriteLine($"Размер модуля с защитой: {a + 2 * maxD} x {b + 2 * maxD} м");
                }
                else
                {
                    Console.WriteLine("Невозможно разместить модули даже без защиты!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: неверный формат ввода!");
            }
        }

        static int FindMaxProtectionThickness(int n, int a, int b, int w, int h)
        {
            int maxPossibleD = Math.Min(w, h) / 2;
            int bestD = -1;

            for (int d = maxPossibleD; d >= 0; d--)
            {
                int moduleWidth = a + 2 * d;
                int moduleHeight = b + 2 * d;

                // Проверяем обе ориентации
                int count1 = (w / moduleWidth) * (h / moduleHeight);
                int count2 = (w / moduleHeight) * (h / moduleWidth);

                if (count1 >= n || count2 >= n)
                {
                    bestD = d;
                    break;
                }
            }

            return bestD;
        }
    }
}