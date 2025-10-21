using System; 
using System.Collections;
using System.Runtime.InteropServices;

class Program
{
    static void Print(FileInfo fi)
    {
        Console.WriteLine("" + fi.CreationTime + '\t' + fi.Length + '\t' + fi.Name);
    }

    static void Print(DirectoryInfo d)
    {
        Console.WriteLine($"{d.CreationTime} \t <DIR> \t {d.Name}");
    }
    static void Main()
    {
        bool t = true; //Nho xoa 
        while (true)
        {
            Console.WriteLine("Nhap duong dan thu muc (dung dau /)");
            if (t) Console.WriteLine(); //Nho xoa 
            t = false; //Nho xoa 
            string folderpath = Console.ReadLine(); 
            DirectoryInfo di = new DirectoryInfo(folderpath);
            //"C:\Users\Admin\Downloads"
            if (di.Exists)
            {
                string[] allfiles = Directory.GetFileSystemEntries(folderpath, "*", SearchOption.TopDirectoryOnly);
                int f = 0, d = 0; 
                foreach (string path in allfiles)
                {
                    DirectoryInfo di2 = new DirectoryInfo(path);
                    if (di2.Exists)
                    {
                        Print(di2); 
                    }
                    else
                    {
                        FileInfo fi = new FileInfo(path);
                        Print(fi); 
                    }
                }
                break; 
            } 
            else Console.WriteLine("Duong dan khong ton tai hoac khong hop le. Vui long nhap lai");
            //Neu truyen duong dan file thi no cung hien khong hop le 
        }
    }
}