using System;
using System.Collections.Generic;
using System.Linq;
public class GestorEstadisticas{
    private List<Contacto> estadisticas;
    private GestorContactos gestorContactos;
    private GestorInteracciones gestorInteracciones;
    private GestorTareas gestorTareas;
    private GestorSeguimientos gestorSeguimiento;
    private GestorClasificaciones gestorClasificaciones;
    public GestorEstadisticas(GestorContactos gestorContactos, GestorInteracciones gestorInteracciones, GestorTareas gestorTareas,
    GestorSeguimientos gestorSeguimientos, GestorClasificaciones gestorClasificaciones){
        if (gestorContactos == null)
            throw new ArgumentNullException(nameof(gestorContactos));
        if (gestorInteracciones == null)
            throw new ArgumentNullException(nameof(gestorInteracciones));
        if (gestorTareas == null)
            throw new ArgumentNullException(nameof(gestorTareas));
        if (gestorSeguimientos == null)
            throw new ArgumentNullException(nameof(gestorSeguimientos));

    if (gestorClasificaciones == null)
        throw new ArgumentNullException(nameof(gestorClasificaciones));
        this.gestorContactos = gestorContactos;
        this.gestorInteracciones = gestorInteracciones;
        this.gestorTareas = gestorTareas;
        this.gestorSeguimiento = gestorSeguimientos;
        this.gestorClasificaciones = gestorClasificaciones;
    }
    public int ObtenerTotalContactos(){
        return gestorContactos.TotalContactos;
    }
    public void  ContarContactosPorCategoria(CategoriaComercial categoria){
        gestorContactos.ContarContactosPorCategoria(categoria);
    }
    public void ContarContactosPorEstado(EstadoContacto estado){
        gestorContactos.ContarContactosPorEstado(estado);
    }
    public void ContarContactosPorPrioridad(NivelPrioridad prioridad){
        gestorContactos.ContarContactosPorPrioridad(prioridad);
    }
    public void ObtenerContactosActivos(EstadoContacto Activo){
        gestorContactos.ContarContactosPorEstado(Activo);
    }
    public void ObtenerContactosInactivos(EstadoContacto Inactivo){
        gestorContactos.ContarContactosPorEstado(Inactivo);
    }
    public int ObtenerTotalInteracciones(){
        return gestorInteracciones.TotalInteracciones;
    }
    public void ObtenerInteraccionesPorTipo(TipoInteraccion tipo){
        gestorInteracciones.ObtenerInteraccionesPorTipo(tipo);
    }
    public void ObtenerTotalTareas(){
        gestorTareas.ObtenerTotalTareas();
    }
    public void ContarTareasPendientes(){
        gestorTareas.ObtenerTareasPendientes();
    }
    public void ObtenerTareasCompletadas(){
        gestorTareas.ObtenerTareasCompletadas();
    }
    public void ObtenerTareasVencidas(){
        gestorTareas.ObtenerTareasVencidas();
    }
    public void ObtenerSeguimientosResgistrados(){
        gestorSeguimiento.ObtenerTotalSeguimientos();
    }
    public void ContarSeguimientosPendientes(){
        gestorSeguimiento.ObtenerSeguimientosPendientes();
    }
    public void ContarSeguimientosRealizados(){
        gestorSeguimiento.ObtenerSeguimientosRealizados();
    }
    public void ContarSeguimientosVencidos(){
        gestorSeguimiento.ObtenerSeguimientosVencidos();
    }
    public void ObtenerContactosClasificados(){
        gestorClasificaciones.ObtenerTotalClasificaciones();
    }
    public void ContarContactosAltaPrioridad(){
        gestorClasificaciones.ObtenerContactosPrioridadAlta();
    }
    public void ContarContavtosMediaPrioridad(){
        gestorClasificaciones.ContarContactosPrioridadMedia();
    }
    public void ContarContactosBajaPrioridad(){
        gestorClasificaciones.ContarContactosPrioridadBaja();
    }
    public void MostrarResumenGeneral(){
        Console.WriteLine("==================================");
        Console.WriteLine("    ESTADÍSTICAS GENERALES CRM");
        Console.WriteLine("==================================");

        Console.WriteLine($"Total de contactos: {gestorContactos.TotalContactos}");

        Console.WriteLine($"Total de interacciones: {gestorInteracciones.TotalInteracciones}");

        Console.WriteLine(
            $"Total de tareas: {gestorTareas.TotalTareas}");

        Console.WriteLine($"Total de seguimientos: {gestorSeguimiento.TotalSeguimientos}");

        Console.WriteLine(
            $"Total de clasificaciones: {gestorClasificaciones.TotalClasificaciones}");

        Console.WriteLine("==================================");
}
    
}
