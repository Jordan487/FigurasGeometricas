using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Cálculo de Figuras Geométricas ===");
        Console.WriteLine("1. Cuadrado");
        Console.WriteLine("2. Círculo");
        Console.Write("Elige una opción: ");

        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Console.Write("Ingresa el lado del cuadrado: ");
                double lado = double.Parse(Console.ReadLine());

                Cuadrado c = new Cuadrado(lado);

                Console.WriteLine("Área del cuadrado: " + c.CalcularArea());
                Console.WriteLine("Perímetro del cuadrado: " + c.CalcularPerimetro());
                break;

            case 2:
                Console.Write("Ingresa el radio del círculo: ");
                double radio = double.Parse(Console.ReadLine());

                Circulo circulo = new Circulo(radio);

                Console.WriteLine("Área del círculo: " + circulo.CalcularArea());
                Console.WriteLine("Perímetro del círculo: " + circulo.CalcularPerimetro());
                break;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
}