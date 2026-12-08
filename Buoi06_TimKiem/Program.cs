using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class NguoiDung
{
    public string Ten;
    public string SoDienThoai;
}

class SinhVien
{
    public string MaSV;
    public string HoTen;
    public string NgaySinh;
    public string QueQuan;
    public string Lop;
    public double DiemTB;
}

class NodeSV
{
    public SinhVien Data;
    public NodeSV Left;
    public NodeSV Right;

    public NodeSV(SinhVien sv)
    {
        Data = sv;
        Left = null;
        Right = null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Bai 1 - Chuong 8 (Quan ly danh ba) ===");
        Bai1_Chuong8();

        Console.WriteLine("\n=== Bai 2 - Chuong 8 (Quan ly sinh vien bang BST) ===");
        Bai2_Chuong8();

        Console.WriteLine("\n=== Bai 5 - Phan 5 (Tim kiem trong day so) ===");
        Bai5_Phan5();

        Console.WriteLine("\n=== Bai 6 - Phan 5 (Quan ly sinh vien + BST) ===");
        Bai6_Phan5();
    }

    static void HienThiDanhBa(NguoiDung[] ds, int n)
    {
        if (n == 0)
        {
            Console.WriteLine("Danh ba dang trong.");
            return;
        }
        Console.WriteLine("STT | Ten nguoi dung | So dien thoai");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine((i + 1) + " | " + ds[i].Ten + " | " + ds[i].SoDienThoai);
        }
    }

    static void TimKiemTuanTuDanhBa(NguoiDung[] ds, int n, string tuKhoa)
    {
        bool timThay = false;
        for (int i = 0; i < n; i++)
        {
            if (string.Equals(ds[i].Ten, tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(ds[i].SoDienThoai, tuKhoa, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Tim thay tai vi tri " + i + ": " + ds[i].Ten + " - " + ds[i].SoDienThoai);
                timThay = true;
            }
        }
        if (!timThay)
        {
            Console.WriteLine("Khong tim thay nguoi dung phu hop.");
        }
    }

    static void SapXepDanhBaTheoTen(NguoiDung[] ds, int n)
    {
        for (int i = 0; i < n - 1; i++)
        {
            int viTriMin = i;
            for (int j = i + 1; j < n; j++)
            {
                if (string.Compare(ds[j].Ten, ds[viTriMin].Ten, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    viTriMin = j;
                }
            }
            if (viTriMin != i)
            {
                NguoiDung tg = ds[i];
                ds[i] = ds[viTriMin];
                ds[viTriMin] = tg;
            }
        }
    }

    static int TimKiemNhiPhanDanhBa(NguoiDung[] ds, int n, string tenCanTim)
    {
        int trai = 0;
        int phai = n - 1;
        while (trai <= phai)
        {
            int giua = trai + (phai - trai) / 2;
            int kq = string.Compare(ds[giua].Ten, tenCanTim, StringComparison.OrdinalIgnoreCase);
            if (kq == 0)
            {
                return giua;
            }
            if (kq < 0)
            {
                trai = giua + 1;
            }
            else
            {
                phai = giua - 1;
            }
        }
        return -1;
    }

    static void Bai1_Chuong8()
    {
        NguoiDung[] ds = new NguoiDung[100];
        int n = 0;
        int chon;

        do
        {
            Console.WriteLine("\n1. Nhap danh sach nguoi dung");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Tim kiem tuan tu (theo ten hoac SDT)");
            Console.WriteLine("4. Sap xep danh ba theo ten");
            Console.WriteLine("5. Tim kiem nhi phan theo ten");
            Console.WriteLine("6. Them nguoi dung");
            Console.WriteLine("7. Xoa nguoi dung");
            Console.WriteLine("0. Thoat Bai 1");
            Console.Write("Chon: ");
            if (!int.TryParse(Console.ReadLine(), out chon))
            {
                chon = -1;
            }

            if (chon == 1)
            {
                Console.Write("Nhap so luong nguoi dung: ");
                int soLuong = int.Parse(Console.ReadLine());
                for (int i = 0; i < soLuong; i++)
                {
                    if (n >= ds.Length)
                    {
                        Console.WriteLine("Danh ba da day.");
                        break;
                    }
                    NguoiDung nd = new NguoiDung();
                    Console.WriteLine("Nguoi dung thu " + (n + 1) + ":");
                    Console.Write("  Ten: ");
                    nd.Ten = Console.ReadLine().Trim();
                    Console.Write("  So dien thoai: ");
                    nd.SoDienThoai = Console.ReadLine().Trim();
                    ds[n] = nd;
                    n++;
                }
            }
            else if (chon == 2)
            {
                HienThiDanhBa(ds, n);
            }
            else if (chon == 3)
            {
                Console.Write("Nhap ten hoac SDT can tim: ");
                string tuKhoa = Console.ReadLine().Trim();
                TimKiemTuanTuDanhBa(ds, n, tuKhoa);
            }
            else if (chon == 4)
            {
                SapXepDanhBaTheoTen(ds, n);
                Console.WriteLine("Da sap xep danh ba theo ten:");
                HienThiDanhBa(ds, n);
            }
            else if (chon == 5)
            {
                SapXepDanhBaTheoTen(ds, n);
                Console.Write("Nhap ten can tim (nhi phan): ");
                string tenTim = Console.ReadLine().Trim();
                int vt = TimKiemNhiPhanDanhBa(ds, n, tenTim);
                if (vt != -1)
                    Console.WriteLine("Tim thay tai vi tri " + vt + ": " + ds[vt].Ten + " - " + ds[vt].SoDienThoai);
                else
                    Console.WriteLine("Khong tim thay ten trong danh ba.");
            }
            else if (chon == 6)
            {
                if (n >= ds.Length)
                {
                    Console.WriteLine("Danh ba da day.");
                }
                else
                {
                    NguoiDung nd = new NguoiDung();
                    Console.Write("Nhap ten moi: ");
                    nd.Ten = Console.ReadLine().Trim();
                    Console.Write("Nhap so dien thoai: ");
                    nd.SoDienThoai = Console.ReadLine().Trim();
                    ds[n] = nd;
                    n++;
                    Console.WriteLine("Da them thanh cong.");
                }
            }
            else if (chon == 7)
            {
                Console.Write("Nhap ten hoac SDT can xoa: ");
                string tuKhoa = Console.ReadLine().Trim();
                int vt = -1;
                for (int i = 0; i < n; i++)
                {
                    if (string.Equals(ds[i].Ten, tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(ds[i].SoDienThoai, tuKhoa, StringComparison.OrdinalIgnoreCase))
                    {
                        vt = i;
                        break;
                    }
                }
                if (vt == -1)
                {
                    Console.WriteLine("Khong tim thay nguoi dung can xoa.");
                }
                else
                {
                    for (int i = vt; i < n - 1; i++)
                    {
                        ds[i] = ds[i + 1];
                    }
                    n--;
                    Console.WriteLine("Da xoa nguoi dung khoi danh ba.");
                }
            }
        } while (chon != 0);
    }

    static NodeSV ChenNode(NodeSV root, SinhVien sv)
    {
        if (root == null)
        {
            return new NodeSV(sv);
        }

        int kq = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
        if (kq < 0)
        {
            root.Left = ChenNode(root.Left, sv);
        }
        else if (kq > 0)
        {
            root.Right = ChenNode(root.Right, sv);
        }
        else
        {
            Console.WriteLine("Ma sinh vien " + sv.MaSV + " da ton tai.");
        }
        return root;
    }

    static NodeSV TimKiemBST(NodeSV root, string maSV)
    {
        NodeSV p = root;
        while (p != null)
        {
            int kq = string.Compare(maSV, p.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (kq == 0)
            {
                return p;
            }
            if (kq < 0)
            {
                p = p.Left;
            }
            else
            {
                p = p.Right;
            }
        }
        return null;
    }

    static NodeSV TimNodeNhoNhat(NodeSV root)
    {
        NodeSV p = root;
        while (p.Left != null)
        {
            p = p.Left;
        }
        return p;
    }

    static NodeSV XoaNode(NodeSV root, string maSV)
    {
        if (root == null)
        {
            return null;
        }

        int kq = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
        if (kq < 0)
        {
            root.Left = XoaNode(root.Left, maSV);
        }
        else if (kq > 0)
        {
            root.Right = XoaNode(root.Right, maSV);
        }
        else
        {
            if (root.Left == null)
            {
                return root.Right;
            }
            if (root.Right == null)
            {
                return root.Left;
            }

            NodeSV theMang = TimNodeNhoNhat(root.Right);
            root.Data = theMang.Data;
            root.Right = XoaNode(root.Right, theMang.Data.MaSV);
        }
        return root;
    }

    static void DuyetLNR_CoBan(NodeSV root)
    {
        if (root != null)
        {
            DuyetLNR_CoBan(root.Left);
            Console.WriteLine(root.Data.MaSV + " | " + root.Data.HoTen + " | " + Math.Round(root.Data.DiemTB, 2));
            DuyetLNR_CoBan(root.Right);
        }
    }

    static void Bai2_Chuong8()
    {
        NodeSV root = null;
        int chon;

        do
        {
            Console.WriteLine("\n1. Them sinh vien vao cay BST");
            Console.WriteLine("2. Tim kiem sinh vien theo MaSV");
            Console.WriteLine("3. Xoa sinh vien theo MaSV");
            Console.WriteLine("4. Hien thi danh sach tang dan theo MaSV (LNR)");
            Console.WriteLine("0. Thoat Bai 2");
            Console.Write("Chon: ");
            if (!int.TryParse(Console.ReadLine(), out chon))
            {
                chon = -1;
            }

            if (chon == 1)
            {
                SinhVien sv = new SinhVien();
                Console.Write("  Ma SV: ");
                sv.MaSV = Console.ReadLine().Trim();
                Console.Write("  Ten SV: ");
                sv.HoTen = Console.ReadLine().Trim();
                Console.Write("  Diem TB: ");
                sv.DiemTB = double.Parse(Console.ReadLine());
                root = ChenNode(root, sv);
            }
            else if (chon == 2)
            {
                Console.Write("Nhap MaSV can tim: ");
                string maTim = Console.ReadLine().Trim();
                NodeSV kq = TimKiemBST(root, maTim);
                if (kq != null)
                    Console.WriteLine("Tim thay: " + kq.Data.MaSV + " | " + kq.Data.HoTen + " | " + Math.Round(kq.Data.DiemTB, 2));
                else
                    Console.WriteLine("Khong tim thay sinh vien co ma " + maTim);
            }
            else if (chon == 3)
            {
                Console.Write("Nhap MaSV can xoa: ");
                string maXoa = Console.ReadLine().Trim();
                if (TimKiemBST(root, maXoa) == null)
                {
                    Console.WriteLine("Khong tim thay sinh vien co ma " + maXoa);
                }
                else
                {
                    root = XoaNode(root, maXoa);
                    Console.WriteLine("Da xoa sinh vien khoi cay.");
                }
            }
            else if (chon == 4)
            {
                if (root == null)
                {
                    Console.WriteLine("Cay dang trong.");
                }
                else
                {
                    Console.WriteLine("MaSV | Ten SV | DiemTB");
                    DuyetLNR_CoBan(root);
                }
            }
        } while (chon != 0);
    }

    static int LinearSearch(int[] arr, int x)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == x)
            {
                return i;
            }
        }
        return -1;
    }

    static bool KiemTraTangDan(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            if (arr[i] > arr[i + 1])
            {
                return false;
            }
        }
        return true;
    }

    static void SelectionSortInt(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            int viTriMin = i;
            for (int j = i + 1; j < arr.Length; j++)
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

    static int BinarySearch(int[] arr, int x)
    {
        int trai = 0;
        int phai = arr.Length - 1;
        while (trai <= phai)
        {
            int giua = trai + (phai - trai) / 2;
            if (arr[giua] == x)
            {
                return giua;
            }
            if (arr[giua] < x)
            {
                trai = giua + 1;
            }
            else
            {
                phai = giua - 1;
            }
        }
        return -1;
    }

    static void Bai5_Phan5()
    {
        Console.Write("Nhap so phan tu n: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write("arr[" + i + "] = ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Nhap gia tri X can tim: ");
        int x = int.Parse(Console.ReadLine());

        int vtTuyenTinh = LinearSearch(arr, x);
        if (vtTuyenTinh != -1)
            Console.WriteLine("Linear Search: Tim thay " + x + " tai vi tri " + vtTuyenTinh);
        else
            Console.WriteLine("Linear Search: Khong ton tai " + x);

        int[] arrSapXep = new int[n];
        for (int i = 0; i < n; i++)
        {
            arrSapXep[i] = arr[i];
        }

        if (!KiemTraTangDan(arrSapXep))
        {
            SelectionSortInt(arrSapXep);
            Console.Write("Mang sau khi sap xep tang dan de tim nhi phan: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(arrSapXep[i] + " ");
            }
            Console.WriteLine();
        }

        int vtNhiPhan = BinarySearch(arrSapXep, x);
        if (vtNhiPhan != -1)
            Console.WriteLine("Binary Search: Tim thay " + x + " tai vi tri " + vtNhiPhan + " (tren mang da sap xep)");
        else
            Console.WriteLine("Binary Search: Khong ton tai " + x);
    }

    static void InMotSVDayDu(SinhVien sv)
    {
        Console.WriteLine(sv.MaSV + " | " + sv.HoTen + " | " + sv.NgaySinh + " | " +
            sv.QueQuan + " | " + sv.Lop + " | " + Math.Round(sv.DiemTB, 2));
    }

    static void DuyetLNR_DayDu(NodeSV root)
    {
        if (root != null)
        {
            DuyetLNR_DayDu(root.Left);
            InMotSVDayDu(root.Data);
            DuyetLNR_DayDu(root.Right);
        }
    }

    static void Bai6_Phan5()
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

        Console.WriteLine("\nDanh sach sinh vien co DiemTB > 7:");
        Console.WriteLine("MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB");
        bool coSV = false;
        for (int i = 0; i < n; i++)
        {
            if (ds[i].DiemTB > 7)
            {
                InMotSVDayDu(ds[i]);
                coSV = true;
            }
        }
        if (!coSV)
        {
            Console.WriteLine("Khong co sinh vien nao co DiemTB > 7.");
        }

        NodeSV root = null;
        for (int i = 0; i < n; i++)
        {
            root = ChenNode(root, ds[i]);
        }

        Console.WriteLine("\nCay BST sinh vien (duyet LNR tang dan theo MaSV):");
        Console.WriteLine("MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB");
        DuyetLNR_DayDu(root);

        Console.Write("\nNhap MaSV can tim nhanh trong cay BST: ");
        string maTim = Console.ReadLine().Trim();
        NodeSV kq = TimKiemBST(root, maTim);
        if (kq != null)
        {
            Console.WriteLine("Tim thay sinh vien:");
            Console.WriteLine("MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB");
            InMotSVDayDu(kq.Data);
        }
        else
        {
            Console.WriteLine("Khong tim thay sinh vien co ma " + maTim);
        }
    }
}