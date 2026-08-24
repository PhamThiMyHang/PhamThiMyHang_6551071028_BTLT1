namespace TinhTongDay
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MSSV: 6551071028");


            Console.WriteLine("Nhap so nguyen duong n: ");
            int n;
            do
            {
                n = Convert.ToInt32(Console.ReadLine());
                if (n <= 0)
                {
                    Console.WriteLine("Vui long nhap so nguyen duong");
                }

            } while (n <= 0);

            long sum = 0;
            long sumchan = 0;
            long sumle = 0;
            for (int i = 1; i <= n; i++)
            {
                sum = sum + i;
                if (i % 2 == 0)
                {
                    sumchan = sumchan + i;
                }
                else
                {
                    sumle = sumle + i;
                }
            }
            Console.WriteLine($"Tong cac so chan tu 1 den {n} la: {sumchan}");
            Console.WriteLine($"Tong cac so le tu 1 den {n} la: {sumle}");
            Console.WriteLine($"Tong cac so tu 1 den {n} la: {sum}");

            long giaithua = 1;
            int temp = n;

            while (temp > 0) { 
                giaithua = giaithua * temp;
                temp--;            }
            ;
            Console.WriteLine($"Giai thua cua {n} la: {giaithua}");

        }
    }
}
