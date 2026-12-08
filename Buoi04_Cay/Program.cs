using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Node
{
    public int data;
    public Node left;
    public Node right;

    public Node(int data)
    {
        this.data = data;
        this.left = null;
        this.right = null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Node rootC6 = TaoCay("Nhap nut goc");
        Console.WriteLine("\n=== Bai 1 Chuong 6 ===");
        Bai1Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 2 Chuong 6 ===");
        Bai2Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 3 Chuong 6 ===");
        Bai3Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 4 Chuong 6 ===");
        Bai4Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 5 Chuong 6 ===");
        Bai5Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 6 Chuong 6 ===");
        Bai6Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 7 Chuong 6 ===");
        Bai7Chuong6(rootC6);
        Console.WriteLine("\n=== Bai 8 Chuong 6 ===");
        Bai8Chuong6(rootC6);
        Node T = TaoCayBST();
        Console.WriteLine("\n=== Bai 3 Phan 4 (Count) ===");
        Bai3_Phan4(T);
        Console.WriteLine("\n=== Bai 4 Phan 4 (NLR, LNR, LRN) ===");
        Bai4_Phan4(T);
        Console.WriteLine("\n=== Bai 5 Phan 4 (Sum) ===");
        Bai5_Phan4(T);
        Console.WriteLine("\n=== Bai 6 Phan 4 (PrintEven) ===");
        Bai6_Phan4(T);
        Console.WriteLine("\n=== Bai 7 Phan 4 (CountEven) ===");
        Bai7_Phan4(T);
        Console.WriteLine("\n=== Bai 8 Phan 4 (PrintLeftSubtree) ===");
        Bai8_Phan4(T);
    }

    static Node TaoCay(string loiNhac)
    {
        Console.Write(loiNhac + " (-1 la rong): ");
        int x = int.Parse(Console.ReadLine());
        if (x == -1)
        {
            return null;
        }
        Node p = new Node(x);
        p.left = TaoCay("  Nhap con trai cua " + x);
        p.right = TaoCay("  Nhap con phai cua " + x);
        return p;
    }
    static Node ChenBST(Node T, int x)
    {
        if (T == null)
        {
            return new Node(x);
        }
        if (x < T.data)
        {
            T.left = ChenBST(T.left, x);
        }
        else if (x > T.data)
        {
            T.right = ChenBST(T.right, x);
        }
        return T;
    }
    static Node TaoCayBST()
    {
        Node T = null;
        Console.Write("Nhap so luong nut n: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhap gia tri nut thu " + (i + 1) + ": ");
            int x = int.Parse(Console.ReadLine());
            T = ChenBST(T, x);
        }
        return T;
    }
    static int Count(Node T)
    {
        if (T == null)
        {
            return 0;
        }
        return 1 + Count(T.left) + Count(T.right);
    }
    static long Sum(Node T)
    {
        if (T == null)
        {
            return 0;
        }
        return T.data + Sum(T.left) + Sum(T.right);
    }
    static void Preorder(Node T)
    {
        if (T == null) return;
        Console.Write(T.data + " ");
        Preorder(T.left);
        Preorder(T.right);
    }
    static void Inorder(Node T)
    {
        if (T == null) return;
        Inorder(T.left);
        Console.Write(T.data + " ");
        Inorder(T.right);
    }
    static void Postorder(Node T)
    {
        if (T == null) return;
        Postorder(T.left);
        Postorder(T.right);
        Console.Write(T.data + " ");
    }
    static void PrintEven(Node T)
    {
        if (T == null) return;
        if (T.data % 2 == 0)
        {
            Console.Write(T.data + " ");
        }
        PrintEven(T.left);
        PrintEven(T.right);
    }
    static int CountEven(Node T)
    {
        if (T == null)
        {
            return 0;
        }
        if (T.data % 2 == 0)
        {
            return 1 + CountEven(T.left) + CountEven(T.right);
        }
        else
        {
            return CountEven(T.left) + CountEven(T.right);
        }
    }
    static Node TimNut(Node p, int x)
    {
        if (p == null) return null;
        if (p.data == x) return p;

        Node kq = TimNut(p.left, x);
        if (kq != null) return kq;

        return TimNut(p.right, x);
    }
    static void PrintLeftSubtree(Node T)
    {
        if (T == null || T.left == null)
        {
            Console.WriteLine("Cay rong hoac khong co cay con trai.");
            return;
        }
        Inorder(T.left);
        Console.WriteLine();
    }
    static void Bai1Chuong6(Node root)
    {
        Console.WriteLine("So nut tren cay: " + Count(root));
    }
    static void Bai2Chuong6(Node root)
    {
        Console.WriteLine("Tong gia tri cac nut: " + Sum(root));
    }
    static void Bai3Chuong6(Node root)
    {
        Console.Write("Cac nut tren cay (NLR): ");
        Preorder(root);
        Console.WriteLine();
    }
    static void Bai4Chuong6(Node root)
    {
        Console.Write("Cac nut co gia tri chan: ");
        PrintEven(root);
        Console.WriteLine();
    }
    static void Bai5Chuong6(Node root)
    {
        Console.WriteLine("So nut co gia tri chan: " + CountEven(root));
    }
    static void Bai6Chuong6(Node root)
    {
        Console.Write("Nhap gia tri nut can dem con: ");
        int x = int.Parse(Console.ReadLine());

        Node nut = TimNut(root, x);
        if (nut == null)
        {
            Console.WriteLine("Khong tim thay nut " + x);
            return;
        }

        int soCon = 0;
        if (nut.left != null) soCon++;
        if (nut.right != null) soCon++;
        Console.WriteLine("Nut " + x + " co " + soCon + " con");
    }
    static void Bai7Chuong6(Node root)
    {
            if (root == null || root.left == null)
        {
            Console.WriteLine("Cay con trai rong");
            return;
        }

        Console.Write("Cac nut tren cay con trai (NLR): ");
        Preorder(root.left);
        Console.WriteLine();
    }
    static void Bai8Chuong6(Node root)
    {
        Console.Write("NLR: ");
        Preorder(root);
        Console.WriteLine();

        Console.Write("LNR: ");
        Inorder(root);
        Console.WriteLine();

        Console.Write("LRN: ");
        Postorder(root);
        Console.WriteLine();
    }
    static void Bai3_Phan4(Node T)
    {
        Console.WriteLine("Tong so nut tren cay: " + Count(T));
    }
    static void Bai4_Phan4(Node T)
    {
        Console.Write("NLR (Pre-order): ");
        Preorder(T);
        Console.WriteLine();

        Console.Write("LNR (In-order): ");
        Inorder(T);
        Console.WriteLine();

        Console.Write("LRN (Post-order): ");
        Postorder(T);
        Console.WriteLine();
    }
    static void Bai5_Phan4(Node T)
    {
        Console.WriteLine("Tong gia tri cac nut: " + Sum(T));
    }
    static void Bai6_Phan4(Node T)
    {
        Console.Write("Cac gia tri chan (NLR): ");
        PrintEven(T);
        Console.WriteLine();
    }
    static void Bai7_Phan4(Node T)
    {
        Console.WriteLine("So nut co gia tri chan: " + CountEven(T));
    }
    static void Bai8_Phan4(Node T)
    {
        Console.Write("Cac gia tri thuoc cay con trai (LNR): ");
        PrintLeftSubtree(T);
    }
}