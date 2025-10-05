using System;

namespace NguyenTheAnh_Task1
{
    class Program
    {
        // Hàm tìm phần tử trong mảng đã sắp xếp
        static string TimPhanTu(int[] mang, int target)
        {
            foreach (int phantu in mang)
            {
                if (phantu == target)
                {
                    return "CÓ";
                }
            }
            return "KHÔNG";
        }

        static void Main(string[] args)
        {
            // Thiết lập console hiển thị UTF-8
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Test case 1
            int[] anh = { 1, 3, 5, 7, 9 };
            int nguyen = 5;
            Console.WriteLine($"Test 1: {TimPhanTu(anh, nguyen)}"); // CÓ

            // Test case 2
            int[] hungyen = { 2, 4, 6, 8, 10 };
            int truong = 7;
            Console.WriteLine($"Test 2: {TimPhanTu(hungyen, truong)}"); // KHÔNG

            // Test case 3
            int[] theanh = { -5, 0, 3, 7, 12 };
            int ngoc = 0;
            Console.WriteLine($"Test 3: {TimPhanTu(theanh, ngoc)}"); // CÓ

            // Test case 4
            int[] minh = { 1, 2, 2, 3, 4 };
            int anhduong = 5;
            Console.WriteLine($"Test 4: {TimPhanTu(minh, anhduong)}"); // KHÔNG

            Console.WriteLine("Hoàn tất Task 1!");
        }
    }
}
