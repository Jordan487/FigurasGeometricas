using System;

// Clase Cuadrado con encapsulamiento
public class Cuadrado
{
    // Atributo privado
    private double lado;

    // Propiedad para acceder y modificar el lado
    public double Lado
    {
        get { return lado; }
        set { lado = value; }
    }

    // Constructor
    public Cuadrado(double lado)
    {
        this.lado = lado;
    }

    // Método para calcular el área del cuadrado
    // Devuelve double y no recibe argumentos porque usa el atributo lado
    public double CalcularArea()
    {
        return lado * lado;
    }

    // Método para calcular el perímetro del cuadrado
    public double CalcularPerimetro()
    {
        return 4 * lado;
    }
}