namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /////////////////////////////////////////////////////////////////////////
            decimal smallPrice = 25m;
            decimal largePrice = 35m;
            decimal taxRate = 0.14m;
            double taxPercent = 14;

            Console.Write("Enter customer name: ");
            string name = Console.ReadLine();

            Console.Write("Enter number of small items: ");
            int small = int.Parse(Console.ReadLine());

            Console.Write("Enter number of large items: ");
            int large = int.Parse(Console.ReadLine());

            decimal subtotal = small * smallPrice + large * largePrice;
            decimal tax = subtotal * taxRate;
            decimal total = subtotal + tax;

            Console.WriteLine("Customer: " + name);
            Console.WriteLine("Subtotal: " + subtotal.ToString("C2"));
            Console.WriteLine("Tax (" + taxPercent + "%): " + tax.ToString("C2"));
            Console.WriteLine("Final Total: " + total.ToString("C2"));

            /////////////////////////////////////////////////////////////////////////////////////////////
            List<string> students = new List<string>();
            students.Add("Omar");
            students.Add("Sara");
            students.Add("Khaled");

            students.Insert(1, "Ahmed");
            students.Remove("Sara");
            students.Sort();

            Console.WriteLine(string.Join(", ", students));
            Console.WriteLine("Count: " + students.Count);

            ////////////////////////////////////////////////////////////////////////////////////////////
            Dictionary<int, string> ids = new Dictionary<int, string>();
            ids.Add(101, "Omar");
            ids.Add(102, "Sara");
            ids.Add(103, "Khaled");

            Console.Write("Enter student ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine(ids[id]);
        }
    }
}