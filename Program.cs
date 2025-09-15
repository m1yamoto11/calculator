namespace ConsoleApp;

class Program
{
    static void Main()
    {
        var calc = new Calculator();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== КАЛЬКУЛЯТОР ===");
            Console.WriteLine("1. Сложение (+)");
            Console.WriteLine("2. Вычитание (-)");
            Console.WriteLine("3. Умножение (*)");
            Console.WriteLine("4. Деление (/)");
            Console.WriteLine("5. Процент (%)");
            Console.WriteLine("6. Обратное число (1/x)");
            Console.WriteLine("7. Квадрат (x²)");
            Console.WriteLine("8. Квадратный корень (√x)");
            Console.WriteLine("9. Память + (M+)");
            Console.WriteLine("10. Память - (M-)");
            Console.WriteLine("11. Вызов памяти (MR)");
            Console.WriteLine("12. Очистка памяти (MC)");
            Console.WriteLine("0. Выход");
            Console.WriteLine($"Память: {calc.MemoryRecall()}");
            Console.Write("\nВыберите операцию: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введите первое число: ");
                double num1 = double.Parse(Console.ReadLine());
                
                Console.Write("Введите второе число: ");
                double num2 = double.Parse(Console.ReadLine());
                
                double result = calc.Add(num1, num2);
                Console.WriteLine($"Результат: {num1} + {num2} = {result}");
            }
            else if (choice == "2")
            {
                Console.Write("Введите первое число: ");
                double num1 = double.Parse(Console.ReadLine());
                
                Console.Write("Введите второе число: ");
                double num2 = double.Parse(Console.ReadLine());
                
                double result = calc.Subtract(num1, num2);
                Console.WriteLine($"Результат: {num1} - {num2} = {result}");
            }
            else if (choice == "3")
            {
                Console.Write("Введите первое число: ");
                double num1 = double.Parse(Console.ReadLine());
                
                Console.Write("Введите второе число: ");
                double num2 = double.Parse(Console.ReadLine());
                
                double result = calc.Multiply(num1, num2);
                Console.WriteLine($"Результат: {num1} * {num2} = {result}");
            }
            else if (choice == "4")
            {
                Console.Write("Введите первое число: ");
                double num1 = double.Parse(Console.ReadLine());
                
                Console.Write("Введите второе число: ");
                double num2 = double.Parse(Console.ReadLine());
                
                if (num2 == 0)
                {
                    Console.WriteLine("Ошибка: На ноль делить нельзя!");
                }
                else
                {
                    double result = calc.Divide(num1, num2);
                    Console.WriteLine($"Результат: {num1} / {num2} = {result}");
                }
            }
            else if (choice == "5")
            {
                Console.Write("Введите число: ");
                double number = double.Parse(Console.ReadLine());
                
                Console.Write("Введите процент: ");
                double percent = double.Parse(Console.ReadLine());
                
                double result = calc.Percent(number, percent);
                Console.WriteLine($"Результат: {percent}% от {number} = {result}");
            }
            else if (choice == "6")
            {
                Console.Write("Введите число: ");
                double number = double.Parse(Console.ReadLine());
                
                if (number == 0)
                {
                    Console.WriteLine("Ошибка: Нельзя найти обратное число для нуля!");
                }
                else
                {
                    double result = calc.Reciprocal(number);
                    Console.WriteLine($"Результат: 1/{number} = {result}");
                }
            }
            else if (choice == "7")
            {
                Console.Write("Введите число: ");
                double number = double.Parse(Console.ReadLine());
                
                double result = calc.Square(number);
                Console.WriteLine($"Результат: {number}² = {result}");
            }
            else if (choice == "8")
            {
                Console.Write("Введите число: ");
                double number = double.Parse(Console.ReadLine());
                
                if (number < 0)
                {
                    Console.WriteLine("Ошибка: Нельзя взять корень из отрицательного числа!");
                }
                else
                {
                    double result = calc.SquareRoot(number);
                    Console.WriteLine($"Результат: √{number} = {result}");
                }
            }
            else if (choice == "9")
            {
                Console.Write("Введите число для добавления в память: ");
                double value = double.Parse(Console.ReadLine());
                calc.MemoryAdd(value);
                Console.WriteLine("Операция M+ выполнена");
            }
            else if (choice == "10")
            {
                Console.Write("Введите число для вычитания из памяти: ");
                double value = double.Parse(Console.ReadLine());
                calc.MemorySubtract(value);
                Console.WriteLine("Операция M- выполнена");
            }
            else if (choice == "11")
            {
                Console.WriteLine($"Значение из памяти: {calc.MemoryRecall()}");
            }
            else if (choice == "12")
            {
                calc.MemoryClear();
                Console.WriteLine("Память очищена");
            }
            else if (choice == "0")
            {
                running = false;
                Console.WriteLine("До свидания!");
            }
            else
            {
                Console.WriteLine("Неверный выбор! Попробуйте снова.");
            }

            if (running)
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }
}