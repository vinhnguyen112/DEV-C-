using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

List<Hinh> danhSach = new List<Hinh>();
danhSach.Add(new ChuNhat(4, 5));
danhSach.Add(new TamGiac(6, 5));
danhSach.Add(new Tron(2));
danhSach.Add(new Vuong(3));

danhSach.Sort();

double tongDienTich = 0;
foreach (Hinh h in danhSach)
{
    double dt = h.DienTich();
    tongDienTich += dt;
    Console.WriteLine($"{h.Ten} | Diện tích: {dt:F2}");
}

Console.WriteLine($"Tổng diện tích: {tongDienTich:F2}");

/// <summary>Lớp trừu tượng cơ sở cho các hình.</summary>
public abstract class Hinh : IComparable<Hinh>
{
    public virtual string Ten
    {
        get { return "Hinh"; }
    }

    public abstract double DienTich();

    public int CompareTo(Hinh? other)
    {
        if (other == null) return -1;
        return other.DienTich().CompareTo(this.DienTich());
    }
}

/// <summary>Lớp Hình chữ nhật.</summary>
public class ChuNhat : Hinh
{
    public double Dai { get; set; }
    public double Rong { get; set; }

    public ChuNhat(double dai, double rong)
    {
        Dai = dai > 0 ? dai : 1;
        Rong = rong > 0 ? rong : 1;
    }

    public override string Ten
    {
        get { return $"ChuNhat {Dai}x{Rong}"; }
    }

    public override double DienTich()
    {
        return Dai * Rong;
    }
}

/// <summary>Lớp Hình tam giác.</summary>
public class TamGiac : Hinh
{
    public double Day { get; set; }
    public double Cao { get; set; }

    public TamGiac(double day, double cao)
    {
        Day = day > 0 ? day : 1;
        Cao = cao > 0 ? cao : 1;
    }

    public override string Ten
    {
        get { return $"TamGiac đáy {Day} cao {Cao}"; }
    }

    public override double DienTich()
    {
        return 0.5 * Day * Cao;
    }
}

/// <summary>Lớp Hình tròn.</summary>
public class Tron : Hinh
{
    public double BanKinh { get; set; }

    public Tron(double r)
    {
        BanKinh = r > 0 ? r : 1;
    }

    public override string Ten
    {
        get { return $"Tron r={BanKinh}"; }
    }

    public override double DienTich()
    {
        return Math.PI * BanKinh * BanKinh;
    }
}

/// <summary>Lớp Hình vuông kế thừa Hình chữ nhật.</summary>
public sealed class Vuong : ChuNhat
{
    public Vuong(double canh) : base(canh, canh)
    {
    }

    public override string Ten
    {
        get { return $"Vuong {Dai}"; }
    }
}