using System.Globalization;

//Console.InputEncoding = System.Text.Encoding.UTF8;
//Console.OutputEncoding = System.Text.Encoding.UTF8;


//double gia = 123456.789;
//DateTime now = DateTime.Now;

//Console.WriteLine($"Gia: {gia:N2}");
//Console.WriteLine($"{gia:C0}");
//Console.WriteLine($"{0.256:P1}");
//Console.WriteLine($"{now:dd/MM/yyyy HH:mm:ss}");
//Console.WriteLine($"[{"An",-8} | {42,6}]");

//string raw = """
//    Dong 1
//    Dong 2 co "dau nhay"
//    """;


//Console.WriteLine("==================================");

////Console.Write("Nhap ho va ten: ");
////string? hoTen = Console.ReadLine();

////Console.WriteLine("Nhan 1 phim de tiep tuc");
////ConsoleKeyInfo phim = Console.ReadKey(intercept: true);
////Console.WriteLine($"Ban vua nhan phim: {phim.KeyChar} (Ma phim: {(int)phim.Key})");

////int ch = Console.Read();

//Console.WriteLine("==================================");

//Console.Write("Nhập một số nguyên: ");
//string? s = Console.ReadLine();

//int a = int.Parse("123"); // lỗi nếu sai định dạng

//if (int.TryParse(s, out int n)) // an toàn, không ném lỗi
//    Console.WriteLine($"Bình phương: {n * n}");
//else
//    Console.WriteLine("Giá trị không hợp lệ");

//double d = double.Parse("3.5", CultureInfo.InvariantCulture);
//bool ok = double.TryParse("3,5", new CultureInfo("vi-VN"), out double x);


//using System.Globalization;

//var vn = new CultureInfo("vi-VN");
//Console.WriteLine(double.Parse("3,5", vn));
//Console.WriteLine(double.Parse("3.5", vn));
//Console.WriteLine(double.Parse("3.5", CultureInfo.InvariantCulture));

//Console.WriteLine(1234567.89.ToString("N2", vn));
//Console.WriteLine(15000000.ToString("C0", vn));


//int big = int.MaxValue;

//int x = unchecked(big + 1); // quay vòng: -2147483648

//try
//{
//    checked // cả khối được kiểm tra tràn số
//    {
//        int y = big + 1; // ném OverflowException
//    }
//}
//catch (OverflowException)
//{
//    Console.WriteLine("Tràn số!");
//}

//object o = 42;


//Console.WriteLine(Math.Sqrt(16)); // 4
//Console.WriteLine(Math.Pow(2, 10)); // 1024
//Console.WriteLine(Math.Round(2.5)); // 2 (về số chẵn)
//Console.WriteLine(Math.Round(2.5,
//    MidpointRounding.AwayFromZero)); // 3

//Console.WriteLine(Random.Shared.Next(1, 7)); // 1..6

//DateTime homNay = DateTime.Today;
//TimeSpan conLai = new DateTime(2027, 1, 1) - homNay;
//Console.WriteLine(homNay.ToString("dd/MM/yyyy"));
//Console.WriteLine(conLai.TotalDays);


//int a = 5, b = 3; string? user = "admin";

//bool active = true;

//if (user is not null)
//{
//    if (active)
//    {
//        // Xử lý khi người dùng tồn tại và hoạt động
//        Console.WriteLine($"Người dùng {user} đang hoạt động.");
//    }
//    else
//    {
//        // Xử lý khi người dùng tồn tại nhưng không hoạt động
//        Console.WriteLine($"Người dùng {user} không hoạt động.");
//    }
//}


//string kq = active ? "Hoat dong" : "Khong hoat dong";
//int max = a > b ? a : b;


//Console.Write("Nhập thứ (2-8): ");
//if (!int.TryParse(Console.ReadLine(), out int thu)) thu = 0;

//switch (thu)

//{
//    case 2:
//    case 3:
//    case 4:
//    case 5:
//    case 6:
//        Console.WriteLine("Ngày trong tuần");
//        break;
//    case 7:
//        Console.WriteLine("Ngày cuối tuần");
//        break;
//    default:
//        Console.WriteLine("Thứ không hợp lệ!");
//        break;
//}

//string XepLoai(double diem) => diem switch
//{
//    >= 8 => "Giỏi",
//    >= 6.5 => "Khá",
//    >= 5 => "Trung bình",
//    _ => "Yếu"
//};

//string PhanLoai(object o) => o switch
//{
//    null => "null",
//    int n when n < 0 => "số âm",
//    int => "số nguyên",
//    string { Length: 0 } => "chuỗi rỗng",
//    string s => $"chuỗi {s.Length} ký tự",
//    _ => "khác"
//};



