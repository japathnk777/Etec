using System;
class program
{
    static void Main()
    {
        Console.WriteLine("Números pares de 11 a 250:");

        for (int i = 11; i <= 250; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}