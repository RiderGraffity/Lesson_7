namespace Lesson_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IMath math = new Vector(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            Console.WriteLine(math.Max());
            Console.WriteLine(math.Min());
            Console.WriteLine(math.Avg());
            Console.WriteLine(math.Search(1));
            Console.WriteLine("---------------------------------");
            ISort sort = new Vector(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            sort.SortByParam(true);
            Console.WriteLine(sort.ToString());
            
            sort.SortByParam(false);
            Console.WriteLine(sort.ToString());
            
            sort.SortAsc();
            Console.WriteLine(sort.ToString());
            
            sort.SortDesc();
            Console.WriteLine(sort.ToString());

        }
    }
}
