using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _03._10_PLINQ.Interlocked.Sinhronization
{
    internal class Program
    {
        sealed class Resume
        {
            public string Name = "";
            public string City = "";
            public int ExperienceYears;
            public int Salary;
            public string Path = "";
        }
        static void Main(string[] args)
        {
        /*
        //"C:\Users\user\Desktop\test.txt"
        Console.Write("Путь к файлу: ");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не найден.");
            return;
        }
        string text = File.ReadAllText(path);

        var nums = Regex.Matches(text, @"-?\d+")
                    .Cast<Match>()
                    .AsParallel()
                    .Select(m => int.Parse(m.Value))
                    .ToArray();
        */

        //Завдання 1
        //Додаток зчитує набір цілих значень з файлу у список.Необхідно порахувати кількість унікальних значень.
        //Для розв'язання задачі використовуйте можливості PLINQ.

        //int uniqueCount = nums.AsParallel().Distinct().Count();

        //Console.WriteLine($"Кол-во уникальных значений: {uniqueCount}");


        //Завдання 2
        //Додаток зчитує набір цілих значень з файлу в список.
        //Необхідно порахувати максимальну довжину зростаючої послідовності чисел.Для розв'язання задачі використовуйте можливості PLINQ.
        //Наприклад: 1 2 8 - 1 4 2 7 9 15 5 Довжина найбільшої зростаючої послідовності 4. Послідовність: 2 7 9 15

        /*
        List<int> seq; // список для хранения самой последовательности
        int length = LIS_Simple(nums, out seq);

        Console.WriteLine($"Длина наибольшей ростущей последовательности: {length}");
        Console.WriteLine("Последовательность: " + string.Join(" ", seq));
        */


        //Завдання 3
        //Додаток зчитує набір цілих значень з файлу у список.
        //Необхідно порахувати максимальну довжину послідовності додатних чисел.
        //Для розв'язання задачі використовуйте можливості PLINQ. Наприклад: 1 2 8 - 1 4 2 7 9 15 5
        //Довжина найбільшої позитивної послідовності 6. Послідовність: 4 2 7 7 9 15 5 5

        /*
        // Находим самый длинный ПОДРЯД отрезок > 0
        int bestLen = 0, bestStart = -1;
        int curLen = 0, curStart = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > 0)
            {
                if (curLen == 0) curStart = i;
                curLen++;
                if (curLen > bestLen)
                {
                    bestLen = curLen;
                    bestStart = curStart;
                }
            }
            else
            {
                curLen = 0;
            }
        }

        Console.WriteLine($"Длина наибольшей позитивной последовательности: {bestLen}");
        if (bestLen > 0)
        {
            var slice = nums.Skip(bestStart).Take(bestLen);
            Console.WriteLine("Последовательность: " + string.Join(" ", slice));
        }
        */

        //Завдання 4
        //Створіть додаток для аналізу масиву резюме. Кожне резюме міститься у файлі.
        //Формат файлу фіксований.Користувач може завантажити одне резюме, кілька резюме або всі резюме в папці.
        //Завантаження резюме виконується за допомогою механізмів паралельного програмування. Додаток має підтримувати такі звіти:
        //Найдосвідченіший кандидат(за кількістю років досвіду). Найбільш недосвідчений кандидат(за кількістю років досвіду).
        //Кандидати з одного міста. Кандидат із найнижчими зарплатними вимогами. Кандидат із найвищими зарплатними вимогами.
        //Використовуйте механізми паралельного програмування для формування звітів. Звіти відображаються у вікні програми.

         /*
        //"C:\Users\user\Desktop\TestResumes"
            Console.Write("Путь к папке с резюме: ");
            string folder = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
            {
                Console.WriteLine("Папку не найдено.");
                return;
            }

            // берём все .txt (с подпапками)
            var files = Directory.EnumerateFiles(folder, "*.txt", SearchOption.AllDirectories).ToArray();

            // Загружаем и парсим ПАРАЛЛЕЛЬНО (PLINQ)
            var resumes = files.AsParallel()
                               .Select(TryParse)
                               .Where(r => r != null)
                               .Cast<Resume>()
                               .ToList();

            if (resumes.Count == 0)
            {
                Console.WriteLine("Резюме не найдено.");
                return;
            }

            // Отчёты
            var mostExp = resumes.OrderByDescending(r => r.ExperienceYears).First();
            var leastExp = resumes.OrderBy(r => r.ExperienceYears).First();
            var minSal = resumes.OrderBy(r => r.Salary).First();
            var maxSal = resumes.OrderByDescending(r => r.Salary).First();

            Console.WriteLine($"Наиболее опытные: {mostExp.Name} — {mostExp.ExperienceYears} р. — {mostExp.City} — ₴{mostExp.Salary}");
            Console.WriteLine($"Наименее опытные: {leastExp.Name} — {leastExp.ExperienceYears} р. — {leastExp.City} — ₴{leastExp.Salary}");
            Console.WriteLine($"Самые высокие требования: {minSal.Name} — ₴{minSal.Salary} — {minSal.City} — {minSal.ExperienceYears} р.");
            Console.WriteLine($"Самые низкие требования: {maxSal.Name} — ₴{maxSal.Salary} — {maxSal.City} — {maxSal.ExperienceYears} р.");

            // Кандидаты с одного города
            Console.Write("\nВведите город для фильтра (или нажмите Enter, чтоб пропустить): ");
            string city = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(city))
            {
                var sameCity = resumes.Where(r => string.Equals(r.City, city, StringComparison.OrdinalIgnoreCase))
                                      .ToList();

                if (sameCity.Count == 0)
                {
                    Console.WriteLine($"Кандидаты с города «{city}» не найдено.");
                }
                else
                {
                    Console.WriteLine($"\nКандидаты с города «{city}»:");
                    foreach (var r in sameCity)
                        Console.WriteLine($"- {r.Name}: {r.ExperienceYears} р., ₴{r.Salary}");
                }
            }
            else
            {
                // Если город не указан — дадим небольшой обзор по городам (топ-5)
                Console.WriteLine("\nТоп городов по кол-ву кандидатов:");
                foreach (var g in resumes.GroupBy(r => r.City).OrderByDescending(g => g.Count()).Take(5))
                    Console.WriteLine($"{g.Key}: {g.Count()}");
            }
         */
        }

        // простой парсер key=value; если что-то не так — возвращаем null
        static Resume TryParse(string path)
        {
            try
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                foreach (var line in File.ReadAllLines(path))
                {
                    var parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length == 2)
                        dict[parts[0].Trim()] = parts[1].Trim();
                }

                var r = new Resume();
                r.Name = dict.ContainsKey("Name") ? dict["Name"] : System.IO.Path.GetFileNameWithoutExtension(path);
                r.City = dict.ContainsKey("City") ? dict["City"] : "";
                if (dict.ContainsKey("ExperienceYears")) int.TryParse(dict["ExperienceYears"], out r.ExperienceYears);
                if (dict.ContainsKey("Salary")) int.TryParse(dict["Salary"], out r.Salary);
                r.Path = path;
                return r;
            }
            catch
            {
                return null; // файл битый или доступ запрещен — просто пропускаем
            }
        }

        static int LIS_Simple(int[] a, out List<int> seq)
        {
            seq = new List<int>(); // сюда потом запишем результат

            int n = a.Length;
            if (n == 0) return 0;

            int[] dp = new int[n];     // длина на каждой позиции
            int[] prev = new int[n];   // чтобы восстановить последовательность
            for (int i = 0; i < n; i++)
            {
                dp[i] = 1;
                prev[i] = -1;
            }

            int bestLen = 1, bestEnd = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (a[j] < a[i] && dp[j] + 1 > dp[i])
                    {
                        dp[i] = dp[j] + 1;
                        prev[i] = j;
                    }
                }

                if (dp[i] > bestLen)
                {
                    bestLen = dp[i];
                    bestEnd = i;
                }
            }

            // восстановление последовательности
            int k = bestEnd;
            while (k != -1)
            {
                seq.Add(a[k]);
                k = prev[k];
            }

            seq.Reverse();
            return bestLen;
        }

    }
    
}
