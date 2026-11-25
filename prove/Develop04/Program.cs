using System;
using System.ComponentModel.Design;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Base x = new Base();
        int _selection = x.menu();
        Breathing a = new Breathing();
        Reflection b = new Reflection();
        Listening c = new Listening();

        while(_selection != 4)
        {
            
            if(_selection == 1)
            {
                
                a.Run();
            }

            if(_selection == 2)
            {
                
                b.Run();
            }

            if(_selection == 3)
            {
                c.Run();
            }

            _selection = x.menu();

        }
    }
}