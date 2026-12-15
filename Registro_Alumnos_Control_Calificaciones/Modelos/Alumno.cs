using System;
using System.Collections.Generic;
using System.Linq;
public class Alumno{
    private string nombreCompleto;
    private string matricula;
    private int edad;
    private int[] calificaciones;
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
    public string Matricula{
        get{
            return matricula;
        }
        set{    
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("El nombre completo no puede estar vacío.");
            }
            matricula = value;
        }
    }
    public int Edad{
        get{
           return edad; 
        }
        set{
           if(value < 0){
            throw new ArgumentException("La edad no puede ser nergativa");
            } 
            edad = value;
        }
    }
    public double Promedio{
        get{
            return promedio;
        }
        set{
            if(value < 0){
                throw new ArgumentException ("El Diametro no puede ser menor que cero.");
            }
            promedio = value;
        }
    }
    public int[] Calificaciones{
        get{
           return calificaciones; 
        }
        set{
            calificaciones = value;
        }
    }
    public EstatusAlumno Estatus{
            get { 
                return estatus; 
            }
            set {
                if (!Enum.IsDefined(typeof(EstatusAlumno), value)){
                    throw new ArgumentException("El estado no puede estar vacío.");
                }     
                estatus = value; 
            }
        }
    public Alumno(string nombreCompleto, string matricula, int edad, int[] calificaciones, double promedio, EstatusAlumno estatus){
        NombreCompleto = nombreCompleto;
        Matricula = matricula;
        Edad = edad;
        Calificaciones = calificaciones;
        Promedio = promedio;
        Estatus = estatus;
    }
    public double CalcularPromedio(){
        if (Calificaciones == null || Calificaciones.Length == 0){
            return 0;
        }
        double suma = 0;
        for (int i = 0; i < Calificaciones.Length; i++){
            suma += Calificaciones[i];
        }
        return suma / Calificaciones.Length;
    }
    public bool EstaAprobado(){
        return CalcularPromedio() >= 6.0;
    }
    public EstatusAlumno DeterminarEstatus(){
        if (EstaAprobado()){
            return EstatusAlumno.Aprobado;
        }else{
            return EstatusAlumno.Reprobado;
        }
    }
    public override string ToString(){
        return $"{Matricula} | {NombreCompleto} | {Edad} | " +
            $"{Calificaciones[0]:F1} | {Calificaciones[1]:F1} | {Calificaciones[2]:F1} | " +
            $"{Promedio:F1} | {Estatus}";
    }
    
}
