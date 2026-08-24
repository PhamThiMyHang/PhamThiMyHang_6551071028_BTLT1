namespace QuanLyMang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MSSV: 6551071028");
            int[] arr = new int[10];
            for (int i = 0; i <= 9; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int avg = 0;
            int max = arr[0];
            int min = arr[0];
            int countchan = 0;
            int countle = 0;
            foreach (int i in arr)
            {
                sum += i;
                if(i > max)
                {
                    max = i;
                }
                if(i < min)
                {
                    min = i;
                }
                if(i % 2 == 0)
                {
                    countchan++;
                }
                else
                {
                    countle++;
                }
            }
            avg = sum / arr.Length;
            Console.WriteLine("Tong: " + sum);
            Console.WriteLine("Trung binh: " + avg);
            Console.WriteLine("Gia tri lon nhat: " + max);
            Console.WriteLine("Gia tri nho nhat: " + min);
            Console.WriteLine("So luong so chan: " + countchan);
            Console.WriteLine("So luong so le: " + countle);
            Console.WriteLine("Mang nguoc: ");

            for(int i = 9; i >=0; i--) {
                Console.WriteLine(arr[i]+ " ");
            }
        }
    }
}
