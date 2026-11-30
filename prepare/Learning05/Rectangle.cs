using System.Reflection.Metadata.Ecma335;

public class Rectangle : Shape
{

    private double _sidea;
    private double _sideb;


    
    public Rectangle(string color, double sidea, double sideb) : base(color)
    {
        _sidea = sidea;
        _sideb = sideb;   



    }

    public override double GetArea()
    {
        double y = _sidea * _sideb;
        return y;
    }


}