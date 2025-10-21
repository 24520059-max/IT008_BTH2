using System; 
using System.Collections;

class Math
{
    public static int Gcd(int a, int b)
    {
        if (b == 0) return a;
        return Gcd(b, a % b); 
    }
}
class PhanSo : IComparable
{
    private int tu, mau; 
    public int pt {get {return tu;} set { tu = value; } }
    public int pm {get {return mau;} set { mau = value; } } 
    public PhanSo(int a, int b)
    {
        this.tu = a;
        this.mau = b; 
    }

    public PhanSo()
    {
        
    }
    public void Input()
    {
        while (true)
        {
            string s = Console.ReadLine();
            if (s.Split().Length != 2)
            {
                Console.WriteLine("Du lieu nhap vao khong hop le. Vui long nhap lai");
                continue;
            }
            else if (!int.TryParse(s.Split(' ')[0], out tu) || !int.TryParse(s.Split(' ')[1], out mau))
            {
                Console.WriteLine("Du lieu nhap vao khong hop le. Vui long nhap lai");
                continue;
            }
            else if (int.TryParse(s.Split(' ')[1], out mau) && mau == 0)
            {
                Console.WriteLine("Du lieu nhap vao khong hop le. Vui long nhap lai");
                continue; 
            }
            else
            {
                int.TryParse(s.Split(' ')[0], out tu);
                int.TryParse(s.Split(' ')[1], out mau);
                break; 
            }            
        }
    }

    public string Output()
    {
        if (mau == 0) return ""; 
        this.Reduce(); ///Rut gon phan so 
        return this.ToString(); 
    }

    void Reduce()
    {
        if (mau == 0) return; 
        int gcd = Math.Gcd(tu, mau);
        tu /= gcd;
        mau /= gcd; 
    }


    public static PhanSo operator +(PhanSo a, PhanSo b)
    {
        PhanSo c = new PhanSo(); 
        c.pt = a.pt * b.pm + b.pt * a.pm;
        c.pm = a.pm * b.pm; 
        c.Reduce();
        return c; 
    }
    public static PhanSo operator -(PhanSo a, PhanSo b)
    {
        PhanSo c = new PhanSo(); 
        c.pt = a.pt * b.pm - b.pt * a.pm;
        c.pm = a.pm * b.pm; 
        c.Reduce();
        return c; 
    }
    public static PhanSo operator *(PhanSo a, PhanSo b)
    {
        PhanSo c = new PhanSo();
        c.pt = a.pt * b.pt; 
        c.pm = a.pm * b.pm; 
        c.Reduce();
        return c; 
    }
    public static PhanSo operator /(PhanSo a, PhanSo b)
    {
        PhanSo c = new PhanSo();
        c.pt = a.pt * b.pm; 
        c.pm = a.pm * b.pt; 
        c.Reduce();
        return c; 
    }

    public override string ToString()
    {
        if (tu * mau < 0)
        {
            this.tu = -int.Abs(tu); 
            this.mau = int.Abs(mau);
        }
        if (tu == 0) return "0";
        if (tu % mau == 0) return (this.tu / this.mau).ToString();
        if (tu < 0 && mau < 0)
        {
            tu = int.Abs(tu); 
            mau =  int.Abs(mau); 
        }
        return this.tu.ToString() + "/" + this.mau.ToString(); 
    }

    public double Change()
    {
        return this.tu * 1.0 / this.mau; 
    }
    public int CompareTo(object o)
    {
        PhanSo c = (PhanSo)o;
        return this.Change().CompareTo(c.Change()); 
    }
}

class Program
{
    static void ThucHienPhepTinh()
    {
        
        PhanSo a = new PhanSo();
        PhanSo b = new PhanSo();
        Console.WriteLine("Nhap tu mau cua Phan so thu 1 (cach nhau bang 1 khoang trang): ");
        Console.WriteLine(); //Nho xoa 
        a.Input();
        Console.WriteLine("Nhap tu mau cua Phan so thu 2 (cach nhau bang 1 khoang trang): ");
        b.Input(); 
        Console.WriteLine("Ket qua phep cong la: " + (a + b).Output());
        Console.WriteLine("Ket qua phep tru la: " + (a - b).Output()); 
        Console.WriteLine("Ket qua phep nhan la: "  + (a * b).Output());
        if (b.pt == 0) Console.WriteLine("Khong the thuc hien phep chia");
        else Console.WriteLine("Ket qua phep chia la: " + (a / b).Output());
    }

    static void ThucHienSapXep()
    {
        List<PhanSo> a = new List<PhanSo>();
        int n = -1;
        while (true)
        {
            Console.WriteLine("Nhap so luong phan so cua day: ");
            bool check = int.TryParse(Console.ReadLine(), out n);
            if (check == false || n < 0) Console.WriteLine("Du lieu khong hop le. Vui long nhap lai");
            else break; 
        }

        for (int i = 0; i < n; ++i)
        {
            PhanSo c = new PhanSo();
            Console.WriteLine($"Nhap tu va mau cua phan so thu {i + 1}, cach nhau bang 1 khoang trang");
            c.Input();
            a.Add(c); 
        }

        a.Sort(); 
        Console.WriteLine("Phan So Lon nhat la: " + a[a.Count - 1].Output());
        
        Console.WriteLine("Danh sach theo thu tu tang dan: ");
        for (int i = 0; i < a.Count; ++i) Console.WriteLine(a[i].Output());


    }
    static void Main()
    {
        ThucHienPhepTinh();
        ThucHienSapXep();
        
    }
}