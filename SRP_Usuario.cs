using System;

namespace EjerciciosCSharp.SOLID;

// ====================================================================
// ANTES (Violando la S de SOLID)
// ====================================================================
public class UsuarioORM_Malo
{
    public void CrearUsuario(string nombre, string email)
    {
        if (string.IsNullOrEmpty(nombre) || !email.Contains("@"))
        {
            Console.WriteLine("Error: Datos inválidos.");
            return;
        }
        Console.WriteLine($"Conectando a la DB... Insertando usuario {nombre} con email {email}");
        Console.WriteLine($"Enviando email de bienvenida a {email}...");
    }
}

// ====================================================================
// DESPUÉS (Aplicando Single Responsibility Principle)
// ====================================================================

// 1. CLASE PARA VALIDAR
public class ValidadorUsuario
{
    public bool Validar(string nombre, string email)
    {
        if (string.IsNullOrEmpty(nombre) || !email.Contains("@"))
        {
            Console.WriteLine("Error: Datos inválidos.");
            return false;
        }
        return true;
    }
}

// 2. CLASE PARA BASE DE DATOS (El verdadero ORM/Repositorio)
public class RepositorioUsuario
{
    public void GuardarEnBaseDeDatos(string nombre, string email)
    {
        // Aquí iría tu código SQL o Entity Framework (ORM)
        Console.WriteLine($"Conectando a la DB... Insertando usuario {nombre} con email {email}");
    }
}

// 3. CLASE PARA EMAILS (Servicio Externo)
public class ServicioNotificacion
{
    public void EnviarEmailBienvenida(string email)
    {
        // Aquí iría el código de SMTP o una API como SendGrid
        Console.WriteLine($"Enviando email de bienvenida a {email}...");
    }
}

// 4. EL ORQUESTADOR (El que une todo)
public class GestorDeUsuarios
{
    public void CrearUsuario(string nombre, string email)
    {
        // En C# usamos "new" para crear objetos en el Heap y usarlos
        ValidadorUsuario validador = new ValidadorUsuario();
        RepositorioUsuario db = new RepositorioUsuario();
        ServicioNotificacion emailer = new ServicioNotificacion();

        // 1. Delegamos la validación
        if (validador.Validar(nombre, email) == false)
        {
            return; // Cortamos la ejecución si falla
        }

        // 2. Delegamos el guardado
        db.GuardarEnBaseDeDatos(nombre, email);

        // 3. Delegamos el email
        emailer.EnviarEmailBienvenida(email);
    }
}
