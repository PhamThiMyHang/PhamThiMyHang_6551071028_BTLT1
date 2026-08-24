namespace DemSoNguyenTo
{
    internal class Program
    {
        static public int KiemTraNguyenTo(int n)
        {
            if(n < 2)
            {
                return 0;
            }else
            {
                for(int i=2; i<= Math.Sqrt(n); i++) {
                    if(n % i == 0)
                    {
                        return 0;
                    }
                }
                return 1;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine(" MSSV: 6551071028");
            try
            {
                Console.Write(" n (n <= 1000): ");
                int n = int.Parse(Console.ReadLine());

                if (n <= 0 || n > 1000)
                {
                    Console.WriteLine("n nguyen va n <= 1000.");
                    return;
                }

                int dem = 0;
                for (int i = 3; i <= n; i++)
                {
                    if (KiemTraNguyenTo(i) == 1)
                    {
                        Console.WriteLine(i + " ");
                        dem++;
                    }
                }
                Console.WriteLine("so so nguyen to tu 3 den " + n + " la: " + dem);
            }

            catch (FormatException)
            {
                Console.WriteLine("Loi!");
            }
        }
    }
}
