Console.OutputEncoding = System.Text.Encoding.UTF8;

_ = new DemHocVien("An");
_ = new DemHocVien("Binh");
Console.WriteLine($"Số lượng học viên: {DemHocVien.SoLuongHocVien}");
DemHocVien.InSoLuong();

Console.WriteLine("Trước khi dùng CauHinh");
Console.WriteLine(CauHinh.TenApp);
Console.WriteLine(CauHinh.TenApp);
Console.WriteLine($"Da khoi dong: {CauHinh.DaKhoiDong <= DateTime.Now}");

public class DemHocVien
{
    public static int SoLuongHocVien { get; private set; } = 0;
    public string Ten { get; private set; }
    public DemHocVien(string ten)
    {
        Ten = ten;
        SoLuongHocVien++;
    }
    public static void InSoLuong()
    {
        Console.WriteLine($"Số lượng học viên hiện tại: {SoLuongHocVien}");
    }
}

public static class CauHinh
{
    public static string TenApp { get; private set; } = "Lap03-b5";
    public static DateTime DaKhoiDong { get; private set; } = DateTime.Now;

    static CauHinh()
    {
        Console.WriteLine("CauHinh static constructor is called.");
    }
}
