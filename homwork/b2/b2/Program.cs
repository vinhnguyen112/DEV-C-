using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

List<NhanVien> ds = new List<NhanVien>();
ds.Add(new NhanVienCoDinh("An", 12000000));
ds.Add(new NhanVienTheoGio("Bình", 160, 60000));
ds.Add(new QuanLy("Chi", 15000000));

decimal tongLuong = 0;
foreach (NhanVien nv in ds)
{
    tongLuong += nv.Luong();
    Console.WriteLine(nv.MoTa());
}

Console.WriteLine($"Tổng quỹ lương : {tongLuong:N0} đ");

/// <summary>Lớp trừu tượng Nhân viên.</summary>
public abstract class NhanVien
{
    public string Ten { get; set; }

    public virtual string Loai
    {
        get { return "Nhân viên"; }
    }

    public NhanVien(string ten)
    {
        Ten = ten;
    }

    public abstract decimal Luong();

    public virtual string MoTa()
    {
        return $"{Ten} ({Loai}) : {Luong():N0} đ";
    }
}

/// <summary>Nhân viên lương cố định.</summary>
public class NhanVienCoDinh : NhanVien
{
    protected decimal LuongThang;

    public override string Loai
    {
        get { return "Cố định"; }
    }

    public NhanVienCoDinh(string ten, decimal luongThang) : base(ten)
    {
        LuongThang = luongThang >= 0 ? luongThang : 0;
    }

    public override decimal Luong()
    {
        return LuongThang;
    }
}

/// <summary>Nhân viên lương theo giờ.</summary>
public class NhanVienTheoGio : NhanVien
{
    public double SoGio { get; set; }
    public decimal DonGia { get; set; }

    public override string Loai
    {
        get { return "Theo giờ"; }
    }

    public NhanVienTheoGio(string ten, double soGio, decimal donGia) : base(ten)
    {
        SoGio = soGio >= 0 ? soGio : 0;
        DonGia = donGia >= 0 ? donGia : 0;
    }

    public override decimal Luong()
    {
        return (decimal)SoGio * DonGia;
    }

    public override string MoTa()
    {
        return $"{Ten} ({Loai}) : {SoGio} giờ x {DonGia:N0} = {Luong():N0} đ";
    }
}

/// <summary>Quản lý (lương cố định + 20% thưởng).</summary>
public class QuanLy : NhanVienCoDinh
{
    public override string Loai
    {
        get { return "Quản lý"; }
    }

    public QuanLy(string ten, decimal luongThang) : base(ten, luongThang)
    {
    }

    public override decimal Luong()
    {
        return base.Luong() * 1.2m;
    }

    public override string MoTa()
    {
        decimal thuong = base.Luong() * 0.2m;
        return $"{Ten} ({Loai}) : {base.Luong():N0} + thưởng {thuong:N0} = {Luong():N0} đ";
    }
}