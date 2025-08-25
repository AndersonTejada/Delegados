using System;
using System.Collections.Generic;

class Restaurante
{
    static void Main()
    {
      
        List<string> pedidos = new List<string> { "Pizza", "Hamburguesa", "Ensalada" };

       
        Action<string> anunciarPedido = (plato) =>
            Console.WriteLine($" Pedido listo: {plato}");

        Action mostrarBienvenida = () =>
            Console.WriteLine(" Bienvenido al Restaurante AMT\n");

        mostrarBienvenida();

        foreach (var plato in pedidos)
            anunciarPedido(plato);

    
        Func<double, double, double> aplicarDescuento = (precio, descuento) =>
            precio - (precio * (descuento / 100));

        Func<List<double>, double> calcularTotal = (lista) =>
        {
            double total = 0;
            foreach (var p in lista)
                total += p;
            return total;
        };

       
        List<double> precios = new List<double> { 10.5, 8.75, 6.25 };

        Console.WriteLine("\n Precios originales:");
        foreach (var precio in precios)
            Console.WriteLine($"- ${precio:F2}");

       
        List<double> preciosConDescuento = new List<double>();
        foreach (var precio in precios)
            preciosConDescuento.Add(aplicarDescuento(precio, 10));

        Console.WriteLine("\n Precios con 10% de descuento:");
        foreach (var precio in preciosConDescuento)
            Console.WriteLine($"- ${precio:F2}");

      
        double totalFinal = calcularTotal(preciosConDescuento);
        Console.WriteLine($"\n Total a pagar: ${totalFinal:F2}");
    }
}
