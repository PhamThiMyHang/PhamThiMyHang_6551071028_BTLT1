namespace XepLoaiHocSinh
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MSSV: 6551071028");

            Console.WriteLine("Nhap diem trung binh: ");
            double diemTrungBinh = double.Parse(Console.ReadLine());

            if (9.0 <= diemTrungBinh && diemTrungBinh <= 10.0)
            {
                Console.WriteLine("Xep loai: Xuat sac");
            }
            else if (8.0 <= diemTrungBinh && diemTrungBinh < 9.0)
            {
                Console.WriteLine("Xep loai: Gioi");
            }
            else if (6.5 <= diemTrungBinh && diemTrungBinh < 8.0)
            {
                Console.WriteLine("Xep loai: Kha");
            }
            else if (5.0 <= diemTrungBinh && diemTrungBinh < 6.5)
            {
                Console.WriteLine("Xep loai: Trung binh");
            } else if (diemTrungBinh < 5 && diemTrungBinh >= 0)
            {
                Console.WriteLine("Xep loai: Yeu");   
            }
            else
            {
                Console.WriteLine("Diem khong hop le");
            }
        }
    }
}
