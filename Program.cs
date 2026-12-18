using System;
using System.Collections.Generic;
using System.Text;

namespace CreationalDesignPatterns;

// ================================================================
// ĐỀ TÀI OOP: CREATIONAL DESIGN PATTERNS
// Demo cửa hàng máy tính bằng C# Console
// Mỗi mẫu gồm: bài toán -> cách thông thường -> áp dụng mẫu -> kiểm tra.
// ================================================================

// ===== 1. SINGLETON: dùng chung một đối tượng cấu hình =====

// Cách thông thường: mỗi bộ phận tự tạo cấu hình riêng.
public class PrivateConfig
{
    public string StoreName { get; set; } = "PC Store";
}

// Áp dụng Singleton: chỉ có một thể hiện trong ứng dụng.
public sealed class StoreConfig
{
    private static readonly StoreConfig instance = new StoreConfig();

    private StoreConfig() { }

    public static StoreConfig Instance => instance;

    public string StoreName { get; set; } = "PC Store";
}

// ===== 2. FACTORY METHOD: lớp con quyết định sản phẩm tạo ra =====

// Product
public interface IComputer
{
    string Describe();
}

// Concrete Products
public class Laptop : IComputer
{
    public string Describe() => "Laptop - gọn nhẹ, dễ di chuyển";
}

public class Desktop : IComputer
{
    public string Describe() => "PC - dễ nâng cấp";
}

public class Workstation : IComputer
{
    public string Describe() => "Workstation - phục vụ công việc chuyên sâu";
}

// Creator: có quy trình chung sử dụng sản phẩm được tạo bởi Factory Method.
public abstract class ComputerFactory
{
    public abstract IComputer CreateComputer();

    public string PrepareForSale()
    {
        IComputer computer = CreateComputer();
        return "Đã chuẩn bị: " + computer.Describe();
    }
}

// Concrete Creators
public class LaptopFactory : ComputerFactory
{
    public override IComputer CreateComputer() => new Laptop();
}

public class DesktopFactory : ComputerFactory
{
    public override IComputer CreateComputer() => new Desktop();
}

// Bổ sung loại sản phẩm mới mà không sửa ComputerFactory.
public class WorkstationFactory : ComputerFactory
{
    public override IComputer CreateComputer() => new Workstation();
}

// ===== 3. ABSTRACT FACTORY: tạo cả họ sản phẩm liên quan =====

public interface IProcessor
{
    string Name { get; }
    string Platform { get; }
}

public interface IMainboard
{
    string Name { get; }
    string Platform { get; }
}

public class IntelProcessor : IProcessor
{
    public string Name => "CPU Intel (bộ mẫu)";
    public string Platform => "Intel";
}

public class IntelMainboard : IMainboard
{
    public string Name => "Mainboard Intel (bộ mẫu)";
    public string Platform => "Intel";
}

public class AmdProcessor : IProcessor
{
    public string Name => "CPU AMD (bộ mẫu)";
    public string Platform => "AMD";
}

public class AmdMainboard : IMainboard
{
    public string Name => "Mainboard AMD (bộ mẫu)";
    public string Platform => "AMD";
}

// Abstract Factory: giao diện tạo hai loại linh kiện.
public interface IComponentFactory
{
    IProcessor CreateProcessor();
    IMainboard CreateMainboard();
}

public class IntelComponentFactory : IComponentFactory
{
    public IProcessor CreateProcessor() => new IntelProcessor();
    public IMainboard CreateMainboard() => new IntelMainboard();
}

public class AmdComponentFactory : IComponentFactory
{
    public IProcessor CreateProcessor() => new AmdProcessor();
    public IMainboard CreateMainboard() => new AmdMainboard();
}

// ===== 4. BUILDER: tạo đối tượng phức tạp theo từng bước =====

// Product: cấu hình hoàn chỉnh, không thay đổi sau khi tạo.
public class ComputerConfiguration
{
    public string Cpu { get; }
    public int RamGb { get; }
    public string Storage { get; }
    public string Gpu { get; }

    public ComputerConfiguration(string cpu, int ramGb, string storage, string gpu)
    {
        if (ramGb <= 0) throw new ArgumentException("RAM phải lớn hơn 0.", nameof(ramGb));
        Cpu = cpu;
        RamGb = ramGb;
        Storage = storage;
        Gpu = gpu;
    }

    public string Describe()
        => $"CPU: {Cpu} | RAM: {RamGb} GB | SSD: {Storage} | GPU: {Gpu}";
}

// Fluent Builder: có giá trị mặc định; mỗi phương thức trả về chính Builder.
public class ComputerBuilder
{
    private string cpu = "Core i3";
    private int ramGb = 8;
    private string storage = "256 GB";
    private string gpu = "Onboard";

    public ComputerBuilder SetCpu(string value)
    {
        cpu = value;
        return this;
    }

    public ComputerBuilder SetRam(int value)
    {
        ramGb = value;
        return this;
    }

    public ComputerBuilder SetStorage(string value)
    {
        storage = value;
        return this;
    }

    public ComputerBuilder SetGpu(string value)
    {
        gpu = value;
        return this;
    }

    public ComputerConfiguration Build()
        => new ComputerConfiguration(cpu, ramGb, storage, gpu);
}

// ===== 5. PROTOTYPE: sao chép một cấu hình mẫu có sẵn =====

public interface IPrototype<T>
{
    T Clone();
}

public class ComputerTemplate : IPrototype<ComputerTemplate>
{
    public string Name { get; set; }
    public int RamGb { get; set; }
    public List<string> Accessories { get; }

    public ComputerTemplate(string name, int ramGb, IEnumerable<string> accessories)
    {
        Name = name;
        RamGb = ramGb;
        Accessories = new List<string>(accessories);
    }

    // Deep copy đối với mô hình này: tạo mới cả đối tượng và danh sách.
    // Các phần tử string là bất biến, không cần sao chép từng string.
    public ComputerTemplate Clone()
        => new ComputerTemplate(Name, RamGb, Accessories);

    public string Describe()
        => $"{Name} | RAM: {RamGb} GB | Phụ kiện: {string.Join(", ", Accessories)}";
}

// ================================================================
// PROGRAM: demo theo thứ tự thuyết trình, giống dạng Console của nhóm tham khảo.
// ================================================================
public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("========== CREATIONAL DESIGN PATTERNS ==========");
        Console.WriteLine("OOP - Demo cửa hàng máy tính bằng C#");

        DemoSingleton();
        DemoFactoryMethod();
        DemoAbstractFactory();
        DemoBuilder();
        DemoPrototype();

        Console.WriteLine("\nHoàn tất 5 demo. Tất cả kiểm tra trên dữ liệu mẫu đều đạt.");
    }

    private static void Section(string title)
        => Console.WriteLine("\n========== " + title + " ==========");

    // Nếu một điều kiện không đúng, chương trình báo lỗi thay vì in kết quả đạt.
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException("Không đạt: " + description);
        Console.WriteLine("[PASS] " + description);
    }

    private static void DemoSingleton()
    {
        Section("1. SINGLETON");

        Console.WriteLine("-- Cách cũ: tạo hai cấu hình riêng --");
        var oldA = new PrivateConfig();
        var oldB = new PrivateConfig();
        oldA.StoreName = "PC Store - Chi nhánh 1";
        Console.WriteLine($"Bộ phận A: {oldA.StoreName}");
        Console.WriteLine($"Bộ phận B: {oldB.StoreName}");
        Check(!ReferenceEquals(oldA, oldB), "Hai đối tượng riêng biệt.");

        Console.WriteLine("-- Áp dụng Singleton --");
        StoreConfig configA = StoreConfig.Instance;
        StoreConfig configB = StoreConfig.Instance;
        configA.StoreName = "PC Store - Chi nhánh 1";
        Console.WriteLine($"Bộ phận A: {configA.StoreName}");
        Console.WriteLine($"Bộ phận B: {configB.StoreName}");
        Console.WriteLine("Cùng tham chiếu? " + ReferenceEquals(configA, configB));
        Check(ReferenceEquals(configA, configB) && configB.StoreName == configA.StoreName,
              "Hai bộ phận dùng chung một đối tượng và cùng thấy cấu hình mới.");
    }

    private static void DemoFactoryMethod()
    {
        Section("2. FACTORY METHOD");

        Console.WriteLine("-- Cách cũ: nơi sử dụng trực tiếp chọn lớp cụ thể --");
        string type = "Laptop";
        IComputer oldComputer;
        if (type == "Laptop") oldComputer = new Laptop();
        else if (type == "PC") oldComputer = new Desktop();
        else throw new ArgumentException("Loại máy không hợp lệ.");
        Console.WriteLine(oldComputer.Describe());

        Console.WriteLine("-- Áp dụng Factory Method --");
        ComputerFactory laptopFactory = new LaptopFactory();
        ComputerFactory pcFactory = new DesktopFactory();
        Console.WriteLine(laptopFactory.PrepareForSale());
        Console.WriteLine(pcFactory.PrepareForSale());

        Console.WriteLine("-- Mở rộng thêm Workstation --");
        ComputerFactory workstationFactory = new WorkstationFactory();
        Console.WriteLine(workstationFactory.PrepareForSale());
        Check(laptopFactory.CreateComputer() is Laptop
            && pcFactory.CreateComputer() is Desktop
            && workstationFactory.CreateComputer() is Workstation,
            "Mỗi lớp Factory tạo đúng sản phẩm.");
    }

    private static void DemoAbstractFactory()
    {
        Section("3. ABSTRACT FACTORY");

        Console.WriteLine("-- Cách cũ: chọn linh kiện riêng, có thể trộn nhầm họ --");
        IProcessor cpu = new IntelProcessor();
        IMainboard board = new AmdMainboard();
        Console.WriteLine($"{cpu.Name} + {board.Name}");
        Check(cpu.Platform != board.Platform, "Ví dụ trộn hai họ linh kiện khác nhau.");

        Console.WriteLine("-- Áp dụng Abstract Factory --");
        IComponentFactory[] factories =
        {
            new IntelComponentFactory(),
            new AmdComponentFactory()
        };

        foreach (IComponentFactory factory in factories)
        {
            IProcessor newCpu = factory.CreateProcessor();
            IMainboard newBoard = factory.CreateMainboard();
            Console.WriteLine($"{newCpu.Name} + {newBoard.Name}");
            Check(newCpu.Platform == newBoard.Platform,
                  "Hai linh kiện thuộc cùng họ " + newCpu.Platform + ".");
        }
    }

    private static void DemoBuilder()
    {
        Section("4. BUILDER");

        Console.WriteLine("-- Cách cũ: phải nhớ đầy đủ tham số của constructor --");
        var oldPc = new ComputerConfiguration("Core i5", 16, "512 GB", "Onboard");
        Console.WriteLine(oldPc.Describe());

        Console.WriteLine("-- Áp dụng Builder: chỉ thiết lập phần cần thay đổi --");
        var officePc = new ComputerBuilder()
            .SetCpu("Core i5")
            .SetRam(16)
            .Build();

        // Một cấu hình khác với nhiều linh kiện tùy chọn.
        var gamingPc = new ComputerBuilder()
            .SetCpu("Core i7")
            .SetRam(32)
            .SetStorage("1 TB")
            .SetGpu("RTX 4060")
            .Build();

        Console.WriteLine("Văn phòng: " + officePc.Describe());
        Console.WriteLine("Gaming: " + gamingPc.Describe());
        Check(officePc.RamGb == 16 && officePc.Storage == "256 GB" && officePc.Gpu == "Onboard",
              "Cấu hình văn phòng giữ các giá trị mặc định.");
        Check(gamingPc.RamGb == 32 && gamingPc.Storage == "1 TB" && gamingPc.Gpu == "RTX 4060",
              "Cấu hình gaming nhận đúng các tùy chọn.");
    }

    private static void DemoPrototype()
    {
        Section("5. PROTOTYPE");

        Console.WriteLine("-- Cách cũ: gán tham chiếu không tạo đối tượng mới --");
        var oldTemplate = new ComputerTemplate("Mẫu văn phòng", 8, new[] { "Chuột" });
        ComputerTemplate alias = oldTemplate;
        alias.RamGb = 16;
        Console.WriteLine("Gốc sau khi sửa qua biến alias: " + oldTemplate.Describe());
        Check(ReferenceEquals(oldTemplate, alias) && oldTemplate.RamGb == 16,
              "Gán tham chiếu khiến thay đổi ảnh hưởng đến bản gốc.");

        Console.WriteLine("-- Áp dụng Prototype: sao chép rồi tùy chỉnh --");
        var original = new ComputerTemplate("Mẫu gaming", 16, new[] { "Chuột", "Bàn phím" });
        ComputerTemplate copy = original.Clone();
        copy.Name = "Mẫu gaming nâng cấp";
        copy.RamGb = 32;
        copy.Accessories.Add("Tai nghe");

        Console.WriteLine("Bản gốc: " + original.Describe());
        Console.WriteLine("Bản sao: " + copy.Describe());
        Check(!ReferenceEquals(original, copy)
            && !ReferenceEquals(original.Accessories, copy.Accessories)
            && original.RamGb == 16 && copy.RamGb == 32
            && original.Accessories.Count == 2 && copy.Accessories.Count == 3,
            "Bản sao có dữ liệu độc lập, không làm thay đổi bản gốc.");
    }
}
