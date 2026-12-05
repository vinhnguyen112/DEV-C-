using Lap03_b0;
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

// 1. bốn cách tạo đối tượng
HocVien hv1 = new HocVien();                                    // kiểu rõ ràng
var hv2 = new HocVien();                                        // var
HocVien hv3 = new();                                            // target-typed new (C# 9)
var hv4 = new HocVien { Ma = "HV01", HoTen = "Nguyễn An", Diem = 8.5 }; // object initializer

hv1.Ma = "HV00";
hv1.HoTen = "Chưa đặt tên";
Console.WriteLine(hv1);
Console.WriteLine(hv4);
Console.WriteLine($"Xếp loại của {hv4.HoTen}: {hv4.XepLoai()}");

// 2. biến đối tượng giữ tham chiếu
var hv5 = hv4; // hv5 và hv4 cùng trỏ tới MỘT đối tượng
hv5.HoTen = "Trần Bình";
Console.WriteLine($"hv4.HoTen = {hv4.HoTen}");
Console.WriteLine($"hv2 == hv3 ? {hv2 == hv3}"); // so sánh tham chiếu

// 3. kiểm tra dữ liệu trong thuộc tính
try
{
    hv4.Diem = 11;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Lỗi: tham số {ex.ParamName} không hợp lệ");
}

// 4. truy xuất an toàn với ?.
HocVien? hvNull = null;
Console.WriteLine($"[{hvNull?.HoTen}]");