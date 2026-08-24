namespace MayTinhDonGian
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write(" MSSV: 6551071028 ");

            Console.Write(" a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write(" b: ");
            double b = double.Parse(Console.ReadLine());

            Console.WriteLine("a + b = " + (a + b));
            Console.WriteLine("a - b = " + (a - b));
            Console.WriteLine("a * b = " + (a * b));

            if (b != 0)
            {

                Console.WriteLine(" a /b = " + ((int)a / (int)b));

                Console.WriteLine("a % b = " + ((int)a % (int)b));
            }
            else
            {
                Console.WriteLine("Chia: Không thể chia cho 0");
                Console.WriteLine("Chia lấy phần nguyên: Không thể chia cho 0");
                Console.WriteLine("Chia lấy phần dư: Không thể chia cho 0");
            }
            Console.WriteLine("a^b = " + Math.Pow(a, b));

            Console.WriteLine("Hello, World!");
        }
    }
}
