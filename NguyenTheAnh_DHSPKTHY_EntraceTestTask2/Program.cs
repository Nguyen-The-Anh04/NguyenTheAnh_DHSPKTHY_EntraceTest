using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NguyenTheAnh_DHSPKTHY_EntraceTestTask2
{
    class Program
    {
        static void Main()
        {
            // Ví dụ 1
            int[] nangXuat1 = { -2, 1, -3, 4, -1 };
            Console.WriteLine("Output: " + DoDaiDoanTotNhat(nangXuat1)); // 1

            // Ví dụ 2
            int[] nangXuat2 = { -1, 2, 3, -2, 5, -3 };
            Console.WriteLine("Output: " + DoDaiDoanTotNhat(nangXuat2)); // 4
        }

        static int DoDaiDoanTotNhat(int[] mang)
        {
            int maxHienTai = mang[0];   // tổng hiện tại
            int maxChung = mang[0];     // tổng lớn nhất
            int doDaiHienTai = 1;       // độ dài đoạn hiện tại
            int doDaiChung = 1;         // độ dài đoạn lớn nhất
            int batDau = 0;             // chỉ số bắt đầu đoạn hiện tại

            for (int i = 1; i < mang.Length; i++)
            {
                if (maxHienTai + mang[i] < mang[i])
                {
                    maxHienTai = mang[i];
                    doDaiHienTai = 1;
                    batDau = i;
                }
                else
                {
                    maxHienTai += mang[i];
                    doDaiHienTai = i - batDau + 1;
                }

                if (maxHienTai > maxChung)
                {
                    maxChung = maxHienTai;
                    doDaiChung = doDaiHienTai;
                }
            }

            return doDaiChung;
        }
    }
}
