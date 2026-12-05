using System;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

IThongBao tb = new ConsoleThongBao();
decimal tien = 2000000;

HoaDonService hd1 = new HoaDonService(new KhongGiam(), tb);
hd1.ThanhToan(tien);

HoaDonService hd2 = new HoaDonService(new ThanThiet(), tb);
hd2.ThanhToan(tien);

HoaDonService hd3 = new HoaDonService(new Vip(), tb);
hd3.ThanhToan(tien);

HoaDonService hd4 = new HoaDonService(new GiamTheoMua(), tb);
hd4.ThanhToan(tien);

/// <summary>Nguyên lý ISP & DIP: Giao diện chung cho các cách tính giảm giá.</summary>
public interface IGiamGia
{
    string Ten { get; }
    decimal TinhTien(decimal tongTien);
}

/// <summary>Nguyên lý ISP & DIP: Giao diện chung cho việc gửi thông báo.</summary>
public interface IThongBao
{
    void Gui(string noiDung);
}

/// <summary>Nguyên lý SRP: Chỉ làm nhiệm vụ in thông báo ra màn hình.</summary>
public class ConsoleThongBao : IThongBao
{
    public void Gui(string noiDung)
    {
        Console.WriteLine(noiDung);
    }
}

/// <summary>Nguyên lý SRP & OCP: Chiến lược không giảm giá.</summary>
public class KhongGiam : IGiamGia
{
    public string Ten => "Khách thường";
    public decimal TinhTien(decimal tongTien) => tongTien;
}

/// <summary>Nguyên lý SRP & OCP: Chiến lược giảm 5%.</summary>
public class ThanThiet : IGiamGia
{
    public string Ten => "Khách thân thiết (5%)";
    public decimal TinhTien(decimal tongTien) => tongTien * 0.95m;
}

/// <summary>Nguyên lý SRP & OCP: Chiến lược giảm 10%.</summary>
public class Vip : IGiamGia
{
    public string Ten => "Khách VIP (10%)";
    public decimal TinhTien(decimal tongTien) => tongTien * 0.90m;
}

/// <summary>Nguyên lý OCP: Thêm giảm giá 15% theo mùa mà không sửa code HoaDonService.</summary>
public class GiamTheoMua : IGiamGia
{
    public string Ten => "Giảm theo mùa (15%)";
    public decimal TinhTien(decimal tongTien) => tongTien * 0.85m;
}

/// <summary>Nguyên lý SRP & DIP: Nhận phụ thuộc qua constructor, chỉ xử lý thanh toán.</summary>
public class HoaDonService(IGiamGia giamGia, IThongBao thongBao)
{
    public void ThanhToan(decimal tongTien)
    {
        if (tongTien < 0) tongTien = 0;
        decimal sauGiam = giamGia.TinhTien(tongTien);
        thongBao.Gui($"{giamGia.Ten}: {tongTien:N0} đ -> {sauGiam:N0} đ");
    }
}