using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Console.WriteLine("new HocVien():");
var h1 = new HocVien();
Console.WriteLine("new HocVien(\"HV01\", \"Nguyễn An\"):");
var h2 = new HocVien("HV01", "Nguyễn An");
var h3 = new HocVien("HV02", "Trần Bình", 8.5);
Console.WriteLine(h1);
Console.WriteLine(h2);
Console.WriteLine(h3);

var khoa = new Khoa("CNTT", "Công nghệ thông tin");
Console.WriteLine($"{khoa.Ma}: {khoa.Ten}");

var mon = new Mon { Ten = "Lập trình C#" };
Console.WriteLine(mon.Ten);

var (ten, tuoi) = ("An", 20);
Console.WriteLine($"{ten}, {tuoi} tuổi");
(int x, int y) = (1, 2);
(x, y) = (y, x);
Console.WriteLine($"x = {x}, y = {y}");

public class HocVien
{
    public string Ma { get; }
    public string HoTen { get; set; }
    public double Diem { get; set; }

    public HocVien() : this("HV00", "Chưa đặt tên")
    {
        Console.WriteLine("  [constructor mặc định]");
    }

    public HocVien(string ma, string hoTen) : this(ma, hoTen, 0)
    {
        Console.WriteLine("  [constructor 2 tham số]");
    }

    public HocVien(string ma, string hoTen, double diem)
    {
        this.Ma = ma;
        this.HoTen = hoTen;
        this.Diem = diem;
        Console.WriteLine("  [constructor 3 tham số]");
    }

    public override string ToString() => $"{Ma} - {HoTen} - {Diem:F1}";
}

public class Khoa(string ma, string ten)
{
    public string Ma { get; } = ma;
    public string Ten => ten;
}

public class Mon
{
    public required string Ten { get; init; }
}