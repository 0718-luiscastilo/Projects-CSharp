using System;
using System.Collections.Generic;
public class Grupo{
    public string nombre = string.Empty;
    public List<Alumno> alumnos;
    public int capacidadMaxima;

    public string Nombre{
        get{
            return nombre;
        }
        set{    
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("El nombre completo no puede estar vacío.");
            }
            nombre = value;
        }
    }
    public List<Alumno> Alumnos{
        get{
        return alumnos;
        }
        set{
            if (value == null){
                throw new ArgumentNullException(nameof(value), "La lista de alumnos no puede ser nula.");
        }
        alumnos = value;
        }   
    }
    public int CapacidadMaxima{
        get{
           return capacidadMaxima; 
        }
        set{
           if(value < 0){
            throw new ArgumentException("La capacidad no puede ser nergativa");
            } 
            capacidadMaxima = value;
        }
    }

    public int TotalAlumnos{
        get{ 
            return Alumnos.Count; 
        }
    }
    public double PromedioGeneral{
        get { 
            return CalcularPromedioGeneral(); 
        }
    }
    public Grupo(string nombre, List<Alumno> alumnos, int capacidadMaxima){
        Nombre = nombre;
        Alumnos = alumnos;
        CapacidadMaxima = capacidadMaxima;
    }

    public bool AgregarAlumno(Alumno alumno){
        if (alumno == null){
            return false;
        }
        if (TotalAlumnos >= CapacidadMaxima){
            return false;
        }
        if (ExisteMatricula(alumno.Matricula)){
            return false;
        }
        Alumnos.Add(alumno);
        return true;
    }
    public bool ExisteMatricula(string matricula){
        for (int i = 0; i < Alumnos.Count; i++){
            if (Alumnos[i].Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase)){
                return true;
            }
        }
        return false;
    }
    public Alumno BuscarPorMatricula(string matricula){
        for (int i = 0; i < Alumnos.Count; i++){
            if (Alumnos[i].Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase)){
                return Alumnos[i];
            }
        }
        return null;
    }
    public double CalcularPromedioGeneral(){
        if (TotalAlumnos == 0){
            return 0;
        }
        double suma = 0;
        for (int i = 0; i < Alumnos.Count; i++){
            suma += Alumnos[i].Promedio;
        }
        return suma / TotalAlumnos;
    }
    public double ObtenerPromedioMasAlto(){
        if (TotalAlumnos == 0){
            return 0;
        }
        double masAlto = Alumnos[0].Promedio;
        for (int i = 1; i < Alumnos.Count; i++){
            if (Alumnos[i].Promedio > masAlto)
            {
                masAlto = Alumnos[i].Promedio;
            }
        }
        return masAlto;
    }
    public double ObtenerPromedioMasBajo(){
        if (TotalAlumnos == 0){
            return 0;
        }
        double masBajo = Alumnos[0].Promedio;
        for (int i = 1; i < Alumnos.Count; i++){
            if (Alumnos[i].Promedio < masBajo){
                masBajo = Alumnos[i].Promedio;
            }
        }
        return masBajo;
    }
    public int ContarAprobados(){
        int contador = 0;
        for (int i = 0; i < Alumnos.Count; i++){
            if (Alumnos[i].EstaAprobado()){
                contador++;
            }
        }
        return contador;
    }
    public int ContarReprobados(){
        return TotalAlumnos - ContarAprobados();
    }

    public double CalcularPorcentajeAprobados(){
        if (TotalAlumnos == 0){
            return 0;
        }
        return (double)ContarAprobados() / TotalAlumnos * 100;
    }
    public void MostrarTodosLosAlumnos(){
        if (TotalAlumnos == 0){
            Console.WriteLine("No hay alumnos registrados.");
            return;
        }
        Console.WriteLine("Matrícula | Nombre | Edad | Cal. 1 | Cal. 2 | Cal. 3 | Promedio | Estatus");
        for (int i = 0; i < Alumnos.Count; i++){
            Console.WriteLine(Alumnos[i].ToString());
        }
    }
}
