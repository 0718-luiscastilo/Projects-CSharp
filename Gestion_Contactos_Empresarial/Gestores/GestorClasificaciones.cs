
using System;
using System.Collections.Generic;
using System.Linq;

public class GestorClasificaciones{
    private List<Contacto> clasificaciones;
    private GestorContactos gestorContactos;

    // Constructor
    public GestorClasificaciones(GestorContactos gestorContactos){
        if (gestorContactos == null){
            throw new ArgumentNullException(nameof(gestorContactos), "El gestor de contactos no puede ser nulo.");
        }
        clasificaciones = new List<Contacto>();
        this.gestorContactos = gestorContactos;
    }

    // Total de contactos clasificados
    public int TotalClasificaciones{
        get{
            return clasificaciones.Count;
        }
    }
    // Clasificar contacto
    public void ClasificarContacto(int idContacto, NivelPrioridad prioridad){
        // Validar prioridad
        ValidarPrioridad(prioridad);
        // Buscar contacto
        Contacto contacto = gestorContactos.BuscarPorId(idContacto);
        if (contacto == null){
            throw new InvalidOperationException("El contacto no existe.");
        }
        // Evitar clasificación duplicada
        if (clasificaciones.Any(c => c.Id == idContacto)){
            throw new InvalidOperationException("El contacto ya está clasificado.");
        }
        // Asignar prioridad
        contacto.Prioridad = prioridad;
        // Agregar contacto a clasificaciones
        clasificaciones.Add(contacto);
        Console.WriteLine("Contacto clasificado correctamente.");
    }
    // Obtener todos los contactos clasificados
    public void ObtenerContactosClasificados(){
        MostrarListaContactos(clasificaciones,"No hay contactos clasificados.");
    }
    // Buscar contacto clasificado por ID
    public void BuscarContactoClasificadoPorId(int id){
        Contacto contacto = clasificaciones.FirstOrDefault(c => c.Id == id);
        if (contacto == null){
            Console.WriteLine("No se encontró el contacto clasificado.");
            return;
        }
        MostrarContacto(contacto);
    }
    // Obtener contactos por prioridad
    public void ObtenerContactosPorPrioridad(NivelPrioridad prioridad){
        ValidarPrioridad(prioridad);
        var contactosPorPrioridad = clasificaciones.Where(c => c.Prioridad == prioridad).ToList();
        MostrarListaContactos(contactosPorPrioridad,$"No hay contactos con prioridad {prioridad}.");
    }
    // Obtener contactos de prioridad Alta
    public void ObtenerContactosPrioridadAlta(){
        ObtenerContactosPorPrioridad(NivelPrioridad.Alta);
    }
    // Obtener contactos de prioridad Media
    public void ObtenerContactosPrioridadMedia(){
        ObtenerContactosPorPrioridad(NivelPrioridad.Media);
    }
    // Obtener contactos de prioridad Baja
    public void ObtenerContactosPrioridadBaja(){
        ObtenerContactosPorPrioridad(NivelPrioridad.Baja);
    }
    // Obtener contactos sin clasificar
    public void ObtenerContactosSinClasificar(){
        var contactosSinClasificar = gestorContactos.ObtenerContactosIndividuales().Where(c => !clasificaciones.Any(
                clasificado => clasificado.Id == c.Id)).ToList();
        if (contactosSinClasificar.Count == 0){
            Console.WriteLine("No hay contactos sin clasificar.");
            return;
        }
        foreach (var contacto in contactosSinClasificar){
            Console.WriteLine($"ID: {contacto.Id}, Nombre: {contacto.Nombre}");
        }
    }
    // Actualizar clasificación
    public void ActualizarClasificacion(int idContacto,NivelPrioridad nuevaPrioridad){
        ValidarPrioridad(nuevaPrioridad);
        Contacto contacto = clasificaciones.FirstOrDefault(c => c.Id == idContacto);
        if (contacto == null){
            throw new InvalidOperationException("El contacto no está clasificado.");
        }
        if (contacto.Prioridad == nuevaPrioridad){
            Console.WriteLine("El contacto ya tiene esa prioridad.");
            return;
        }
        contacto.Prioridad = nuevaPrioridad;
        Console.WriteLine("La clasificación se actualizó correctamente.");
    }
    // Ordenar contactos por prioridad
    public void ObtenerContactosOrdenadosPorPrioridad(){
        var contactosOrdenados = clasificaciones.OrderBy(c => c.Prioridad).ToList();
        MostrarListaContactos(contactosOrdenados,"No hay contactos clasificados.");
    }
    // Contar contactos por prioridad
    public void ContarContactosPorPrioridad(NivelPrioridad prioridad){
        ValidarPrioridad(prioridad);
        int total = clasificaciones.Count(c => c.Prioridad == prioridad);
        Console.WriteLine($"Total de contactos con prioridad {prioridad}: {total}");
    }
    // Contar contactos de prioridad Alta
    public void ContarContactosPrioridadAlta(){
        ContarContactosPorPrioridad(NivelPrioridad.Alta);
    }
    // Contar contactos de prioridad Media
    public void ContarContactosPrioridadMedia(){
        ContarContactosPorPrioridad(NivelPrioridad.Media);
    }
    // Contar contactos de prioridad Baja
    public void ContarContactosPrioridadBaja(){
        ContarContactosPorPrioridad(NivelPrioridad.Baja);
    }
    // Obtener total de contactos clasificados
    public void ObtenerTotalClasificaciones(){
        Console.WriteLine(
            "Total de contactos clasificados: " + TotalClasificaciones);
    }
    // Obtener porcentaje por prioridad
    public void ObtenerPorcentajePorPrioridad(NivelPrioridad prioridad){
        ValidarPrioridad(prioridad);
        if (TotalClasificaciones == 0){
            Console.WriteLine("No hay contactos clasificados para calcular porcentajes.");
            return;
        }
        int totalPrioridad = clasificaciones.Count(c => c.Prioridad == prioridad);
        double porcentaje = (double)totalPrioridad / TotalClasificaciones * 100;
        Console.WriteLine($"Porcentaje de contactos con prioridad {prioridad}: " + $"{porcentaje:F2}%");
    }
    // Mostrar estadísticas completas
    public void MostrarEstadisticasClasificacion(){
        Console.WriteLine("===== ESTADÍSTICAS DE CLASIFICACIÓN =====");
        ObtenerTotalClasificaciones();
        ContarContactosPrioridadAlta();
        ContarContactosPrioridadMedia();
        ContarContactosPrioridadBaja();
        ObtenerPorcentajePorPrioridad(NivelPrioridad.Alta);
        ObtenerPorcentajePorPrioridad(NivelPrioridad.Media);
        ObtenerPorcentajePorPrioridad(NivelPrioridad.Baja);
    }

    // MÉTODOS PRIVADOS AUXILIARES

    // Validar prioridad
    private void ValidarPrioridad(NivelPrioridad prioridad){
        if (!Enum.IsDefined(typeof(NivelPrioridad), prioridad)){
            throw new ArgumentException("La prioridad no es válida.");
        }
        if (prioridad == NivelPrioridad.SinClasificar){
            throw new ArgumentException("No se puede clasificar un contacto como SinClasificar.");
        }
    }
    // Mostrar un contacto
    private void MostrarContacto(Contacto contacto){
        Console.WriteLine($"ID: {contacto.Id}, " + $"Nombre: {contacto.Nombre}, " + $"Prioridad: {contacto.Prioridad}");
    }
    // Mostrar una lista de contactos
    private void MostrarListaContactos(IEnumerable<Contacto> lista, string mensajeSinResultados){
        if (!lista.Any()){
            Console.WriteLine(mensajeSinResultados);
            return;
        }
        foreach (var contacto in lista){
            MostrarContacto(contacto);
        }
    }
}

