using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace laba10_home_c
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //задание 1 
            //var student = new
            //{
            //    Name = "Dinara",
            //    Age = 18,
            //    Group = "ISP-232"
            //};
            //Console.WriteLine(student);
            //var students = new[]
            //{
            //    new { Name = "diana", Age = 18, Group = "ISP-232" },
            //    new { Name = "arina", Age = 18, Group = "ISP-232" },
            //    new { Name = "saha", Age = 18, Group = "ISP-232" },
            //    new { Name = "dinara", Age = 18, Group = "ISP-232" },
            //    new { Name = "dina", Age = 18, Group = "ISP-232" },

            //};
            //Console.WriteLine("| Имя | Лет | Группа |");
            //foreach (var i in students)
            //{
            //    Console.WriteLine($"|{i.Name}|{i.Age}|{i.Group}|");
            //    Console.WriteLine("+_____+_____+_____+");
            //}
            //задание 2
            //List<int> numbers = new List<int>();
            //for (int i = 1; i < 21; i++)
            //{
            //    numbers.Add(i);
            //}
            //var even = numbers.FindAll(x => x % 2 == 0);
            //var multiples = numbers.FindAll(x => x % 3 == 0);
            //foreach ( int i in even)
            //{
            //    Console.WriteLine(i);

            //}
            //Console.WriteLine("--------------");
            //foreach ( int i in multiples)
            //{
            //    Console.WriteLine(i);
            //}
            //задание 3 
            //var items = new List<IPrintable>
            //{
            //    new Book {Name = "война и мир" , Number =123423},
            //    new Book {Name = "азбука" , Number =7657},
            //    new Magazine {Name = "все звезды" , Number =123}
            //};
            //foreach ( var item in items)
            //{
            //    item.PrintInfo();
            //}
            //задание 4
            //List<string> cities = new List<string> { "Уфа", "Москва", " Волгоград" , "Калининград"};
            //var k = cities.Where(x => x.StartsWith('К'));
            //var s = cities.OrderBy(x => x.Length);
            //var l = cities.Where(x => x.Length > 6);
            //foreach ( var c in k)
            //{
            //    Console.WriteLine(c);
            //}
            //Console.WriteLine("=============");
            //foreach (var c in s)
            //{
            //    Console.WriteLine(c);
            //}
            //Console.WriteLine("=============");
            //foreach (var c in l)
            //{
            //    Console.WriteLine(c);
            //}
            //задание 5
            //Console.WriteLine("Ждём данные…");
            //Console.WriteLine(await GetIntAsync());
            //Console.WriteLine("Данные получены!");
            //задание 6 
            var person = new List<IPerson>
            {
                new Student {Name = "динара" , Age = 21 , Group = "ISP-232"},
                new Student {Name = "диана" , Age = 41 , Group = "ISP-232"},
                new Student {Name = "арина" , Age = 12 , Group = "ISP-232"},
                new Student {Name = "саша" , Age = 4 , Group = "ISP-232"},
                new Teacher {Name = "дмитрий" ,Departments="математика"},
                new Teacher {Name = "ольга" , Departments="информатика"},
            };
            var stud = person.OfType<Student>().Where(x => x.Age > 20).OrderBy(x=>x.Name);
            var teach = person.OfType<Teacher>().Where(x => x.Departments=="математика").OrderBy(x=>x.Name);
            foreach (var student in stud)
            {
                student.GetDescription();
            }
            foreach (var student in teach)
            {
                student.GetDescription();
            }

        }
        static async Task<int> GetIntAsync()
        {
            await Task.Delay(5000);
            return 2;
        }
        
    }
}
