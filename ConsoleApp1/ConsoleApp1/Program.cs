using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public struct Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Считываем размеры матрицы (M и N)
            string[] size = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int m = int.Parse(size[0]);
            int n = int.Parse(size[1]);

            // 2. Считываем сам лабиринт
            int[,] maze = new int[m, n];
            for (int i = 0; i < m; i++)
            {
                string[] row = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < n; j++)
                {
                    maze[i, j] = int.Parse(row[j]);
                }
            }

            // 3. Считываем стартовую точку
            string[] startStr = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int startX = int.Parse(startStr[0]);
            int startY = int.Parse(startStr[1]);

            // 4. Считываем конечную точку
            string[] endStr = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int endX = int.Parse(endStr[0]);
            int endY = int.Parse(endStr[1]);

            // Массив для проверки, были ли мы уже в клетке
            bool[,] visited = new bool[m, n];
            // Массив для хранения "родителя" каждой клетки (чтобы потом восстановить путь)
            Point[,] parent = new Point[m, n];

            // Очередь для алгоритма поиска в ширину
            Queue<Point> queue = new Queue<Point>();

            Point start = new Point(startX, startY);
            Point end = new Point(endX, endY);

            queue.Enqueue(start);
            visited[startX, startY] = true;

            // Направления движения: вверх, вниз, влево, вправо
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            bool found = false;

            // Сам алгоритм поиска пути
            while (queue.Count > 0)
            {
                Point current = queue.Dequeue();

                // Если дошли до финиша - останавливаемся
                if (current.X == endX && current.Y == endY)
                {
                    found = true;
                    break;
                }

                // Проверяем 4 стороны
                for (int i = 0; i < 4; i++)
                {
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];

                    // Проверяем: не вышли за границы, это не стена (0) и мы тут еще не были
                    if (nx >= 0 && nx < m && ny >= 0 && ny < n && maze[nx, ny] == 0 && !visited[nx, ny])
                    {
                        visited[nx, ny] = true;
                        parent[nx, ny] = current; // Запоминаем, откуда пришли
                        queue.Enqueue(new Point(nx, ny));
                    }
                }
            }

            // Если путь найден, восстанавливаем его с конца в начало
            if (found)
            {
                List<Point> path = new List<Point>();
                Point curr = end;

                // Идем по родителям назад до старта
                while (curr.X != startX || curr.Y != startY)
                {
                    path.Add(curr);
                    curr = parent[curr.X, curr.Y];
                }
                path.Add(start);

                // Переворачиваем список, так как мы шли с конца
                path.Reverse();

                // Выводим результат
                foreach (Point p in path)
                {
                    Console.WriteLine($"({p.X},{p.Y})");
                }
            }
            else
            {
                // Если очередь опустела, а финиш не найден - пути нет
                Console.WriteLine("None");
            }
        }
    }
}
