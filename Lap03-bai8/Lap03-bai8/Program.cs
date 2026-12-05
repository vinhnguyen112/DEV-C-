using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

var a = new HocVien("HV01", "An", 8.5);
var b = a with { Diem = 9.0 };

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine($"a == b ? {a == b}");
var banSao = new HocVien("HV01", "An", 8.5);
Console.WriteLine($"a == bản sao giống hệt ? {a == banSao}");

var (ma, ten, diem) = a;
Console.WriteLine($"{ma} | {ten} | {diem}");

var d1 = new Diem(1, 2);
d1.X = 5;
var d1Mau = new Diem(5, 2);
Console.WriteLine($"d1 == Diem(5, 2) ? {d1 == d1Mau}");

var d2 = new DiemBatBien(1, 2);
Console.WriteLine(d2);

var lop = new Lop("CNTT1", ["An"]);
lop.HocViens.Add("Bình");
Console.WriteLine($"Lớp {lop.Ten} có {lop.HocViens.Count} học viên");

public record HocVien(string Ma, string Ten, double Diem);
public record struct Diem(int X, int Y);
public readonly record struct DiemBatBien(int X, int Y);
public record Lop(string Ten, List<string> HocViens);
 