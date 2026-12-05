using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var vn = new CultureInfo("vi-VN");

Console.WriteLine("Nhập số nguyên : ");
string? s = Console.ReadLine();

if (int.TryParse(s, out int n))
{
    Console.WriteLine($"Số nguyên vừa nhập là : {n}");
}
else
{
    Console.WriteLine("Bạn đã nhập sai định dạng số nguyên");
}

try
{
    int a = int.Parse("12x");
    Console.WriteLine(a);
}
catch (FormatException ex)
{
    Console.WriteLine($"Lỗi: {ex.GetType().Name}");

}

Console.WriteLine(Inv(double.Parse("3,5", vn)));