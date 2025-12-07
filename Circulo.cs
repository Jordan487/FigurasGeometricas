using System;

// Clase Circulo con encapsulamiento
public class Circulo
{
    // Atributo privado
    private double radio;

    // Propiedad para acceder al radio
    public double Radio
    {
        get { return radio; }
        set { radio = value; }
    }

    // Constructor
    public Circulo(double radio)
    {
        this.radio = radio;
    }

    // Método para calcular el área del círculo
    // Fórmula: PI * radio^2
    public double CalcularArea()
    {
        return Math.PI * radio * radio;
    }

    // Método para calcular el perímetro (circunferencia)
    public double CalcularPerimetro()
    {
        return 2 * Math.PI * radio;
    }
}