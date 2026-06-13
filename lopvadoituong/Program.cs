using System;
//1. KHAI BÁO CLASS
class HocSinh
{
    //thuộc tính
    public string HoTen = string.Empty;
    public int Tuoi;

    //phương thức
    public void ChaoHoi()
    {
        Console.WriteLine("Xin chào. mình tên là " + HoTen);
    }
    public void KhaiBaoTuoi()
    {
        Console.WriteLine("Mình được " + Tuoi + " rồi !");
    }
}

// class Animal
// {
//     public string name = string.Empty;
//     // Contructor Không đổi số (gán giá trị mặc định)
//     public Animal()
//     {
//         name = "Unknown Animal ";
//     }
//     //Contructor có đổi số (Gán giá trị do người dùng truyền vào)
//     public Animal(string tenDongVat)
//     {
//         name = tenDongVat;
//     }
// }

class SinhVien
{
    //Biến private, bên ngoài class không thể truy cập trực tiếp
    private double diemToan;
    // PROERTY sử dụng get và set
    public double DiemToan
    {
        get
        {
            return diemToan; // Trả về giá trị
        }
        set
        {// Kiểm tra tính hợp lệ trước khi gán (value là từ khoá đại diện cho giá trị được truyền vào)
            if (value >= 0 && value <= 10)
            {
                diemToan = value;
            }
            else
            {
                Console.WriteLine("điểm không hợp lệ");
            }
        }
    }
}


    class Program
    {
        static void Main()
        {
            // Khi sử dụng
            HocSinh hs = new HocSinh();
            hs.HoTen = "Trương Hoàng Lâm";
            hs.Tuoi = 30;
            hs.ChaoHoi();
            hs.KhaiBaoTuoi();

        }
    }


