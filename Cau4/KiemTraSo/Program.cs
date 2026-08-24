namespace KiemTraSo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MSSV: 6551071028");

            Console.Write("n:  ");
            int n = int.Parse(Console.ReadLine());

  
            if (n > 0)
            {
                Console.WriteLine("So duong");
            }
            else if (n < 0)
            {
                Console.WriteLine("So am");
            }
            else
            {
                Console.WriteLine("So 0");
            }

            if (n % 2 == 0)
            {
                Console.WriteLine("So chan");
            }
            else
            {
                Console.WriteLine("So le");
            }

            if (n % 3 == 0)
            {
                Console.WriteLine(" Chia het cho 3");
            }
            else
            {
                Console.WriteLine("Khong chia het cho 3");
            }

            if (n % 2 == 0 && n % 3 == 0)
            {
                Console.WriteLine("So do chia het cho ca 2 va 3");
            }
            else
            {
                Console.WriteLine("So do khong chia het cho ca 2 va 3");
            }
        }
    }
}
