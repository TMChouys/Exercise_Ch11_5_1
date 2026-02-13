using System;

abstract class Shape
{ // 抽象類別
    public abstract double Area();
}
// Circle類別
class Circle : Shape
{
    public int R = 10;
    public override double Area()
    {
        return (3.1415 * R * R);
    }
}
// Rectangle類別
class Rectangle : Shape
{
    public int Height = 15;
    public int Width = 30;
    public override double Area()
    {
        return (Height * Width);
    }
}

