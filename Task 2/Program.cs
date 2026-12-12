namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal smallitemprice = 25m;
            const decimal largeitemprice = 35m;
            const decimal taxrate = 0.14m;

            Console.Write("enter customer name:");
            string name = Console.ReadLine();

            Console.Write("enter small items:");
            int smallitems = int.Parse(Console.ReadLine());

            Console.Write("enter large items:");
            int largeitems = int.Parse(Console.ReadLine());

            decimal subtotal = (smallitems * smallitemprice) + (largeitems * largeitemprice);
            decimal tax = subtotal * taxrate;
            decimal total = subtotal + tax;

            Console.WriteLine("customer:" + name);
            Console.WriteLine("subtotal:" + subtotal.ToString("c2"));
            Console.WriteLine("tax:" + tax.ToString("c2"));
            Console.WriteLine("final total:" + total.ToString("c2"));



            List<string> students = new List<string>();

            students.Add("ahmed");
            students.Add(" ali");
            students.Add("mahmoud");

            students.Sort();
            students.Remove("ali");
            students.Sort();

            Console.WriteLine("students:" + string.Join(",", students));
            Console.WriteLine("count:" + students.Count);




        }
    }
}