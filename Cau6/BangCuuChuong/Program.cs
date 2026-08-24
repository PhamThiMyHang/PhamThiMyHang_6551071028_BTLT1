namespace BangCuuChuong
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MSSV: 6551071028");

            do
            {
                Console.WriteLine("Nhap so nguyen duong n: ");
                int n;
                do
                {
                    n = Convert.ToInt32(Console.ReadLine());
                    if (n < 1 || n > 9)
                    {
                        Console.WriteLine("Vui long nhap so nguyen duong hop le (1-9)");
                    }

                } while (n < 1 || n > 9);
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{n} x {i} = {n * i}");
                }
                Console.WriteLine("Ban co muon tiep tuc khong? (y/n)");
            } while (Console.ReadLine().ToLower() == "y");
        }
    }
}
