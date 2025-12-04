using System.Threading.Tasks;

namespace lab10dz
{
    internal class Program
    {

        /*static async Task<int> GetDataAsync()
        { 
            await Task.Delay(2000);
            return 52;
        }*/

        /*static async Task<List<Student>> LoadStudentsAsync()
        {
            Console.WriteLine("Загрузка списков...");
            await Task.Delay(2000);

            return new List<Student>
            {
                new Student { Name = "Вика", Age = 17, Group = "ЗСП-251" },
                new Student { Name = "Маша", Age = 16, Group = "ЗСП-251" },
                new Student { Name = "Паша", Age = 19, Group = "ИСП-232" },
                new Student { Name = "Леша", Age = 20, Group = "ЮСП-231" },
                new Student { Name = "Дима", Age = 19, Group = "ИСП-241" }
            };
        }*/


        static async Task Main(string[] args)
        {
            /*List<IPerson> spisok = new List<IPerson>
            {
                new Student { Name = "Вика", Age = 22, Group = "ЗСП-251" },
                new Student { Name = "Маша", Age = 16, Group = "ЗСП-251" },
                new Student { Name = "Паша", Age = 19, Group = "ИСП-232" },
                new Student { Name = "Леша", Age = 21, Group = "ЮСП-231" },
                new Student { Name = "Дима", Age = 19, Group = "ИСП-241" },
                new Teacher { Name = "Денис Александрович", Age = 27, ObjectWork = "IT-технологии" },
                new Teacher { Name = "Елена Евгеньевна", Age = 27, ObjectWork = "Экономический" },
                new Teacher { Name = "Ольга Викторовна", Age = 27, ObjectWork = "IT-технологии" }
            };

            var st20 = spisok.OfType<Student>().Where(i => i.Age > 20);
            Console.WriteLine("Все студенты старше 20 лет: ");
            foreach (var i in st20)
            {   
                Console.WriteLine(i.GetDescription());
            }

            Console.WriteLine("=================");

            var iT = spisok.OfType<Teacher>().Where(i => i.ObjectWork == "IT-технологии");
            Console.WriteLine("Преподаватели кафедры - IT-технологии: ");
            foreach (var i in iT)
            {
                Console.WriteLine(i.GetDescription());
            }

            Console.WriteLine("=================");

            var loadst = LoadStudentsAsync().Result;
            foreach (var i in loadst)
            {
                Console.WriteLine(i.GetDescription());
            }

            Console.WriteLine("=================");

            var sortName = spisok.OrderBy(i => i.Name);
            Console.WriteLine("Сортировка по имени: ");
            foreach (var i in sortName)
            {
                Console.WriteLine(i.GetDescription());
            }*/

            /*Console.WriteLine("Ждём данные...");
            int res = await GetDataAsync();
            Console.WriteLine($"Данные получены! {res}");*/

            /*var student = new Student1 { Name = "Анна", Age = 18, Group = "ИСП-231" };

            Console.WriteLine($"Имя: {student.Name}, Возраст: {student.Age}, Группа: {student.Group}");

            var students = new[]
            {
                new { Name = "Вика", Age = 17, Group = "ЗСП-251" },
                new { Name = "Маша", Age = 16, Group = "ЗСП-251" },
                new { Name = "Паша", Age = 19, Group = "ИСП-232" },
                new { Name = "Леша", Age = 20, Group = "ЮСП-231" },
                new { Name = "Дима", Age = 19, Group = "ИСП-241" }
            };

            Console.WriteLine("Список студентов: ");
            foreach (var i in students)
            {
                Console.WriteLine($"{i.Name}, {i.Age}, {i.Group}");

            }*/

            /*List<int> nums = new List<int>();
            for (int i = 1; i <= 20; i++)
            {
                nums.Add(i);
            }

            var num1 = nums.FindAll(n => n % 2 == 0);
            Console.WriteLine("Только четные числа: ");
            Console.WriteLine(string.Join(",", num1));

            var num2 = nums.FindAll(n => n % 3 == 0);
            Console.WriteLine("Только числа, кратные 3: ");
            Console.WriteLine(string.Join(",", num2));*/

            /*List<IPrintable> printables = new List<IPrintable>
            {
                new Book { Name = "Война и мир", Author = "Толстой" },
                new Book { Name = "Мастер и Маргарита", Author = "Булгаков" },
                new Magazine { Name = "Сок", Count = 10, Price = 60 },
                new Magazine { Name = "Хлеб", Count = 10, Price = 40 }
            };

            foreach (var i in printables)
            {
                i.PrintInfo();
            }*/

            /*string[] citys =
            {
               "Волгоград", "Волжский", "Краснодар", "Казань", "Москва", "Пенза", "Калининград"
            };

            var cK = citys.Where(i => i.StartsWith("К"));
            Console.WriteLine($"Города начинающиеся на К: {cK}");

            var cLen = citys.OrderBy(i => i.Length);
            Console.WriteLine("Города отсортированные по длине: ");
            Console.WriteLine(string.Join(",", cLen));

            var cLen6 = citys.Where(i => i.Length > 6);
            Console.WriteLine("Cписок городов длиной более 6 символов: ");
            Console.WriteLine(string.Join(",", cLen6));*/



        }
    }
}
