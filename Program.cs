class Rectangle
{
    public double a;
    public double b;
    static string none;

    public Rectangle() // По умолчанию
    {
        a = 6;
        b = 8;
    }

    public Rectangle(double a, double b) // Параметризованный
    {
        this.a = a;
        this.b = b;
    }

    public Rectangle(Rectangle other) // Копирования
    {
        this.a = other.a;
    }

    private Rectangle(double a) // Закрытый
    {
        this.a = 0;
    }

    static Rectangle() // Статический
    {
        none = "none";
    }

    ~Rectangle() { }

    public double Area(double a, double b)
    {
        return a * b;
    }

    static void Main(string[] args)
    {
        Rectangle r = new Rectangle();

        Console.WriteLine("Укажите стороны прямоугольника:");
        int a = Convert.ToInt32(Console.ReadLine());
        int b = Convert.ToInt32(Console.ReadLine());

        double area = r.Area(a, b);

        Console.WriteLine($"\nПлощаль прямоугольника: {area}");
    }
}