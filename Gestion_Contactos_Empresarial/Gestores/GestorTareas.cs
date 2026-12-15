using System;
using System.Collections.Generic;
using System.Linq;
public class GestorTareas{
    private List<TareaComercial> tareas;
    private IAlmacenamiento<TareaComercial> almacenamiento;
    private GestorContactos gestorContactos;
    public GestorTareas(GestorContactos gestorContactos, IAlmacenamiento<TareaComercial> almacenamiento){
        
        if (gestorContactos == null){
            throw new ArgumentNullException(nameof(gestorContactos));
        }
        if (almacenamiento == null){
            throw new ArgumentNullException(nameof(almacenamiento));
        }
        tareas = new List<TareaComercial>();
        this.gestorContactos = gestorContactos;
        this.almacenamiento = almacenamiento;
    }
    public int TotalTareas{
        get{
           return tareas.Count; 
        }
    }
    public void RegistrarTarea(TareaComercial nuevaTarea){
        if(nuevaTarea == null){
            throw new ArgumentNullException(nameof(nuevaTarea), "La tarea no puede ser nula.");
        }
        if(tareas.Any(t => t.IdTarea == nuevaTarea.IdTarea)){
            throw new InvalidOperationException("Ya existe una tarea con el mismo ID.");
        }
        Contacto contacto = gestorContactos.BuscarPorId(nuevaTarea.IdContacto);
        if (contacto == null){
            throw new InvalidOperationException("El contacto no existe.");
        }
        tareas.Add(nuevaTarea);
    }
    public void ObtenerTodasLasTareas(){
        foreach (var tarea in tareas){
            Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
        }
    }
    public void BuscarTareaPorId(int id){
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
        } else {
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void ObtenerTareasPorContacto(int idContacto){
        var tareasPorContacto = tareas.Where(t => t.IdContacto == idContacto).ToList();
        if (tareasPorContacto.Count > 0){
            foreach (var tarea in tareasPorContacto){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas para el contacto proporcionado.");
        }
    }
    public void ObtenerTareasPorEstado(EstadoTarea estado){
        var tareasPorEstado = tareas.Where(t => t.Estado == estado).ToList();
        if (tareasPorEstado.Count > 0){
            foreach (var tarea in tareasPorEstado){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas con el estado proporcionado.");
        }
    }
    public void ObtenerTareasPorPrioridad(NivelPrioridad prioridad){
        var tareasPorPrioridad = tareas.Where(t => t.Prioridad == prioridad).ToList();
        if (tareasPorPrioridad.Count > 0){
            foreach (var tarea in tareasPorPrioridad){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas con la prioridad proporcionada.");
        }
    }
    public void ObtenerTareasPendientes(){
        var tareasPendientes = tareas.Where(t => t.Estado == EstadoTarea.Pendiente).ToList();
        if (tareasPendientes.Count > 0){
            foreach (var tarea in tareasPendientes){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas pendientes.");
        }
    }
    public void ObtenerTareasCompletadas(){
        var tareasCompletadas = tareas.Where(t => t.Estado == EstadoTarea.Completada).ToList();
        if (tareasCompletadas.Count > 0){
            foreach (var tarea in tareasCompletadas){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas completadas.");
        }
    }
    public void ObtenerTareasVencidas(){
        var tareasVencidas = tareas.Where(t => t.EstaVencida()).ToList();
        if (tareasVencidas.Count > 0){
            foreach (var tarea in tareasVencidas){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas vencidas.");
        }
    }
    public void ObtenerTareasPorFechaLimite(DateTime fecha){
        var tareasPorFecha = tareas.Where(t => t.FechaLimite.Date == fecha.Date).ToList();
        if (tareasPorFecha.Count > 0){
            foreach (var tarea in tareasPorFecha){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas con la fecha límite proporcionada.");
        }
    }
    public void ObtenerTareasProximasAVencer(int dias){
        var fechaHoy = DateTime.Today;
        var fechaLimite = DateTime.Today.AddDays(dias);
        var tareasProximas = tareas.Where(t => t.FechaLimite.Date >= fechaHoy && t.FechaLimite.Date <= fechaLimite && t.Estado == EstadoTarea.Pendiente).ToList();
        if (tareasProximas.Count > 0){
            foreach (var tarea in tareasProximas){
                Console.WriteLine($"ID: {tarea.IdTarea}, Contacto ID: {tarea.IdContacto}, Descripción: {tarea.Descripcion}, Fecha Creación: {tarea.FechaCreacion}, Fecha Límite: {tarea.FechaLimite}, Prioridad: {tarea.Prioridad}, Estado: {tarea.Estado}");
            }
        } else {
            Console.WriteLine("No se encontraron tareas próximas a vencer en los días proporcionados.");
        }
    }
    public void ActualizarDescripcion(int id, string descripcion){
        if (string.IsNullOrWhiteSpace(descripcion)){
            throw new ArgumentException("La descripción no puede estar vacía.");
        }
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            tarea.Descripcion = descripcion;
        } else {
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void ActualizarFechaLimite(int id, DateTime nuevaFecha){
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            if (nuevaFecha.Date < tarea.FechaCreacion.Date){
                throw new ArgumentException("La fecha límite no puede ser anterior a la fecha de creación.");
            }

            tarea.FechaLimite = nuevaFecha;
        }
        else{
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void ActualizarPrioridad(int id, NivelPrioridad nuevaPrioridad){
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            tarea.Prioridad = nuevaPrioridad;
        } else {
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void ActualizarEstado(int id, EstadoTarea nuevoEstado){
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            tarea.Estado = nuevoEstado;
        } else {
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void CompletarTarea(int id){
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            tarea.CompletarTarea(EstadoTarea.Completada);
        } else {
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void EliminarTarea(int id){
        var tarea = tareas.FirstOrDefault(t => t.IdTarea == id);
        if (tarea != null){
            tareas.Remove(tarea);
        } else {
            Console.WriteLine("No se encontró la tarea con el ID proporcionado.");
        }
    }
    public void ObtenerTotalTareas(){
        Console.WriteLine("Total de tareas registradas: " + tareas.Count);
    }
    public void ContarTareasPorEstado(EstadoTarea estado){
        int cantidad = tareas.Count(t => t.Estado == estado);
        Console.WriteLine($"Total de tareas con estado {estado}: {cantidad}");
    }
    public void ContarTareasPorPrioridad(NivelPrioridad prioridad){
        int cantidad = tareas.Count(t => t.Prioridad == prioridad);
        Console.WriteLine($"Total de tareas con prioridad {prioridad}: {cantidad}");
    }
    public void ContarTareasPorContacto(int idContacto){
        int cantidad = tareas.Count(t => t.IdContacto == idContacto);
        Console.WriteLine($"Total de tareas para el contacto con ID {idContacto}: {cantidad}");
    }
    public void ObtenerTotalTareasPendientes(){
        int cantidad = tareas.Count(t => t.Estado == EstadoTarea.Pendiente);
        Console.WriteLine($"Total de tareas pendientes: {cantidad}");
    }
    public void ObtenerTotalTareasVencidas(){
        int cantidad = tareas.Count(t => t.EstaVencida());
        Console.WriteLine($"Total de tareas vencidas: {cantidad}");
    }
    public void ObtenerTotalTareasCompletadas(){
        int cantidad = tareas.Count(t => t.Estado == EstadoTarea.Completada);
        Console.WriteLine($"Total de tareas completadas: {cantidad}");
    }
}
