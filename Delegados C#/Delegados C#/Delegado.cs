using System;

class Program
{
    public delegate int Operacion(int a, int b);

    static void Main ()
    {
        Operacion suma = Sumar; 
        Operacion multiplicion = Multiplicar;

        Console.WriteLine("Operacion con delegados");
        Console.WriteLine("Suma: " + suma (10, 6));
        Console.WriteLine("Multiplicacion: " + multiplicion (6, 4));


    }

    static int Sumar(int x, int y) => x + y;
    static int Multiplicar(int x, int y) => x * y;
}