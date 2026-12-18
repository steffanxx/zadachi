using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Reflection.Emit;
namespace ConsoleApp1
{
    internal class zadacha2
    {
        static void Main()
        {
            // Считываем строку
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("NULL");
                return;
            }

            // Разбиваем на токены (числа и знаки), игнорируя лишние пробелы
            string[] tokens = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Стек для хранения чисел (double, так как будет деление)
            Stack<double> stack = new Stack<double>();

            foreach (string token in tokens)
            {
                // Пытаемся преобразовать токен в число
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    stack.Push(number);
                }
                else
                {
                    // Если это не число, значит это оператор. 
                    // Для любой операции нужно минимум 2 числа в стеке.
                    if (stack.Count < 2)
                    {
                        Console.WriteLine("NULL");
                        return;
                    }

                    // Достаем два последних числа (сначала второе, потом первое)
                    double b = stack.Pop();
                    double a = stack.Pop();
                    double result = 0;

                    // Выполняем операцию
                    switch (token)
                    {
                        case "+":
                            result = a + b;
                            break;
                        case "-":
                            result = a - b;
                            break;
                        case "*":
                            result = a * b;
                            break;
                        case "/":
                            if (b == 0) // Защита от деления на ноль
                            {
                                Console.WriteLine("NULL");
                                return;
                            }
                            result = a / b;
                            break;
                        case "^":
                            result = Math.Pow(a, b);
                            break;
                        default:
                            // Если встретился неизвестный символ
                            Console.WriteLine("NULL");
                            return;
                    }

                    // ИСПРАВЛЕНО: Кладем в стек РЕЗУЛЬТАТ, а не number
                    stack.Push(result);
                }
            }

            // В конце в стеке должно остаться ровно одно число (ответ)
            if (stack.Count == 1)
            {
                // Выводим результат. InvariantCulture нужен, чтобы дробная часть была через точку, а не запятую
                Console.WriteLine(stack.Pop().ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                // Если чисел осталось больше или меньше - значит выражение некорректное
                Console.WriteLine("NULL");
            }
        }
    }
}
