using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

List<SinhVien> ds = new List<SinhVien>();
ds.Add(new SinhVien("SV01", "An", 8.5));
ds.Add(new SinhVien("SV02", "Bình", 9.0));
ds.Add(new SinhVien("SV03", "Chi", 8.5));
ds.Add(new SinhVien("SV04", "Dũng", 7.0));
ds.Add(new SinhVien("SV05", "Anh", 8.5));

ds.Sort(new SoSanhSinhVien());

for (int i = 0; i < ds.Count; i++)
{
    Console.WriteLine($"{i + 1}. {ds[i].Ten} {ds[i].Diem:F1}");
}

public record SinhVien(string Ma, string Ten, double Diem);

/// <summary>So sánh điểm giảm dần, cùng điểm thì tên tăng dần theo tiếng Việt.</summary>
public class SoSanhSinhVien : IComparer<SinhVien>
{
    public int Compare(SinhVien? x, SinhVien? y)
    {
        if (x == null || y == null) return 0;

        // 1. So sánh điểm giảm dần
        int kqDiem = y.Diem.CompareTo(x.Diem);
        if (kqDiem != 0) return kqDiem;

        // 2. Cùng điểm thì so sánh tên tăng dần theo tiếng Việt
        return string.Compare(x.Ten, y.Ten, new CultureInfo("vi-VN"), CompareOptions.None);
    }
}