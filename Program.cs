namespace Reveision_linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region list and eunmbrble
            //var number = new List<int> { 2, 3, 45, 1, 90, 12, 456 };
            //var rev = number.Where(n => n > 100).ToList();
            //foreach(int n in rev) 
            //    Console.WriteLine( n);
            //var nums = new List<int> { 5, 10, 15, 20 };

            //// وصف للكمبيوتر
            //IEnumerable<int> filtered = nums.Where(n => n > 10);

            //// نطبع مرة 1
            //foreach (var n in filtered) Console.WriteLine(n);

            //// نطبع مرة 2
            //foreach (var n in filtered) Console.WriteLine(n);
            //var number = new List<int> { 100, 200, 230 };
            //IEnumerable<int> numbers = number.Where(i => i > 200);
            //foreach (int i in numbers) 
            //        Console.WriteLine( i);
            //var nums = new List<int> { 1, 2, 3, 4, 5 };
            //var listNumbers = nums.Where(n => n > 2).ToList(); // دلوقتي List فعلية

            //Console.WriteLine(listNumbers.Count); // نقدر نستخدم Count
            //listNumbers.Add(10); // ممكن نضيف عناصر
            //Console.WriteLine(string.Join(", ", listNumbers));
            //foreach (var number in nums) 
            //    Console.WriteLine( number);
            //var names = new List<string> { "ahmed", "mohamed" };
            //IEnumerable<string> names2 = names.Select(x => x.ToUpper());
            //foreach (var name in names2) 
            //    Console.WriteLine( name);
            //var number = new List<int> { 1, 4, 6 };
            //int frist =number.First(n=> n > 6);
            //Console.WriteLine( frist);

            //var number = new List<int> { 1, 4, 6 };
            //int frist = number.FirstOrDefault(n => n > 6);
            //Console.WriteLine(frist);
            #endregion

            #region Linq FUNction 
            //var number = new List<int> { 1, 4, 6, 61, 3, 5, 7, 8, 9, };
            ////where flitter data
            //var num= number.Where(n=> n >50).ToList();
            //foreach(var n in num) 
            //    Console.WriteLine( n);
            //var employee = new[]{
            //new { Name = "Ali", Salary = 5000, Department = "IT" },
            //new { Name = "Ali", Salary = 7000, Department = "HR" },
            //new { Name = "Omar", Salary = 4000, Department = "IT" },
            //new { Name = "Sara", Salary = 6000, Department = "Finance" }
            //};


            //var FRIST = employee.Count(e => e.Name == "Ali");
            //Console.WriteLine(FRIST);
            //var FRIST = employee.First(e => e.Name == "Ali");
            //Console.WriteLine( FRIST);
            //var Filtered = employee.OrderBy(x => x.Salary).ToList();
            //foreach (var item in Filtered)
            //{
            //    Console.WriteLine(item);

            //}
            //var Filtered = employee.Select(x => x.Name.ToLower()).ToList();
            //foreach (var item in Filtered)
            //{
            //    Console.WriteLine(item);

            //}

            //var Filtered = employee.Where(e => e.Salary == 7000 && 

            //e.Department == "HR");
            //foreach (var item in Filtered)
            //{
            //    Console.WriteLine( item);

            //}
            //Any — تحقق لو فيه عنصر يحقق شرط
            #endregion




        }
    }
}
