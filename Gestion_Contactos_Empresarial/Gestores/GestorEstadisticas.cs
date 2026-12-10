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
    public GestorEstadisticas(GestorContactos gestorContactos)
    {
        this.gestorContactos = gestorContactos;
        this.gestorInteracciones = new GestorInteracciones(gestorContactos);
        this.gestorTareas = new GestorTareas(gestorContactos);
        this.gestorSeguimiento = new GestorSeguimientos(gestorContactos);
        this.gestorClasificaciones = new GestorClasificaciones(gestorContactos);
    }
    
    }
