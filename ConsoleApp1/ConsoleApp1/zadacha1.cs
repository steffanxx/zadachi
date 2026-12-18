using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class zadacha1
    {
        static void Main(string[] args)
        {
            // 1. Считываем строку с клавиатуры
            string input = Console.ReadLine();

            // Разбиваем строку на массив строк. 
            // RemoveEmptyEntries нужен, чтобы игнорировать несколько пробелов подряд
            string[] stringNumbers = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // 2. Создаем словарь. 
            // Ключ (int) - произведение цифр. 
            // Значение (List<string>) - список чисел с таким произведением.
            Dictionary<int, List<string>> groups = new Dictionary<int, List<string>>();

            // Проходим по каждому введенному числу
            foreach (string strNum in stringNumbers)
            {
                int num = int.Parse(strNum);

                // Вычисляем произведение цифр. 
                // Math.Abs берем на случай, если попадется отрицательное двузначное число (например -14)
                int tens = Math.Abs(num / 10); // Десятки
                int ones = Math.Abs(num % 10); // Единицы
                int product = tens * ones;

                // Если для такого произведения еще нет списка, создаем его
                if (!groups.ContainsKey(product))
                {
                    groups[product] = new List<string>();
                }

                // Добавляем текущее число в нужный список
                groups[product].Add(strNum);
            }

            // 3. Ищем самую длинную цепочку
            int maxLength = 0;
            List<string> bestChain = new List<string>();

            foreach (var pair in groups)
            {
                // Если текущий список длиннее, чем максимальный найденный ранее
                if (pair.Value.Count > maxLength)
                {
                    maxLength = pair.Value.Count;
                    bestChain = pair.Value;
                }
            }

            // 4. Выводим результат
            // Сначала длину, потом через пробел сами числа
            Console.Write(maxLength + " ");
            Console.WriteLine(string.Join(" ", bestChain));

            // Чтобы консоль не закрылась сразу (если запускаете без отладки)
            Console.ReadLine();
        }
    }
}

