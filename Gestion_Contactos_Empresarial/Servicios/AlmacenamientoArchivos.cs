using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class AlmacenamientoArchivos<T> : IAlmacenamiento<T>{
    // Opciones de configuración para JSON.
    private JsonSerializerOptions opciones;
    // Constructor.
    public AlmacenamientoArchivos(){
        opciones = new JsonSerializerOptions{
            WriteIndented = true
        };
    }
    // Guardar elementos en un archivo.
    public void Guardar(List<T> elementos, string ruta){
        if (elementos == null){
            throw new ArgumentNullException("La lista de elementos no puede ser nula.");
        }
        if (string.IsNullOrWhiteSpace(ruta)){
            throw new ArgumentException("La ruta del archivo no puede estar vacía.");
        }
        // Obtener el directorio de la ruta.
        string directorio = Path.GetDirectoryName(ruta);
        // Crear el directorio si no existe.
        if (!string.IsNullOrEmpty(directorio)){
            Directory.CreateDirectory(directorio);
        }
        // Convertir la lista a JSON.
        string json = JsonSerializer.Serialize(elementos, opciones);
        // Escribir el contenido en el archivo.
        File.WriteAllText(ruta, json);
    }

    // Cargar elementos desde un archivo.
    public List<T> Cargar(string ruta){
        if (string.IsNullOrWhiteSpace(ruta)){
            throw new ArgumentException("La ruta del archivo no puede estar vacía.");
        }
        // Verificar si el archivo existe.
        if (!File.Exists(ruta)){
            return new List<T>();
        }
        // Leer el contenido del archivo.
        string json = File.ReadAllText(ruta);
        // Convertir JSON a una lista de objetos.
        List<T> elementos = JsonSerializer.Deserialize<List<T>>(json, opciones);

        // Evitar devolver una lista nula.
        if (elementos == null){
            return new List<T>();
        }
        return elementos;
    }
}
