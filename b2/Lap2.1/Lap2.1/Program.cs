using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var vn = new CultureInfo("vi-VN");
var us = new CultureInfo("en-US");

double gia = 1234567.89;
DateTime date = new DateTime(2024, 6, 15);

Console.WriteLine(string.Format(us, "N2 (en-US) : {0:N2}", gia));
Console.WriteLine(string.Format(vn, "N2 (vi-VN) : {0:N2}", gia));
Console.WriteLine(string.Format(vn, "C0 (vi-VN) : {0:C0}", gia));
Console.WriteLine(string.Format(vn, "P1 (vi-VN) : {0:P1}", 0.256));
Console.WriteLine(string.Format(us, "P1 (en-US) : {0:P1}", 0.256));

string ten = "An";
int tuoi = 42;
Console.WriteLine($"[{ten,-8}] | {tuoi,6}");

string raw = """
    dONG 1
    dONG 2 CO "DAU NHAY"
    """;
Console.WriteLine(raw);

Console.WriteLine("ket qua hop le (stdout)");
Console.Error.WriteLine("ket qua loi (stderr)");