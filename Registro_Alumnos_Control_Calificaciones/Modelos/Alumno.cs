using System;
using System.Collections.Generic;
using System.Linq;
public class Alumno{
    private string nombreCompleto;
    private string matricula;
    private int edad;
    private int calificaciones;
    private double promedio;
    private EstatusAlumno estatus;

    public string NombreCompleto{
        get{
            return nombreCompleto;
        }
        set{    
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("El nombre completo no puede estar vacío.");
            }
            nombreCompleto = value;
        }
    }
    
    

    public Alumno(string nombreCompleto, string matricula, int edad, int calificaciones, double promedio, EstatusAlumno estatus){
        NombreCompleto = nombreCompleto;
        Matricula = matricula;
        Edad = edad;
        Calificaciones = calificaciones;
        Promedio = promedio;
        Estatus = estatus;
    }
    
}
