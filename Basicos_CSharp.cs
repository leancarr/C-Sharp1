using System;

namespace EjerciciosCSharp.Basicos;

// ====================================================================
// EJERCICIO RESUELTO: Calculadora
// ====================================================================

public class Calculadora
{
    // Las propiedades (variables) de la clase suelen ir arriba
    public string Marca;

    // Un método (función)
    // "public" significa que puede ser usado desde afuera
    public void Sumar(int a, int b)
    {
        int resultado = a + b;
        
        // Console.WriteLine es el printf de C#
        // El símbolo $ antes de las comillas nos permite inyectar variables usando { }
        Console.WriteLine($"La calculadora {Marca} sumó {a} + {b} = {resultado}");
    }
}

// Así es como usaríamos la clase Calculadora en el bloque principal de nuestro programa:
public class ProgramaPrincipal
{
    public void Ejecutar()
    {
        // 1. Instanciamos (creamos) el objeto usando 'new'
        Calculadora miCalc = new Calculadora();

        // 2. Le asignamos valores a sus variables
        miCalc.Marca = "Casio";

        // 3. Llamamos a sus métodos
        miCalc.Sumar(10, 5);
    }
}
