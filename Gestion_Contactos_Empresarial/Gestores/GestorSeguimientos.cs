using System;
using System.Collections.Generic;
using System.Linq;
public class GestorSeguimientos{
    private List<Seguimiento> seguimientos;
    private GestorContactos gestorContactos;
    private IAlmacenamiento<Seguimiento> almacenamiento;
    
    public GestorSeguimientos(GestorContactos gestorContactos, IAlmacenamiento<Seguimiento> almacenamiento){
        if (gestorContactos == null){
            throw new ArgumentNullException(nameof(gestorContactos));
        }
        if (almacenamiento == null){
            throw new ArgumentNullException(nameof(almacenamiento));
        }
        seguimientos = new List<Seguimiento>();
        this.gestorContactos = gestorContactos;
        this.almacenamiento = almacenamiento;
    }
    public int TotalSeguimientos{
        get {
            return seguimientos.Count;
        }
    }
    public void RegistrarSeguimiento(Seguimiento nuevoSeguimiento){
        if (nuevoSeguimiento == null){
            throw new ArgumentNullException(nameof(nuevoSeguimiento));
        }
        if(seguimientos.Any(s => s.IdSeguimiento == nuevoSeguimiento.IdSeguimiento)){
            throw new InvalidOperationException("El seguimiento ya existe.");
        }
        Contacto contacto = gestorContactos.BuscarPorId(nuevoSeguimiento.IdContacto);
        if (contacto == null){
            throw new ArgumentException("El contacto del seguimiento no existe en el gestor de contactos.");
        }
        seguimientos.Add(nuevoSeguimiento);
    }
    public void ObtenerTodosLosSeguimientos(){
        if (seguimientos.Count == 0){
            throw new InvalidOperationException("No hay seguimientos registrados.");
        }
        foreach (var seguimiento in seguimientos){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void BuscarSeguimientoPorId(int id){
        var seguimiento = seguimientos.FirstOrDefault(s => s.IdSeguimiento == id);
        if (seguimiento == null){
            throw new InvalidOperationException("No se encontró el seguimiento con el ID proporcionado.");
        }
        Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
    }
    public void ObtenerSeguimientosPorContacto(int idContacto){
        var seguimientosPorContacto = seguimientos.Where(s => s.IdContacto == idContacto).ToList();
        if (seguimientosPorContacto.Count == 0){
            throw new InvalidOperationException("No se encontraron seguimientos para el contacto proporcionado.");
        }
        foreach (var seguimiento in seguimientosPorContacto){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ObtenerSeguimientosPendientes(){
        var seguimientosPendientes = seguimientos.Where(s => !s.Realizado).ToList();
        if (seguimientosPendientes.Count == 0){
            throw new InvalidOperationException("No hay seguimientos pendientes.");
        }
        foreach (var seguimiento in seguimientosPendientes){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ObtenerSeguimientosRealizados(){
        var seguimientosRealizados = seguimientos.Where(s => s.Realizado).ToList();
        if (seguimientosRealizados.Count == 0){
            throw new InvalidOperationException("No hay seguimientos realizados.");
        }
        foreach (var seguimiento in seguimientosRealizados){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ObtenerSeguimientosPorFecha(DateTime fecha){
        var seguimientosPorFecha = seguimientos.Where(s => s.FechaProgramada.Date == fecha.Date).ToList();
        if (seguimientosPorFecha.Count == 0){
            throw new InvalidOperationException("No se encontraron seguimientos para la fecha proporcionada.");
        }
        foreach (var seguimiento in seguimientosPorFecha){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ObtenerSeguimientosPorPeriodo(DateTime inicio, DateTime fin){
        if (inicio.Date > fin.Date){
            throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.");
        }
        var seguimientosPorPeriodo = seguimientos.Where(s => s.FechaProgramada.Date >= inicio.Date && s.FechaProgramada.Date <= fin.Date).ToList();
        if (seguimientosPorPeriodo.Count == 0){
            throw new InvalidOperationException("No se encontraron seguimientos para el periodo proporcionado.");
        }
        foreach (var seguimiento in seguimientosPorPeriodo){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ObtenerSeguimientosVencidos(){
        var seguimientosVencidos = seguimientos.Where(s => s.EstaVencido()).ToList();
        if (seguimientosVencidos.Count == 0){
            throw new InvalidOperationException("No hay seguimientos vencidos.");
        }
        foreach (var seguimiento in seguimientosVencidos){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ObtenerSeguimientosProximos(int dias){
        if (dias <= 0){
            throw new ArgumentException("El número de días debe ser mayor que cero.");
        }
        var hoy = DateTime.Today;
        var fechaLimite = DateTime.Today.AddDays(dias);
        var seguimientosProximos = seguimientos.Where(s => s.FechaProgramada.Date <= fechaLimite && !s.Realizado).ToList();
        if (seguimientosProximos.Count == 0){
            throw new InvalidOperationException("No hay seguimientos próximos en los próximos " + dias + " días.");
        }
        foreach (var seguimiento in seguimientosProximos){
            Console.WriteLine($"ID: {seguimiento.IdSeguimiento}, Contacto ID: {seguimiento.IdContacto}, Fecha: {seguimiento.FechaProgramada}, Motivo: {seguimiento.Motivo}, Prioridad: {seguimiento.Prioridad}, Realizado: {seguimiento.Realizado}, Observaciones: {seguimiento.Observaciones}");
        }
    }
    public void ActualizarDescripcion(int id, string nuevaDescripcion){
        var seguimiento = seguimientos.FirstOrDefault(s => s.IdSeguimiento == id);
        if (seguimiento == null){
            throw new InvalidOperationException("No se encontró el seguimiento con el ID proporcionado.");
        }
        seguimiento.Observaciones = nuevaDescripcion;
    }
    public void ActualizarFecha(int id, DateTime nuevaFecha){
        var seguimiento = seguimientos.FirstOrDefault(s => s.IdSeguimiento == id);
        if (seguimiento == null){
            throw new InvalidOperationException("No se encontró el seguimiento con el ID proporcionado.");
        }
        seguimiento.ActualizarFecha(nuevaFecha);
    }
    public void ActualizarEstado(int id, bool realizado){
        var seguimiento = seguimientos.FirstOrDefault(s => s.IdSeguimiento == id);
        if (seguimiento == null){
            throw new InvalidOperationException("No se encontró el seguimiento con el ID proporcionado.");
        }
        seguimiento.Realizado = realizado;
    }
    public void CompletarSeguimiento(int id){
        var seguimiento = seguimientos.FirstOrDefault(s => s.IdSeguimiento == id);
        if (seguimiento == null){
            throw new InvalidOperationException("No se encontró el seguimiento con el ID proporcionado.");
        }
        seguimiento.MarcarComoRealizado();
    }
    public void EliminarSeguimiento(int id){
        var seguimiento = seguimientos.FirstOrDefault(s => s.IdSeguimiento == id);
        if (seguimiento == null){
            throw new InvalidOperationException("No se encontró el seguimiento con el ID proporcionado.");
        }
        seguimientos.Remove(seguimiento);
    }
    public void ObtenerTotalSeguimientos(){
        Console.WriteLine("Total de seguimientos registrados: " + TotalSeguimientos);
    }
    public void ContarSeguimientosPorContacto(int idContacto){
        var total = seguimientos.Count(s => s.IdContacto == idContacto);
        Console.WriteLine("Total de seguimientos para el contacto con ID " + idContacto + ": " + total);    
    }
    public void ContarSeguimientosPendientes(){
        var total = seguimientos.Count(s => !s.Realizado);
        Console.WriteLine("Total de seguimientos pendientes: " + total);    
    }
    public void ContarSeguimientosRealizados(){
        var total = seguimientos.Count(s => s.Realizado);
        Console.WriteLine("Total de seguimientos realizados: " + total);    
    }
    public void ObtenerTotalSeguimientosVencidos(){
        var total = seguimientos.Count(s => s.EstaVencido());
        Console.WriteLine("Total de seguimientos vencidos: " + total);    
    }
    public void ContarSeguimientosPorFecha(DateTime fecha){
        var total = seguimientos.Count(s => s.FechaProgramada.Date == fecha.Date);
        Console.WriteLine("Total de seguimientos para la fecha " + fecha.ToShortDateString() + ": " + total);    
    }

}
