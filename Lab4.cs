﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading;

namespace ConsoleApplication84
{
    class Program
    {

        //поиск значения в двумерном массиве(1-10 с координатами)
        //лок. максимумы в матрице(строка+столбец - макс корд)
        public static void GnomeSort(int[] array)
        {

            if (array == null || array.Length <= 1)
                return;

            int i = 1;
            while (i < array.Length)
            {
                if (i == 0 || array[i - 1] <= array[i])
                {
                    i++;
                }
                else
                {
                    int temp = array[i];
                    array[i] = array[i - 1];
                    array[i - 1] = temp;
                    i--;
                }
            }
        }

        public static void ShellaSort(int[] array)
        {
            if (array == null || array.Length <= 1)
            {
                return;
            }
            for (int gap = array.Length / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < array.Length; i++)
                {
                    int temp = array[i];
                    int j = i;
                    while (j >= gap && array[j - gap] > temp)
                    {
                        array[j] = array[j - gap];
                        j -= gap;
                    }
                    array[j] = temp;
                }
            }
        }

        public static void GuessF(double result)
        {

            double answer;
            for (int i = 3; i != 0; i--)
            {
                while (!double.TryParse(Console.ReadLine(), out answer))
                {
                    Console.WriteLine("Ошибка, введите число");
                }
                if (answer == result)
                {
                    Console.WriteLine("Верно!");
                    return;
                }
                else
                {
                    Console.WriteLine("Неверно. У вас еще " + (i - 1) + " попыток");
                }
            }
        }

        public static int[] RandomArray(int[] mass)
        {
            Random random = new Random();
            for (int i = 0; i < mass.Length; i++)
            {
                mass[i] = random.Next(-25, 26);
            }
            return mass;
        }

        public static void ShowField(Tuple<int,int>food, string head, int headX, int headY, int Fsize, List<Tuple<int, int>> body)
        {
            Console.SetCursorPosition(0, 0);
            var sb = new StringBuilder();
            sb.Append('+').Append('-', Fsize).AppendLine("+");
            for (int y = 0; y < Fsize; y++)
            {
                sb.Append('|');
                for (int x = 0; x < Fsize; x++)
                {
                    if (x == headX && y == headY) sb.Append(head);
                    else if (x == food.Item1 && y == food.Item2) sb.Append('@');
                    else
                    {
                        bool IsBody = false;
                        foreach (var seg in body)
                        {
                            if (seg.Item1 == x && seg.Item2 == y)
                            {
                                IsBody = true;
                                break;
                            }
                        }
                        sb.Append(IsBody ? 'O' : ' ');
                    }
                }
                sb.AppendLine("|");
            }
            sb.Append('+').Append('-', Fsize).AppendLine("+");

            Console.Write(sb.ToString());
        }

        static void Main(string[] args)
        {

            bool IsCycle = false;
            while (!IsCycle)
            {
                Console.WriteLine("Выберите действие");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об aвторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.WriteLine("5. Игра");

                int number;

                while (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("Ошибка. Выберите действие");
                }
                switch (number)
                {
                    case 1:
                        Console.WriteLine("Введите два числа");
                        double a;
                        double b;
                        while (!double.TryParse(Console.ReadLine(), out a))
                        {
                            Console.WriteLine("Ошибка. Введите число");
                        }
                        while (!double.TryParse(Console.ReadLine(), out b))
                        {
                            Console.WriteLine("Ошибка. Введите число");
                        }
                        double result;
                        result = Math.Sin(Math.Pow(a, 3) + Math.Pow(b, 5)) / (2 * Math.PI) + Math.Pow(Math.Cos(a + b), 1 / 3);
                        result = Math.Round(result, 2);
                        Console.WriteLine("Угадайте результат функции F=sin((a^3+b^5)/(2*PI)+cos(a+b)^0,33, У Вас 3 попытки");
                        GuessF(result);
                        Console.WriteLine("Значение функции:" + result);
                        break;

                    case 2:
                        Console.WriteLine("Немцев Пётр Леонидович, 6106-090301D");
                        break;

                    case 3:
                        Console.WriteLine("Введите положительное число");
                        int n;
                        while (!int.TryParse(Console.ReadLine(), out n))
                        {
                            Console.WriteLine("Неверно, введите положительное число");
                        }
                        while (n < 0)
                        {
                            Console.WriteLine("Неверно, введите положительное число");
                            n = int.Parse(Console.ReadLine());
                        }
                        if (n > 10)
                        {
                            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                        }
                        else
                        {
                            int[] mass = new int[n];
                            RandomArray(mass);

                            Console.WriteLine("Исходный массив:");
                            Console.WriteLine(string.Join(", ", mass));
                            int[] Gnome = (int[])mass.Clone();

                            var sw = Stopwatch.StartNew();
                            GnomeSort(Gnome);
                            sw.Stop();
                            double GnomeTime = sw.Elapsed.TotalMilliseconds;

                            Console.WriteLine("Массив после гномьей сортировки");
                            Console.WriteLine(string.Join(",", Gnome));
                            int[] Shell = (int[])mass.Clone();

                            sw.Restart();
                            ShellaSort(Shell);
                            sw.Stop();
                            double ShellTime = sw.Elapsed.TotalMilliseconds;

                            Console.WriteLine("Массив после сортировки Шелла");
                            Console.WriteLine(string.Join(",", Shell));

                            Console.WriteLine("Gnome Sort:" + GnomeTime);
                            Console.WriteLine("Shella Sort:" + ShellTime);

                            if (GnomeTime < ShellTime)
                            {
                                Console.WriteLine("Гномья сортировка быстрее");
                            }
                            else if (GnomeTime > ShellTime)
                            {
                                Console.WriteLine("Сортировка Шелла быстрее");
                            }
                            else
                            {
                                Console.WriteLine("Сортировки справились одинаково");
                            }
                        }
                        break;

                    case 4:
                        IsCycle = ExitProgram();
                        break;

                    case 5:
                        int score = 0;
                        const int Fsize = 20;
                        const int tickMs = 220;
                        int startlength = 3;
                        string[,] field = new string[Fsize, Fsize];
                        for (int y = 0; y < Fsize; y++)
                            for (int x = 0; x < Fsize; x++)
                                field[y, x] = " ";
                        Console.OutputEncoding = System.Text.Encoding.UTF8;
                        int headX = Fsize / 2;
                        int headY = Fsize / 2;
                        string head = "\u263A";
                        int dx = 0, dy = 0;
                        var body = new List<Tuple<int, int>>();
                        for (int i = 1; i < startlength; i++)
                            body.Add(Tuple.Create(headX, headY));


                        Random rnd = new Random();
                        Tuple<int, int> food = SpawnFood(Fsize, rnd, headX, headY, body);

                        var sn = Stopwatch.StartNew();
                        long nextTick = 0;


                        ShowField(food, head, headX, headY, Fsize, body);

                        bool GameLost = false;
                        while (!GameLost)
                        {
                            while (Console.KeyAvailable)
                            {
                                var key = Console.ReadKey(true).Key;
                                switch (key)
                                {
                                    case ConsoleKey.W: if (dy != 1) { dx = 0; dy = -1; } break;
                                    case ConsoleKey.S: if (dy != -1) { dx = 0; dy = 1; } break;
                                    case ConsoleKey.A: if (dx != 1) { dx = -1; dy = 0; } break;
                                    case ConsoleKey.D: if (dx != -1) { dx = 1; dy = 0; } break;
                                }
                            }

                            if (sn.ElapsedMilliseconds >= nextTick)
                            {
                                nextTick += tickMs;
                                if (dx == 0 && dy == 0)
                                {
                                    Thread.Sleep(10);
                                    continue;
                                }
                                int newheadX = headX + dx;
                                int newheadY = headY + dy;
                                bool ate = (newheadX == food.Item1 && newheadY == food.Item2);
                                int CheckCount = ate ? body.Count : body.Count - 1;
                                bool hitBody = false;
                                for (int i = 0; i < CheckCount; i++)
                                {
                                    if (body[i].Item1 == newheadX && body[i].Item2 == newheadY)
                                    {
                                        hitBody = true;
                                        break;
                                    }
                                }
                                if (hitBody)
                                    GameLost = true;

                                if (newheadX < 0 || newheadY < 0 || newheadX > Fsize-1 || newheadY > Fsize-1) GameLost = true;

                                body.Insert(0, Tuple.Create(headX, headY));
                                if (!ate)
                                    body.RemoveAt(body.Count - 1);

                                headX += dx;
                                headY += dy;

                                if (ate)
                                {
                                    score++;
                                    if (body.Count + 1 >= Fsize * Fsize)
                                    {
                                        Console.WriteLine("Победа!");
                                        Console.WriteLine("Счёт: " + score);
                                        Console.WriteLine("Нажмите любую клавишу для выхода");
                                        Console.ReadLine();
                                        break;
                                    }
                                    food = SpawnFood(Fsize, rnd, newheadX, newheadY, body);
                                }
                                ShowField(food, head, headX, headY, Fsize, body);
                            }
                            Thread.Sleep(10);
                            if (GameLost == true) Console.WriteLine("Вы проиграли! Счёт: "+score);
                        }

                        break;
                }
            }
        }

        public static bool ExitProgram()
        {
            Console.WriteLine("Вы Точно хотите выйти? (д/н)");
            string s = Console.ReadLine();
            while (s != "д" && s != "н")
            {
                Console.WriteLine("Введите д/н");
                s = Console.ReadLine();
            }
            if (s == "д")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static Tuple<int, int> SpawnFood(int size, Random rnd, int headX, int headY, List<Tuple<int, int>> body)
        {
            var free = new List<Tuple<int, int>>(size * size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (x == headX && y == headY)
                        continue;
                    bool onBody = false;
                    for (int i = 0; i < body.Count; i++)
                    {
                        if (body[i].Item1 == x && body[i].Item2 == y)
                        {
                            onBody = true;
                            break;
                        }
                    }
                    if (onBody)
                        continue;
                    free.Add(Tuple.Create(x, y));
                }
            }
            return free[rnd.Next(free.Count)];
        }

    }
}
