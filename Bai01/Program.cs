using System;
using System.Globalization;
using System.Collections; 
class Program
{
    static int GetDayWeek(int m, int y)
    {
        int d = 1; 
        int N = d + 2*m + (3*(m+1)/5) + y + (y/4) - (y/100) + (y/400) + 2;
        N %= 7;
        switch (N)
        {
            case 1: return 1; 
            case 2: return 2; 
            case 3: return 3; 
            case 4: return 4; 
            case 5: return 5; 
            case 6: return 6; 
            default: return 7; 
        }
    }
    static void Calendar(int m, int y)
    {
        int DayMax = 31;
        if (m == 2)
        {
            if ((y % 4 == 0 && y % 100 != 0) || (y % 400 == 0)) DayMax = 29;
            else DayMax = 28; 
        } 
        else if (m == 4 || m == 6 || m == 9 || m == 11) DayMax = 30;

        ArrayList week = new ArrayList() { "Sun" , "Mon" , "Tue" , "Wed" , "Thu" , "Fri" , "Sat" };
        for (int i = 0; i < week.Count; ++i) Console.Write($"{week[i]} \t ");
        Console.WriteLine();
        int pos = GetDayWeek(m, y);
        int cnt = 1;
        for (int i = 1; i < pos; ++i) Console.Write($"\t ");
        for (int i = pos; i <= 7; ++i) Console.Write($"{cnt++} \t ");
        Console.WriteLine(); 
        while (cnt <= DayMax)
        {
            for (int i = 0; i < 7; ++i) if (cnt <= DayMax) Console.Write($"{cnt++} \t "); 
            Console.WriteLine();
        }
    }
    static void Main()
    {
        int m, y;
        bool t = true;  //Nho xoa 
        while (true)
        {
            Console.WriteLine("Nhap thang: ");
            if (t) Console.WriteLine();  //Nho xoa 
            t = false; //Nho xoa 
            string s = Console.ReadLine();
            if (int.TryParse(s, out m) == true && m > 0 && m < 13) break; 
            else Console.WriteLine("Thang nhap vao khong hop le. Vui long nhap lai");
        }

        while (true)
        {
            Console.WriteLine("Nhap nam: ");
            string s = Console.ReadLine();
            if (int.TryParse(s, out y) == true && y > 0) break;
            else Console.WriteLine("Nam nhap vao khong hop le. Vui long nhap lai");
        }

        Calendar(m, y); 

    }
}