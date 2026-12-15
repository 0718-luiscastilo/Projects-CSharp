using System;
using System.Net.Mail;
using System.Text.RegularExpressions;

public static class ValidadorDatos{
    // Validar nombre.
    public static bool EsNombreValido(string nombre){
        if (string.IsNullOrWhiteSpace(nombre)){
            return false;
        }
        nombre = nombre.Trim();
        // Permitir letras, espacios, puntos, guiones y apóstrofes.
        return Regex.IsMatch(nombre,@"^[\p{L}\s.'-]+$");
        }
    // Validar teléfono.
    public static bool EsTelefonoValido(string telefono){
        if (string.IsNullOrWhiteSpace(telefono)){
            return false;
        }
        // Eliminar espacios, guiones, paréntesis y símbolo +.
        string telefonoLimpio = Regex.Replace(telefono,@"[\s\-\(\)\+]","");
        // Validación básica para números telefónicos mexicanos de 10 dígitos.
        return Regex.IsMatch(telefonoLimpio,@"^\d{10}$");}

    // Validar correo electrónico.
    public static bool EsCorreoValido(string correo){
        if (string.IsNullOrWhiteSpace(correo)){
            return false;
        }
        try{
            MailAddress direccion = new MailAddress(correo);
            return direccion.Address == correo.Trim();
        }
        catch (FormatException){
            return false;
        }
    }
    // Validar ID.
    public static bool EsIdValido(int id){
        return id > 0;
    }
    // Validar texto.
    public static bool EsTextoValido(string texto){
        return !string.IsNullOrWhiteSpace(texto);
    }
    // Validar que una fecha no sea futura.
    public static bool EsFechaNoFutura(DateTime fecha){
        return fecha.Date <= DateTime.Today;
    }
    // Validar un valor numérico dentro de un rango.
    public static bool EsNumeroEnRango(int numero, int minimo,int maximo){
        if (minimo > maximo){
            throw new ArgumentException("El mínimo no puede ser mayor que el máximo.");
        }
        return numero >= minimo && numero <= maximo;
    }
}
