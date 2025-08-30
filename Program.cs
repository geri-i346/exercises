using System;
public class AbsoluteValue
{
    public static void Main(string[] args)
    {

        int x = Convert.ToInt32(Console.ReadLine());


        int abs;
        if (x < 0)
        {
            abs = -x;
        }
        else
        {
            abs = x;
        }

        Console.WriteLine("Absolute value is {0}", abs);

    }

}