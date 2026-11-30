using System;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        Square squareA = new Square("Blue", 5);
        Rectangle rectangleA = new Rectangle("Orange", 5, 7);
        Circle circleA = new Circle("Green", 10);

        Square squareB = new Square("Blue", 6);
        Rectangle rectangleB = new Rectangle("Orange", 6, 7);
        Circle circleB = new Circle("Green", 11);

        List<Shape> shapes = new List<Shape>();

        shapes.Add(squareB);
        shapes.Add(rectangleB);
        shapes.Add(circleB);



        Console.WriteLine(squareA.GetColor());
        Console.WriteLine(squareA.GetArea());

        Console.WriteLine(rectangleA.GetColor());
        Console.WriteLine(rectangleA.GetArea());

        Console.WriteLine(circleA.GetColor());
        Console.WriteLine(circleA.GetArea());


        //Step 7 part 3

        foreach(Shape x in shapes)
        {
            Console.WriteLine(x.GetColor());
            Console.WriteLine(x.GetArea());



        }





    }
}