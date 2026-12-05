using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;


var vn = new CultureInfo("vi-VN");

Console.WriteLine("Nhap ma so : ");
string? id = Console.ReadLine();

Console.WriteLine("Nhap ho va ten : ");
string? name = Console.ReadLine();

Console.WriteLine("Nhap ngay sinh (dd/MM/yyyy) : ");
DateTime birthday;
while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", vn,DateTimeStyles.None, out birthday))
{
    Console.WriteLine("Ngay sinh khong hop le. Vui long nhap lai (dd/MM/yyyy): ");
}


double mark1 = NhapDiem("Nhap diem mon 1: ");
double mark2 = NhapDiem("Nhap diem mon 2: ");
double mark3 = NhapDiem("Nhap diem mon 3: ");

double average = (mark1 + mark2 + mark3) / 3;

Console.WriteLine("Thong tin sinh vien:");
Console.WriteLine($"Ma so: {id}");
Console.WriteLine($"Ho va ten: {name}");
Console.WriteLine($"Ngay sinh: {birthday:dd/MM/yyyy}");
Console.WriteLine($"Diem mon 1: {Dp(mark1)}, Diem mon 2: {Dp(mark2)}, Diem mon 3: {Dp(mark3)}");
Console.WriteLine($"Diem trung binh: {Dp(average)}");

double NhapDiem(string loiNhac)
{

    Console.Write(loiNhac);
    double d;
    while (!double.TryParse(Console.ReadLine(), NumberStyles.Float, vn, out d) || d < 0 || d > 10)
    {
        Console.WriteLine("Diem khong hop le. Vui long nhap lai (0-10): ");
    }
    return d;
}

string Dp(double x) => x.ToString("F2", vn);