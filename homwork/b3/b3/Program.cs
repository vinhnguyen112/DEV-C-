using System;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

object?[] mang = new object?[] { 5, "xin chào", 3.5, new int[] { 1, 2, 3 }, null, new ChuNhat(2, 3), -7 };

for (int i = 0; i < mang.Length; i++)
{
    Console.WriteLine($"[{i}] {MoTa(mang[i])}");
}

/// <summary>Phân loại đối tượng bằng switch expression.</summary>
static string MoTa(object? o)
{
    return o switch
    {
        null => "không có giá trị",
        int n and > 0 => "số nguyên dương",
        int n and < 0 => "số nguyên âm",
        0 => "số nguyên không",
        string s => $"chuỗi dài {s.Length} ký tự",
        double => "số thực",
        int[] a => $"mảng {a.Length} phần tử",
        Hinh h => $"hình có diện tích {h.DienTich():F2}",
        _ => "kiểu khác"
    };
}

public abstract class Hinh
{
    public abstract double DienTich();
}

public class ChuNhat : Hinh
{
    public double Dai { get; set; }
    public double Rong { get; set; }

    public ChuNhat(double dai, double rong)
    {
        Dai = dai;
        Rong = rong;
    }

    public override double DienTich()
    {
        return Dai * Rong;
    }
}