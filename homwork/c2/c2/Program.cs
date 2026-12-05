using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// 1. Chạy thử kế thừa sai (vi phạm Liskov)
HinhChuNhat cn = new HinhChuNhat();
KiemTra(cn, "ChuNhat");

Vuong v = new Vuong();
KiemTra(v, "Vuong (kế thừa)");

// 2. Thiết kế lại bằng interface bất biến
IHinh vMoi = new VuongChuan(4);
IHinh cnMoi = new ChuNhatChuan(5, 4);
Console.WriteLine($"Thiết kế lại: Vuong 4 -> {vMoi.DienTich()}; ChuNhat 5x4 -> {cnMoi.DienTich()} - đạt");

static void KiemTra(HinhChuNhat h, string ten)
{
    h.Rong = 5;
    h.Dai = 4;
    double dt = h.DienTich();
    string ketQua = (dt == 20) ? "đạt" : "vi phạm Liskov";
    Console.WriteLine($"{ten}: kỳ vọng 20, thực tế {dt} - {ketQua}");
}

/*
 * Chú thích nguyên lý Liskov:
 * Trong toán học, hình vuông là hình chữ nhật vì kích thước không đổi.
 * Trong lập trình, HinhChuNhat cho phép sửa Dai và Rong độc lập. Khi Vuong kế thừa HinhChuNhat
 * và ép hai cạnh bằng nhau, việc gán Dai làm đổi luôn Rong, gây sai kết quả khi dùng biến kiểu cha.
 */

/// <summary>Hình chữ nhật có thể thay đổi kích thước.</summary>
public class HinhChuNhat
{
    public virtual double Dai { get; set; }
    public virtual double Rong { get; set; }

    public double DienTich()
    {
        return Dai * Rong;
    }
}

/// <summary>Hình vuông kế thừa Hình chữ nhật gây vi phạm Liskov.</summary>
public class Vuong : HinhChuNhat
{
    public override double Dai
    {
        get { return base.Dai; }
        set { base.Dai = value; base.Rong = value; }
    }

    public override double Rong
    {
        get { return base.Rong; }
        set { base.Dai = value; base.Rong = value; }
    }
}

/// <summary>Giao diện chỉ đọc cho hình bất biến.</summary>
public interface IHinh
{
    double DienTich();
}

/// <summary>Hình chữ nhật bất biến.</summary>
public class ChuNhatChuan : IHinh
{
    public double Dai { get; }
    public double Rong { get; }

    public ChuNhatChuan(double dai, double rong)
    {
        Dai = dai;
        Rong = rong;
    }

    public double DienTich() => Dai * Rong;
}

/// <summary>Hình vuông bất biến.</summary>
public class VuongChuan : IHinh
{
    public double Canh { get; }

    public VuongChuan(double canh)
    {
        Canh = canh;
    }

    public double DienTich() => Canh * Canh;
}