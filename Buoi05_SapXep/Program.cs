using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class SinhVien
{
    public string MaSV;
    public string HoTen;
    public string NgaySinh;
    public string QueQuan;
    public string Lop;
    public double DiemTB;
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Bai 1 - Chuong 7 ===");
        Bai1_Chuong7();

        Console.WriteLine("\n=== Bai 2 - Chuong 7 ===");
        Bai2_Chuong7();

        Console.WriteLine("\n=== Bai 3 - Phan 5 ===");
        Bai3_Phan5();

        Console.WriteLine("\n===Bai 4 - Phan 5 ===");
        Bai4_Phan5();
    }
    static SinhVien NhapSinhVien3Mon()
    {
        SinhVien sv = new SinhVien();
        Console.Write("  Ma SV: ");
        sv.MaSV = Console.ReadLine().Trim();
        Console.Write("  Ho ten: ");
        sv.HoTen = Console.ReadLine().Trim();
        Console.Write("  Diem mon 1: ");
        double m1 = double.Parse(Console.ReadLine());
        Console.Write("  Diem mon 2: ");
        double m2 = double.Parse(Console.ReadLine());
        Console.Write("  Diem mon 3: ");
        double m3 = double.Parse(Console.ReadLine());
        sv.DiemTB = (m1 + m2 + m3) / 3;
        return sv;
    }
    static void InSV(SinhVien sv)
    {
        Console.WriteLine(sv.MaSV + " | " + sv.HoTen + " | " + Math.Round(sv.DiemTB, 2));
    }
    static void HoanDoiSV(SinhVien[] ds, int i, int j)
    {
        SinhVien tg = ds[i];
        ds[i] = ds[j];
        ds[j] = tg;
    }
    static void BubbleSortDiemGiamDan(SinhVien[] ds)
    {
        int n = ds.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (ds[j].DiemTB < ds[j + 1].DiemTB)
                {
                    HoanDoiSV(ds, j, j + 1);
                }
            }
        }
    }
    static void InsertionSortTheoTen(SinhVien[] ds)
    {
        int n = ds.Length;
        for (int i = 1; i < n; i++)
        {
            SinhVien x = ds[i];
            int j = i - 1;
            while (j >= 0 && string.Compare(ds[j].HoTen, x.HoTen, StringComparison.OrdinalIgnoreCase) > 0)
            {
                ds[j + 1] = ds[j];
                j--;
            }
            ds[j + 1] = x;
        }
    }
    static void Bai1_Chuong7()
    {
        Console.Write("Nhap so sinh vien n: ");
        int n = int.Parse(Console.ReadLine());
        SinhVien[] ds = new SinhVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Sinh vien thu " + (i + 1) + ":");
            ds[i] = NhapSinhVien3Mon();
        }
        BubbleSortDiemGiamDan(ds);
        Console.WriteLine("Danh sach sap xep theo diem trung binh giam dan:");
        for (int i = 0; i < n; i++)
        {
            InSV(ds[i]);
        }
    }

    static void Bai2_Chuong7()
    {
        Console.Write("Nhap so sinh vien n: ");
        int n = int.Parse(Console.ReadLine());
        SinhVien[] ds = new SinhVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Sinh vien thu " + (i + 1) + ":");
            ds[i] = NhapSinhVien3Mon();
        }
        InsertionSortTheoTen(ds);
        Console.WriteLine("Danh sach sap xep theo ho ten (A-Z):");
        for (int i = 0; i < n; i++)
        {
            InSV(ds[i]);
        }
    }
    static void BubbleSortInt(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int tg = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = tg;
                }
            }
        }
    }
    static void InsertionSortInt(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; i++)
        {
            int x = arr[i];
            int j = i - 1;
            while (j >= 0 && arr[j] > x)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = x;
        }
    }
    static void SelectionSortInt(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int viTriMin = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[viTriMin])
                {
                    viTriMin = j;
                }
            }
            if (viTriMin != i)
            {
                int tg = arr[i];
                arr[i] = arr[viTriMin];
                arr[viTriMin] = tg;
            }
        }
    }
    static void Bai3_Phan5()
    {
        Console.Write("Nhap so phan tu n: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write("arr[" + i + "] = ");
            arr[i] = int.Parse(Console.ReadLine());
        }
        Console.Write("Chon thuat toan (1. Bubble, 2. Insertion, 3. Selection): ");
        int chon = int.Parse(Console.ReadLine());
        if (chon == 1)
            BubbleSortInt(arr);
        else if (chon == 2)
            InsertionSortInt(arr);
        else
            SelectionSortInt(arr);
        Console.Write("Mang sau khi sap xep tang dan: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
    static SinhVien[] NhapDanhSachBai4()
    {
        Console.Write("Nhap so sinh vien n: ");
        int n = int.Parse(Console.ReadLine());
        SinhVien[] ds = new SinhVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Sinh vien thu " + (i + 1) + ":");
            SinhVien sv = new SinhVien();
            Console.Write("  Ma SV: ");
            sv.MaSV = Console.ReadLine().Trim();
            Console.Write("  Ten: ");
            sv.HoTen = Console.ReadLine().Trim();
            Console.Write("  Ngay sinh: ");
            sv.NgaySinh = Console.ReadLine().Trim();
            Console.Write("  Que quan: ");
            sv.QueQuan = Console.ReadLine().Trim();
            Console.Write("  Lop: ");
            sv.Lop = Console.ReadLine().Trim();
            Console.Write("  Diem TB: ");
            sv.DiemTB = double.Parse(Console.ReadLine());
            ds[i] = sv;
        }
        return ds;
    }
    static void HienThiDanhSachBai4(SinhVien[] ds)
    {
        if (ds == null)
        {
            Console.WriteLine("Chua co du lieu.");
            return;
        }
        Console.WriteLine("MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB");
        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine(ds[i].MaSV + " | " + ds[i].HoTen + " | " + ds[i].NgaySinh + " | " +
                ds[i].QueQuan + " | " + ds[i].Lop + " | " + Math.Round(ds[i].DiemTB, 2));
        }
    }
    static void SapXepSVTheoTen(SinhVien[] ds)
    {
        int n = ds.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int viTriMin = i;
            for (int j = i + 1; j < n; j++)
            {
                if (string.Compare(ds[j].HoTen, ds[viTriMin].HoTen, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    viTriMin = j;
                }
            }
            if (viTriMin != i)
            {
                HoanDoiSV(ds, i, viTriMin);
            }
        }
    }
    static void SapXepSVTheoMaSV(SinhVien[] ds)
    {
        int n = ds.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int viTriMin = i;
            for (int j = i + 1; j < n; j++)
            {
                if (string.Compare(ds[j].MaSV, ds[viTriMin].MaSV, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    viTriMin = j;
                }
            }
            if (viTriMin != i)
            {
                HoanDoiSV(ds, i, viTriMin);
            }
        }
    }
    static void SapXepSVTheoDiemGiamDan(SinhVien[] ds)
    {
        int n = ds.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int viTriMax = i;
            for (int j = i + 1; j < n; j++)
            {
                if (ds[j].DiemTB > ds[viTriMax].DiemTB)
                {
                    viTriMax = j;
                }
            }
            if (viTriMax != i)
            {
                HoanDoiSV(ds, i, viTriMax);
            }
        }
    }
    static void Bai4_Phan5()
    {
        SinhVien[] ds = null;
        int chon;
        do
        {
            Console.WriteLine("\n1. Nhap danh sach sinh vien");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Sap xep theo Ten (alphabet)");
            Console.WriteLine("4. Sap xep theo MaSV (tang dan)");
            Console.WriteLine("5. Sap xep theo DiemTB (giam dan)");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");
            if (!int.TryParse(Console.ReadLine(), out chon))
            {
                chon = -1;
            }

            if (chon == 1)
            {
                ds = NhapDanhSachBai4();
            }
            else if (chon == 2)
            {
                HienThiDanhSachBai4(ds);
            }
            else if (chon == 3 || chon == 4 || chon == 5)
            {
                if (ds == null)
                {
                    Console.WriteLine("Chua co du lieu.");
                }
                else
                {
                    if (chon == 3)
                        SapXepSVTheoTen(ds);
                    else if (chon == 4)
                        SapXepSVTheoMaSV(ds);
                    else
                        SapXepSVTheoDiemGiamDan(ds);

                    Console.WriteLine("Da sap xep xong:");
                    HienThiDanhSachBai4(ds);
                }
            }
        } while (chon != 0);
    }
}