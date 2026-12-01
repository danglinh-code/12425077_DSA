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
        Console.WriteLine("===Bai1Chuong6===");
        Bai1Chuong6();
        Console.WriteLine("===Bai2Chuong6===");
        Bai2Chuong6();
        Console.WriteLine("===Bai3Chuong6===");
        Bai3Chuong6();
        Console.WriteLine("===Bai4Chuong6===");
        Bai4Chuong6();
        Console.WriteLine("===Bai5Chuong6===");
        Bai5Chuong6();
        Console.WriteLine("===Bai6Chuong6===");
        Bai6Chuong6();
        Console.WriteLine("===Bai7Chuong6===");
        Bai7Chuong6();
        Console.WriteLine("===Bai8Chuong6===");
        Bai8Chuong6();
    }

    static Node TaoCay()
    {
        Console.Write("Nhap gia tri nut (-1 la khong co nut): ");
        int x = int.Parse(Console.ReadLine());
        if (x == -1) return null;         

        Node p = new Node(x);
        p.left = TaoCay();                 
        p.right = TaoCay();          
        return p;
    }
    static void Bai1Chuong6()
    {
        int DemNut(Node p)
        {
            if (p == null) return 0;                        
            return 1 + DemNut(p.left) + DemNut(p.right);
        }

        Node root = TaoCay();
        Console.WriteLine("So nut tren cay: " + DemNut(root));
    }
    static void Bai2Chuong6()
    {
        long TongNut(Node p)
        {
            if (p == null) return 0;
            return p.data + TongNut(p.left) + TongNut(p.right); 
        }

        Node root = TaoCay();
        Console.WriteLine("Tong gia tri cac nut: " + TongNut(root));
    }

    static void Bai3Chuong6()
    {
        void HienThi(Node p)
        {
            if (p == null) return;
            Console.Write(p.data + " ");
            HienThi(p.left);
            HienThi(p.right);                
        }

        Node root = TaoCay();
        Console.Write("Cac nut tren cay: ");
        HienThi(root);
        Console.WriteLine();
    }
    static void Bai4Chuong6()
    {
        void HienThiChan(Node p)
        {
            if (p == null) return;
            if (p.data % 2 == 0)             
                Console.Write(p.data + " ");
            HienThiChan(p.left);
            HienThiChan(p.right);
        }

        Node root = TaoCay();
        Console.Write("Cac nut co gia tri chan: ");
        HienThiChan(root);
        Console.WriteLine();
    }
    static void Bai5Chuong6()
    {
        int DemChan(Node p)
        {
            if (p == null) return 0;
            int dem = 0;
            if (p.data % 2 == 0) dem = 1;   
            return dem + DemChan(p.left) + DemChan(p.right);
        }

        Node root = TaoCay();
        Console.WriteLine("So nut co gia tri chan: " + DemChan(root));
    }
    static void Bai6Chuong6()
    {
        Node TimNut(Node p, int x)
        {
            if (p == null) return null;
            if (p.data == x) return p;  
            Node kq = TimNut(p.left, x); 
            if (kq != null) return kq;
            return TimNut(p.right, x);  
        }

        Node root = TaoCay();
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
    static void Bai7Chuong6()
    {
        void HienThi(Node p)
        {
            if (p == null) return;
            Console.Write(p.data + " ");
            HienThi(p.left);
            HienThi(p.right);
        }

        Node root = TaoCay();
        if (root == null || root.left == null)
        {
            Console.WriteLine("Cay con trai rong");
            return;
        }

        Console.Write("Cac nut tren cay con trai: ");
        HienThi(root.left);                 
        Console.WriteLine();
    }

    static void Bai8Chuong6()
    {
        void NLR(Node p)
        {
            if (p == null) return;
            Console.Write(p.data + " ");         
            NLR(p.left);                         
            NLR(p.right);                         
        }

        void LNR(Node p)
        {
            if (p == null) return;
            LNR(p.left);                         
            Console.Write(p.data + " ");        
            LNR(p.right);                        
        }

        void LRN(Node p)
        {
            if (p == null) return;
            LRN(p.left);                         
            LRN(p.right);                       
            Console.Write(p.data + " ");          
        }

        Node root = TaoCay();

        Console.Write("NLR: ");
        NLR(root);
        Console.WriteLine();

        Console.Write("LNR: ");
        LNR(root);
        Console.WriteLine();

        Console.Write("LRN: ");
        LRN(root);
        Console.WriteLine();
    }
}