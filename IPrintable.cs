public interface IPrintable
{
    void PrintInfo();
}

public class Book : IPrintable
{
    public string? Name { get; set; }
    public string? Author { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Книга: {Name}, Автор: {Author}");
    }

}

public class Magazine : IPrintable
{
    public string? Name { get; set; }
    public int  Count { get; set; }
    public int Price { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, Кол-во: {Count}, Цена: {Price}");
    }
}
