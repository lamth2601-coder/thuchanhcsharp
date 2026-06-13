﻿// using System;
// class toanTu
// {
//     static void Main(string[] args)
//     {
//         Console.Write("Nhập số giây: ");
//         int soGiay = Convert.ToInt32(Console.ReadLine());

//         int gio = soGiay / 3600;
//         int phut = (soGiay % 3600) / 60;
//         int giay = soGiay % 60;

//         Console.WriteLine(gio + "giờ" + phut + "phút" + giay + "giây");
//     }
// }

// using System;
// class toanTu
// {
//     static void Main(string[] args)
//     {
//         int a = 5;
//         int b = a++ + ++a;

//         Console.WriteLine("a = " + a);
//         Console.WriteLine("b = " + b);
//     }
// }


using System;
class toanTu
{
    static void Main(string[] args)
    {
        Console.Write("Nhập x: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("Nhập y: ");
        int y = Convert.ToInt32(Console.ReadLine());

        Console.Write("Nhập z: ");
        int z = Convert.ToInt32(Console.ReadLine());

        int max = (x > y) ? ((x > z) ? x : z)
                          : ((y > z) ? y : z);

        Console.WriteLine("Số lớn nhất là: " + max);
    }
}