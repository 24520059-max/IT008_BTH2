using System; 
using System.Collections;
using System.ComponentModel;

class Rule
{
    public static double Input(double a)
    {
        while (true)
        {
            string s = Console.ReadLine();
            bool check = double.TryParse(s, out a);
            if (!check || a < 0)
            {
                Console.WriteLine("Thong tin nhap vao khong hop le. Vui long nhap lai");
                continue; 
            }
            else break; 
        }
        return a; 
    }
    public static int Input(int a)
    {
        while (true)
        {
            string s = Console.ReadLine();
            bool check = int.TryParse(s, out a);
            if (!check || a < 0)
            {
                Console.WriteLine("Thong tin nhap vao khong hop le. Vui long nhap lai");
            }
            else break; 
        }

        return a; 
    }
}
class KhuDat
{
    protected string place;
    protected double price;
    protected double area;
    public double GiaBan => price; //Truy xuat du lieu price 
    public double DienTich => area;
    public string DiaChi => place; 
    public virtual void Input()
    {
        Console.WriteLine("Nhap dia diem: ");
        place = Console.ReadLine();
        Console.WriteLine("Nhap gia ban: ");
        price = Rule.Input(price*1.0); 
        Console.WriteLine("Nhap dien tich: ");
        area = Rule.Input(1.0*area); 
    }

    public override string ToString()
    {
        return "" + place + "\t" + area + "\t" + price; 
    }
}

class NhaPho : KhuDat
{
    private int year;
    private int floors;
    public int NamXayDung => year; 
    public override void Input()
    {
        base.Input(); 
        Console.WriteLine("Nhap nam khoi tao xay dung: ");
        year = Rule.Input(year); 
        Console.WriteLine("Nhap so tang: "); 
        floors = Rule.Input(floors); 
    }
    public override string ToString()
    {
        return base.ToString() + "\t" + year + "\t" + "floors"; 
    }
}

class ChungCu : KhuDat
{
    private int floors; 
    public override void Input()
    {
        base.Input(); 
        Console.WriteLine("Nhap so tang: "); 
        floors = Rule.Input(floors); 
    }
    public override string ToString()
    {
        return base.ToString() + "\t" + "\t" + "floors"; 
    }
}

class Company
{
    private int SoLuong;
    private Dictionary<int, List<KhuDat>> dict = new Dictionary<int, List<KhuDat>>();
    private List<KhuDat> bds = new List<KhuDat>(); 
    
    public void InputInformation()
    {
        dict[1] = new List<KhuDat>();
        dict[2] = new List<KhuDat>();
        dict[3] = new List<KhuDat>(); 
        Console.WriteLine("Nhap so luong bat dong san can quan ly");
        Console.WriteLine(); 
        SoLuong = Rule.Input(SoLuong);
        for (int i = 0; i < SoLuong; ++i)
        {
            Console.WriteLine("Nhap loai thong tin can quan ly: (1. Khu Dat, 2. Nha Pho, 3. Chung Cu): ");
            int type = -1; 
            while (type != 1 && type != 2 && type != 3)
            {
                type = Rule.Input(type);
                if (type != 1 && type != 2 && type != 3)
                {
                    Console.WriteLine("Thong tin nhap vao khong hop le. Vui long nhap lai");
                    continue;
                }
                else break; 
            }

            KhuDat k = new KhuDat(); 
            switch (type)
            {
                case 1: k = new KhuDat(); k.Input();
                    dict[type].Add(k);
                    break; 
                case 2: k = new NhaPho();
                    k.Input();
                    dict[type].Add(k);
                    break; 
                case 3: k = new ChungCu();
                    k.Input();
                    dict[type].Add(k);
                    break; 
            }
            bds.Add(k); 
        }
    }

    public void OutputInformation()
    {
        Console.WriteLine("Danh sach khu dat: ");
        foreach (KhuDat k in dict[1])
        {
            Console.WriteLine(k.ToString());
        }
        Console.WriteLine("Danh sach nha pho: ");
        foreach (KhuDat k in dict[2])
        {
            Console.WriteLine(k.ToString());
        } 
        Console.WriteLine("Danh sach chung cu: ");
        foreach (KhuDat k in dict[3])
        {
            Console.WriteLine(k.ToString());
        }
    }

    public void XuatGiaBan()
    {
        double b1 = 0, b2 = 0, b3 = 0; 
        foreach (KhuDat k in dict[1]) b1 += k.GiaBan; 
        foreach (KhuDat k in dict[2]) b2 += k.GiaBan; 
        foreach (KhuDat k in dict[3]) b3 += k.GiaBan; 
        Console.WriteLine($"Gia ban khu dat la: {b1}");
        Console.WriteLine($"Gia ban nha pho la: {b2}");
        Console.WriteLine($"Gia ban chung cu la: {b3}");
    }

    public void YeuCau()
    {
        Console.WriteLine("Thong tin khu dat co dien tich tren 100m2: ");
        foreach (KhuDat k in bds)
        {
            if (k.GetType() == typeof(KhuDat) && k.DienTich >= 100) Console.WriteLine(k.ToString());
        }
        Console.WriteLine("\nThong tin nha pho dien tich >60m2 va nam xay dung >= 2019");
        foreach (KhuDat k in bds)
        {
            if (k.GetType() == typeof(NhaPho))
            {
                if (k.DienTich >= 60 && (k as NhaPho)!.NamXayDung >= 2019) 
                    Console.WriteLine(k.ToString());
            }
        }
    }

    public void TimKiem(double gia, double dientich = 0, string address = "")
    {
        bool f = false; 
        foreach (KhuDat k in bds)
        {
            if (k is NhaPho || k is ChungCu)
            {
                if (k.DiaChi.ToLower().Contains(address.ToLower()) && k.DienTich >= dientich && k.GiaBan <= gia)
                {
                    f = true; 
                    if (k is NhaPho) Console.Write("Loai: \t Nha Pho\t");
                    else Console.Write("Loai: \t Chung Cu\t"); 
                    Console.WriteLine(k.ToString());
                }
            }
        }
        if (!f) Console.WriteLine("Khong co khu dat thoa man yeu cau tim kiem");
    }
}

class Program
{
    static void Main()
    {
        Company c = new Company(); 
        Console.WriteLine("Nhap thong tin cho cong ty: ");
        c.InputInformation(); 
        Console.WriteLine("Thong tin ban da nhap: ");
        c.OutputInformation(); 
        Console.WriteLine("Tong gia ban cua tung khu dat");
        c.XuatGiaBan();
        Console.WriteLine("Cac Khu dat thoa man yeu cau: ");
        c.YeuCau();
        Console.WriteLine("Nhap dia chi can tim kiem: ");
        string address = Console.ReadLine(); 
        Console.WriteLine("Nhap dien tich can tim kiem ");
        double DienTich = 1.0; 
        DienTich = Rule.Input(DienTich); 
        Console.WriteLine("Nhap gia ban: ");
        double GiaBan = 1.0;
        GiaBan = Rule.Input(GiaBan); 
        c.TimKiem(GiaBan, DienTich, address);
    }
}

