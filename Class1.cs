using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace лаба_1
{
    internal class Class1
    {
        static void Main(string[] args)
        {
            //Console.Write("Введите значение типа byte: ");
            //byte b = byte.Parse(Console.ReadLine());
            //Console.WriteLine($"byte: {b}");

            //Console.Write("Введите значение типа sbyte: ");
            //sbyte sb = sbyte.Parse(Console.ReadLine());
            //Console.WriteLine($"sbyte: {sb}");

            //Console.Write("Введите значение типа short: ");
            //short s = short.Parse(Console.ReadLine());
            //Console.WriteLine($"short: {s}");

            //Console.Write("Введите значение типа ushort: ");
            //ushort us = ushort.Parse(Console.ReadLine());
            //Console.WriteLine($"ushort: {us}");

            //Console.Write("Введите значение типа int: ");
            //int i = int.Parse(Console.ReadLine());
            //Console.WriteLine($"int: {i}");

            //Console.Write("Введите значение типа uint: ");
            //uint ui = uint.Parse(Console.ReadLine());
            //Console.WriteLine($"uint: {ui}");

            //Console.Write("Введите значение типа long: ");
            //long l = long.Parse(Console.ReadLine());
            //Console.WriteLine($"long: {l}");

            //Console.Write("Введите значение типа ulong: ");
            //ulong ul = ulong.Parse(Console.ReadLine());
            //Console.WriteLine($"ulong: {ul}");

            //Console.Write("Введите значение типа float: ");
            //float f = float.Parse(Console.ReadLine());
            //Console.WriteLine($"float: {f}");

            //Console.Write("Введите значение типа double: ");
            //double d = double.Parse(Console.ReadLine());
            //Console.WriteLine($"double: {d}");

            //Console.Write("Введите значение типа decimal: ");
            //decimal dec = decimal.Parse(Console.ReadLine());
            //Console.WriteLine($"decimal: {dec}");

            //Console.Write("Введите значение типа char: ");
            //char c = char.Parse(Console.ReadLine());
            //Console.WriteLine($"char: {c}");

            //Console.Write("Введите значение типа bool (true/false): ");
            //bool bo = bool.Parse(Console.ReadLine());
            //Console.WriteLine($"bool: {bo}");

            //Console.Write("Введите значение типа string: ");
            //string str = Console.ReadLine();
            //Console.WriteLine($"string: {str}");


            //НЕЯВНОЕ ПРИВЕДЕНИЕ

            //byte a = 10;
            //int b = a;
            //long c = b;
            //float d = c;
            //double e = a;
            //Console.WriteLine($"byte: {a}, double: {e}");


            // ЯВНОЕ ПРИВЕДЕНИЕ


            //double x = 123.123;
            //int a = (int)x;

            //long o = 9999999999;
            //short s = (short)o;


            //float f = 3.14f;
            //byte b = (byte)f;

            //char ch = 'A';
            //int code = (int)ch;

            //int z = 65;
            //char symbol = (char)z;


            //упаковку и распаковку значимых типов.

            //int value = 100;

            //object obj = value;
            //Console.WriteLine("Упакованно" + obj);

            //int restored = (int)obj;
            //Console.WriteLine("Распакованно: " + restored);






            //работу с неявно типизированной переменной.


            //var number = 1234;
            //var message = "Hello";
            //var pi = 3.14;
            //var A = true;

            //Console.WriteLine($"Тип number: {number.GetType()}");
            //Console.WriteLine($"Тип message: {message.GetType()}");
            //Console.WriteLine($"Тип pi: {pi.GetType()}");
            //Console.WriteLine($"Тип isActive: {A.GetType()}");





            //Nullable


            //int? age = null;
            //if (age == null)
            //{
            //    Console.WriteLine("i do not have you age( ");
            //}
            //else
            //{
            //    Console.WriteLine("age" + age);
            //}



            //задание 1f 



            //var age = 18;
            //age = "AAAAA";
            // ошибка возникает изза того что компилятор определяет один раз тип данных на этапе компиляции






            //ЗАДАНЕИЕ 2 СТРОКИ

            //2а

            //string s1 = "Привет";
            //string s2 = "hello";

            //if (s1 == s2)
            //{
            //    Console.WriteLine("s1 = s2, good");
            //}
            //else
            //{
            //    Console.WriteLine("s1 not == s2");
            //}



            //// 2B

            //string str1 = "Привет";
            //string str2 = "мир";
            //string str3 = "C# — это мощно";

            //// 1. Сцепление (конкатенация)
            //string combined = str1 + ", " + str2 + "!";
            //Console.WriteLine("Сцепление: " + combined);

            //string copy = String.Copy(str1);
            //Console.WriteLine(copy);


            ////2. Копирование
            //string sub = str3.Substring(6, 5);
            //Console.WriteLine("подстрока: " + sub);

            //// 4. разделение строки на слова
            //string[] words = str3.Split(' ');
            //Console.WriteLine("слова:");
            //foreach (var word in words)
            //{
            //    Console.WriteLine("- " + word);
            //}
            //// 5. вставка подстроки в заданную позицию

            //string inserted = str1.Insert(7, "дорогой");
            //Console.WriteLine("После вставки: " + inserted);

            ////6. Удаление подстроки 
            //string removed = str1.Remove(6, 5);
            //Console.WriteLine("после удаления: " + removed);

            ////7. интерполяция строк
            //string name = "Роман";
            //int age = 18;
            //string intro = $"my name {name}, i am {age}";
            //Console.WriteLine("интерполяция: " + intro);










            //Массивы

            //        //1. двухмерный массив
            //        int[,] matrix = new int[3, 3]
            //        {
            //{ 1, 2, 3 },
            //{ 4, 5, 6 },
            //{ 7, 8, 9 }
            //        };

            //        Console.WriteLine("Матрица:");
            //        for (int i = 0; i < matrix.GetLength(0); i++)
            //        {
            //            for (int j = 0; j < matrix.GetLength(1); j++)
            //            {
            //                Console.Write(matrix[i, j] + "\t");
            //            }
            //            Console.WriteLine();
            //        }


            //        // 2.одномерный массив и заменой элемента

            //        string[] words = { "яблоко", "банан", "киви", "груша" };

            //        Console.WriteLine("\nМассив строк:");
            //        foreach (var word in words)
            //        {
            //            Console.WriteLine("- " + word);
            //        }

            //        Console.WriteLine($"Длина массива: {words.Length}");

            //        Console.Write("\nВведите позицию для замены (0–3): ");
            //        int index = int.Parse(Console.ReadLine());

            //        Console.Write("Введите новое значение: ");
            //        string newValue = Console.ReadLine();

            //        words[index] = newValue;

            //        Console.WriteLine("\nОбновлённый массив:");
            //        foreach (var word in words)
            //        {
            //            Console.WriteLine("- " + word);
            //        }
            //        // 3. Ступенчатый массив вещественных чисел с выводом

            //        double[][] jagged = new double[3][];
            //        jagged[0] = new double[2];
            //        jagged[1] = new double[3];
            //        jagged[2] = new double[4];

            //        Console.WriteLine("\nВведите значения для ступенчатого массива:");

            //        for (int i = 0; i < jagged.Length; i++)
            //        {
            //            Console.WriteLine($"Строка {i + 1}:");
            //            for (int j = 0; j < jagged[i].Length; j++)
            //            {
            //                Console.Write($"Элемент [{i}][{j}]: ");
            //                jagged[i][j] = double.Parse(Console.ReadLine());
            //            }
            //        }

            //        Console.WriteLine("\nВывод ступенчатого массива:");
            //        for (int i = 0; i < jagged.Length; i++)
            //        {
            //            Console.Write("Строка " + (i + 1) + ": ");
            //            foreach (var val in jagged[i])
            //            {
            //                Console.Write(val + " ");
            //            }
            //            Console.WriteLine();
            //        }

            ////3. неявно типизированный массив и строка

            //var message = "Привет мир";
            //var nambers = new int[4] { 1, 2, 3, 4 };

            //Console.WriteLine("вывод строки " + message);
            //Console.WriteLine("вывод массива: ");
            //for (int i = 0; i < nambers.Length; i++)
            //{
            //    Console.WriteLine(nambers[i]);
            //}


            //// 4. КОРТЕДЖИ


            //// 1.кортеж из 5 элементов 

            //(int, string, char, string, ulong) myTuple = (42, "Привет", 'A', "Мир", 9999999999);


            //// 2. вывод кортеджей
            //Console.WriteLine("Целый кортеж: " + myTuple);
            //Console.WriteLine($"Элементы 1, 3, 4: {myTuple.Item1}, {myTuple.Item3}, {myTuple.Item4}");

            //// 3. 

            //(int number, string greeting, char symbol, string word, ulong bigNumber) = myTuple;
            //Console.WriteLine($"Распаковано: {number}, {symbol}, {word}");


            //var (n, s1, c, s2, ul) = myTuple;
            //Console.WriteLine($"Распаковано через var: {n}, {c}, {s2}");


            //var (_, _, third, _, _) = myTuple;
            //Console.WriteLine($"Только третий элемент: {third}");



            //// 4. сравнение кортеджей
            //var tuple1 = (1, "one", 'A', "alpha", 100UL);
            //var tuple2 = (1, "one", 'A', "alpha", 100UL);

            //Console.WriteLine("Равны ли tuple1 и tuple2? " + (tuple1 == tuple2)); // true

            //var tuple3 = (2, "two", 'B', "beta", 200UL);
            //Console.WriteLine("Равны ли tuple1 и tuple3? " + (tuple1 == tuple3)); // false







            ////5. создание локальной функции main
            //int[] numbers = { 1, 2, 3 };
            //string text = "Привет";

            //(int max, int min, int sum, char firstchar) Analyze(int[] arr, string str)
            //{
            //    int max = int.MinValue;
            //    int min = int.MaxValue;
            //    int sum = 0;

            //    foreach (int num in arr) {
            //        if (num > max) max = num;
            //        if (num < min) min = num;
            //        sum += num;
            //    }

            //    char firstChar = string.IsNullOrEmpty(str) ? '?' : str[0];

            //    return (max, min, sum, firstChar);


            //}

            //var result = Analyze(numbers, text);
            //Console.WriteLine($"Максимальное число из массива:  {result.max}, Минимальное число из массива: {result.min} , Сумма всех чисел массива: {result.sum}, Первая буква из слова Привет: {result.firstchar} ");





            //6. Работа с checked/unchecked
            Chackedfun();
            UnChackedfun();


            void Chackedfun(){
                try
                {
                    checked
                    {
                        int max = int.MaxValue;
                        int result = max + 1;
                        Console.WriteLine(result);
                    }
                }
                catch (OverflowException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            void UnChackedfun()
            {
                unchecked{
                    int max = int.MaxValue;
                    int result = max + 1;
                    Console.WriteLine(result);
                }
            }
        }
    }
}
