namespace XuLyChuoi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MSSV: 6551071028");
            
            Console.Write("Nhap ho ten: ");
            string hoTen = Console.ReadLine();

            Console.WriteLine("Do dai chuoi: " + hoTen.Length);

            Console.WriteLine(" HOA: " + hoTen.ToUpper());

            Console.WriteLine("thuong: " + hoTen.ToLower());

            string chuoiTrim = hoTen.Trim();
            Console.WriteLine("Sau khi xoa dau cach: " + chuoiTrim);

            Console.WriteLine("Check chuoi Nguyen : "
                + chuoiTrim.Contains("Nguyen"));

            string[] mangTu = chuoiTrim.Split(' ',
                StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Cac tu:");

            foreach (string tu in mangTu)
            {
                Console.WriteLine(tu);
            }

            string ketQua = String.Join("-", mangTu);

            Console.WriteLine("Chuoi sau khi ghep: " + ketQua);
        }
    
    }
}
