using System; 
using System.Collections;
using System.Reflection.Metadata.Ecma335;

class Program
{
    static int m, n;
    
    static List<List<int>> a = new List<List<int>>(); 
    static void Input()
    {
        while (true)
        {
            string[] inp = Console.ReadLine().Split(' ');
            if (inp.Length != 2)
            {
                Console.WriteLine("Du lieu nhap vao khong hop le. Vui long nhap lai");
                continue; 
            }

            if (!int.TryParse(inp[0] , out m) || !int.TryParse(inp[1], out n) || (int.TryParse(inp[0] , out m) && m < 0) || (int.TryParse(inp[1] , out n) && n < 0))
            {
                Console.WriteLine("Du lieu nhap vao khong hop le. Vui long nhap lai");
            }
            else
            {
                int.TryParse(inp[0], out m); 
                int.TryParse(inp[1], out n);
                break; 
            }
        }

        List<String> temp; 
        while (true)
        {
            List<string> ss = new List<String>(); 
            for (int i = 0; i < m; ++i)
            {
                bool f = true; 
                string s = Console.ReadLine();
                if (s.Split(' ').Length != n) f = false;
                string[] k = s.Split(' ');
                for (int j = 0; j < k.Length; ++j)
                {
                    int x = -1;
                    if (int.TryParse(k[j], out x) == false)
                    {
                        f = false;
                        break; 
                    } 
                }
                if (f == true) ss.Add(s);
            }

            if (ss.Count == m)
            {
                temp = new List<string>(ss);
                break; 
            }
            else
            {
                Console.WriteLine("Du lieu khong hop le. Vui long nhap lai");
                continue;
            }
        }

        foreach (string s in temp)
        {
            string[] arr = s.Split(' ');
            List<int> tmp = new List<int>(); 
            foreach(string ar in arr) tmp.Add(Convert.ToInt32(ar));
            a.Add(tmp);
        }
    }

    static void Output()
    {
        Console.WriteLine($"{m} dong {n} cot");
        foreach (List<int> list in a)
        {
            foreach(int x in list) Console.Write(x + " ");
            Console.WriteLine(); 
        }
    }

    static void Search()
    {
        int x = - 1;
        while (true)
        {
            Console.WriteLine("Nhap phan tu can tim kiem: ");
            string s = Console.ReadLine();
            if (int.TryParse(s, out x) == false)
            {
                Console.WriteLine("Du lieu nhap vao khong hop le. Vui long nhap lai");
                continue;
            }
            else break;
        }

        List<Tuple<int, int>> ans = new List<Tuple<int, int>>();
        for (int i = 0; i < m; ++i)
        {
            for (int j = 0; j < n; ++j) if (a[i][j] == x) ans.Add(new Tuple<int, int>(i , j));
        }
        if (ans.Count == 0) Console.WriteLine("Khong tim thay phan tu");
        else
        {
            Console.WriteLine("Phan tu ton tai o cac vi tri: ");
            foreach (Tuple<int, int> t1 in ans) Console.Write($"({t1.Item1 + 1};{t1.Item2 + 1}) ");
            Console.WriteLine(); 
        }
    }

    static void PrimePrine(Func<int, bool> callback)
    {
        HashSet<int> h = new  HashSet<int>();
        foreach (List<int> list in a)
        {
            foreach(int x in list)
                if (callback(x))
                    h.Add(x); 
        }
        if (h.Count == 0) Console.WriteLine("Khong ton tai so ngyen to");
        else
        {
            foreach (int x in h) Console.Write(x + " ");
            Console.WriteLine();
        }
    }

    static void CountingPrime(Func<int, bool> callback)
    {
        int ma = 0; 
        Hashtable ht = new Hashtable();
        for (int i = 0; i < m; ++i)
        {
            int cnt = 0; 
            for (int j = 0; j < n; ++j)
                if (callback(a[i][j]))
                    ++cnt;
            if (ma < cnt) ma = cnt;
            ht[i] = cnt; 
        }
        Console.WriteLine("Cac dong chua nhieu so nguyen to nhat la: ");
        if (ma == 0) Console.WriteLine("Khong ton tai so nguyen to trong mang");
        else
        {
            foreach(DictionaryEntry d in ht)
            {
                if ((int)d.Value == ma) Console.Write(((int)d.Key + 1) + " ");
            }
            Console.WriteLine(); 
        }
    }
    static void Main()
    {
        Console.WriteLine("NHAP MA TRAN");
        Input(); 
        Console.WriteLine("XUAT MA TRAN");
        Output();
        Console.WriteLine("Tim kiem: ");
        Search();
        Console.WriteLine("Xuat Cac So Nguyen To Trong Mang: ");
        Func<int, bool> prime = (int n) =>
        {
            if (n < 2) return false; 
            for (int t = 2; t * t <= n; ++t)
                if (n % t == 0)
                    return false; 
            return true;
        }; 
        PrimePrine(prime);
        
        CountingPrime(prime);
    }
}