using System;

class Journal
{
    public string Name { get; set; }
    public int Employees { get; set; }

    public Journal(string name, int employees)
    {
        Name = name;
        Employees = employees;
    }

    public static Journal operator +(Journal j, int value)
    {
        return new Journal(j.Name, j.Employees + value);
    }

    public static Journal operator -(Journal j, int value)
    {
        return new Journal(j.Name, j.Employees - value);
    }

    public static bool operator ==(Journal a, Journal b)
    {
        return a.Employees == b.Employees;
    }

    public static bool operator !=(Journal a, Journal b)
    {
        return !(a == b);
    }

    public static bool operator >(Journal a, Journal b)
    {
        return a.Employees > b.Employees;
    }

    public static bool operator <(Journal a, Journal b)
    {
        return a.Employees < b.Employees;
    }

    public override bool Equals(object obj)
    {
        return obj is Journal j && Employees == j.Employees;
    }

    public override int GetHashCode()
    {
        return Employees.GetHashCode();
    }
}

class Shop
{
    public string Name { get; set; }
    public double Area { get; set; }

    public Shop(string name, double area)
    {
        Name = name;
        Area = area;
    }

    public static Shop operator +(Shop s, double value)
    {
        return new Shop(s.Name, s.Area + value);
    }

    public static Shop operator -(Shop s, double value)
    {
        return new Shop(s.Name, s.Area - value);
    }

    public static bool operator ==(Shop a, Shop b)
    {
        return a.Area == b.Area;
    }

    public static bool operator !=(Shop a, Shop b)
    {
        return !(a == b);
    }

    public static bool operator >(Shop a, Shop b)
    {
        return a.Area > b.Area;
    }

    public static bool operator <(Shop a, Shop b)
    {
        return a.Area < b.Area;
    }

    public override bool Equals(object obj)
    {
        return obj is Shop s && Area == s.Area;
    }

    public override int GetHashCode()
    {
        return Area.GetHashCode();
    }
}

class Fraction
{
    private int numerator;
    private int denominator;

    public int Numerator
    {
        get { return numerator; }
        set { numerator = value; }
    }

    public int Denominator
    {
        get { return denominator; }
        set
        {
            if (value == 0)
                throw new ArgumentException("Denominator cannot be zero");

            denominator = value;
        }
    }

    public Fraction(int numerator, int denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
        Reduce();
    }

    public void Reduce()
    {
        int a = Math.Abs(Numerator);
        int b = Math.Abs(Denominator);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        if (a != 0)
        {
            Numerator /= a;
            Denominator /= a;
        }

        if (Denominator < 0)
        {
            Numerator = -Numerator;
            Denominator = -Denominator;
        }
    }

    public static Fraction operator +(Fraction a, Fraction b)
    {
        return new Fraction(
            a.Numerator * b.Denominator + b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);
    }

    public static Fraction operator -(Fraction a, Fraction b)
    {
        return new Fraction(
            a.Numerator * b.Denominator - b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);
    }

    public static Fraction operator *(Fraction a, Fraction b)
    {
        return new Fraction(
            a.Numerator * b.Numerator,
            a.Denominator * b.Denominator);
    }

    public static Fraction operator /(Fraction a, Fraction b)
    {
        if (b.Numerator == 0)
            throw new DivideByZeroException();

        return new Fraction(
            a.Numerator * b.Denominator,
            a.Denominator * b.Numerator);
    }

    public static bool operator ==(Fraction a, Fraction b)
    {
        return a.Numerator * b.Denominator == b.Numerator * a.Denominator;
    }

    public static bool operator !=(Fraction a, Fraction b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is Fraction f && this == f;
    }

    public override int GetHashCode()
    {
        return (Numerator, Denominator).GetHashCode();
    }

    public override string ToString()
    {
        return Numerator + "/" + Denominator;
    }
}

class Product
{
    public string Name { get; set; }

    private int quantity;
    private double price;

    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Quantity cannot be negative");

            quantity = value;
        }
    }

    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Price cannot be negative");

            price = value;
        }
    }

    public Product(string name, int quantity, double price)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
    }

    public static Product operator +(Product p, int value)
    {
        return new Product(p.Name, p.Quantity + value, p.Price);
    }

    public static Product operator -(Product p, int value)
    {
        return new Product(p.Name, p.Quantity - value, p.Price);
    }

    public static bool operator ==(Product a, Product b)
    {
        return a.Price == b.Price;
    }

    public static bool operator !=(Product a, Product b)
    {
        return !(a == b);
    }

    public static bool operator >(Product a, Product b)
    {
        return a.Quantity > b.Quantity;
    }

    public static bool operator <(Product a, Product b)
    {
        return a.Quantity < b.Quantity;
    }

    public override bool Equals(object obj)
    {
        return obj is Product p && Price == p.Price;
    }

    public override int GetHashCode()
    {
        return Price.GetHashCode();
    }
}

class Program
{
    static void Main()
    {
        Journal j1 = new Journal("News", 10);
        Journal j2 = new Journal("Magazine", 15);

        j1 = j1 + 5;
        j2 = j2 - 3;

        Console.WriteLine("Journal employees: " + j1.Employees);
        Console.WriteLine(j1 > j2);

        Shop s1 = new Shop("Shop 1", 100);
        Shop s2 = new Shop("Shop 2", 150);

        s1 = s1 + 20;
        s2 = s2 - 10;

        Console.WriteLine("\nShop area: " + s1.Area);
        Console.WriteLine(s1 < s2);

        Fraction f1 = new Fraction(1, 2);
        Fraction f2 = new Fraction(1, 3);

        Console.WriteLine("\nFraction addition: " + (f1 + f2));
        Console.WriteLine("Fraction subtraction: " + (f1 - f2));
        Console.WriteLine("Fraction multiplication: " + (f1 * f2));
        Console.WriteLine("Fraction division: " + (f1 / f2));
        Console.WriteLine("Fractions equal: " + (f1 == f2));

        Product p1 = new Product("Phone", 10, 5000);
        Product p2 = new Product("Laptop", 5, 20000);

        p1 = p1 + 5;
        p2 = p2 - 2;

        Console.WriteLine("\nProduct quantity: " + p1.Quantity);
        Console.WriteLine("Products have same price: " + (p1 == p2));
        Console.WriteLine("First product has more quantity: " + (p1 > p2));
    }
}