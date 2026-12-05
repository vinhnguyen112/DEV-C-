using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Vit vit = new Vit();
vit.Bay();

// Gọi Boi qua kiểu IBoi
((IBoi)vit).Boi();

// Gọi thuộc tính Loai mặc định qua kiểu IBay
IBay b = vit;
Console.WriteLine($"Loại (default method): {b.Loai}");

ChimCanhCut chim = new ChimCanhCut();
chim.Boi();

/// <summary>Giao diện biết bay.</summary>
public interface IBay
{
    void Bay();
    string Loai => "Biết bay";
}

/// <summary>Giao diện biết bơi.</summary>
public interface IBoi
{
    void Boi();
}

/// <summary>Lớp Vịt cài đặt cả IBay và IBoi.</summary>
public class Vit : IBay, IBoi
{
    public void Bay()
    {
        Console.WriteLine("Vịt bay");
    }

    void IBoi.Boi()
    {
        Console.WriteLine("Vịt bơi (gọi qua IBoi)");
    }
}

/// <summary>Lớp Chim cánh cụt chỉ biết bơi.</summary>
public class ChimCanhCut : IBoi
{
    public void Boi()
    {
        Console.WriteLine("Chim cánh cụt bơi");
    }
}