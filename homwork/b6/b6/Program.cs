using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

KhoSinhVien kho = new KhoSinhVien();
int dem = 0;

// Đăng ký bên nhận 1: ghi log
kho.DaThem += sv => Console.WriteLine($"[Log] Đã thêm {sv.Ma} - {sv.Ten}");

// Đăng ký bên nhận 2: đếm số lần
kho.DaThem += sv => dem++;

kho.Them(new SinhVien("SV01", "An", 8.0));
kho.Them(new SinhVien("SV02", "Bình", 8.5));

Console.WriteLine($"Số lần thêm: {dem}");

SinhVien? sv1 = kho.Tim("SV02");
if (sv1 != null)
    Console.WriteLine($"Tìm SV02: {sv1.Ten} ({sv1.Diem:F1})");
else
    Console.WriteLine("Không tìm thấy SV02");

SinhVien? sv2 = kho.Tim("SV09");
if (sv2 != null)
    Console.WriteLine($"Tìm SV09: {sv2.Ten} ({sv2.Diem:F1})");
else
    Console.WriteLine("Không tìm thấy SV09");

/// <summary>Bản ghi Sinh viên.</summary>
public record SinhVien(string Ma, string Ten, double Diem);

/// <summary>Giao diện Kho lưu trữ.</summary>
public interface IKho<T>
{
    void Them(T item);
    T? Tim(string ma);
    IEnumerable<T> TatCa();
}

/// <summary>Kho sinh viên dùng List và phát event khi thêm.</summary>
public class KhoSinhVien : IKho<SinhVien>
{
    private List<SinhVien> _ds = new List<SinhVien>();

    public event Action<SinhVien>? DaThem;

    public void Them(SinhVien sv)
    {
        _ds.Add(sv);
        if (DaThem != null)
        {
            DaThem(sv);
        }
    }

    public SinhVien? Tim(string ma)
    {
        foreach (SinhVien sv in _ds)
        {
            if (sv.Ma == ma) return sv;
        }
        return null;
    }

    public IEnumerable<SinhVien> TatCa()
    {
        return _ds;
    }
}