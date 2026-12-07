using System;
public class Seguimiento{
    private int _idSeguimiento;
    private int _idContacto;
    private DateTime _fechaProgramada;
    private string _motivo = string.Empty;
    private NivelPrioridad _prioridad;
    private bool _realizado;
    private string _observaciones = string.Empty;

    public int IdSeguimiento{
        get { 
            return _idSeguimiento; 
        }
        set {
            if(value <= 0){
                throw new ArgumentException("El ID no puede ser negativo.");
            }
            _idSeguimiento = value; 
        }
    }
    public int IdContacto{
        get { 
            return _idContacto; 
        }
        set {
            if(value <= 0){
                throw new ArgumentException("El ID de contacto no puede ser negativo.");
            }
            _idContacto = value; 
        }
    }
    public DateTime FechaProgramada{
        get{
            return _fechaProgramada;
        }
        set{
            if (value == DateTime.MinValue){
                throw new ArgumentException("La fecha no es válida.");
                }
                _fechaProgramada = value;
        }
    }
    public string Motivo{
        get { 
            return _motivo; 
        }
        set {
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("El motivo no puede estar vacía.");
            }     
            _motivo = value; 
        }
    }
    public NivelPrioridad Prioridad{
        get { 
            return _prioridad; 
        }
        set {
            if (!Enum.IsDefined(typeof(NivelPrioridad), value)){
                throw new ArgumentException("El tipo interacion no puede estar vacío.");
            }     
            _prioridad = value; 
        }
    }
    public bool Realizado{
        get{
            return _realizado;
        }
        set{
            _realizado = value;
        }
    }
    public string Observaciones{
        get { 
            return _observaciones; 
        }
        set {
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("Las observaciones no puede estar vacía.");
            }     
            _observaciones = value; 
        }
    }
    public Seguimiento(int _idSeguimiento, int _idContacto, DateTime _fechaProgramada, string _motivo, NivelPrioridad _prioridad,
    bool _realizado, string _observaciones){
        IdSeguimiento = _idSeguimiento;
        IdContacto =_idContacto;
        FechaProgramada = _fechaProgramada;
        Motivo =_motivo;
        Prioridad = _prioridad;
        Realizado = _realizado;
        Observaciones =_observaciones;
        
    }
    public void MostrarInformacion(){
        Console.WriteLine("================================");
        Console.WriteLine("     SEGUIMIENTO     ");
        Console.WriteLine("================================");
        Console.WriteLine("Id Seguimiento: " + _idSeguimiento);
        Console.WriteLine("Id Contacto: " + _idContacto);
        Console.WriteLine("Fecha Programada: " + _fechaProgramada);
        Console.WriteLine("Motivo: " + _motivo);
        Console.WriteLine("Prioridad: " + _prioridad);
        Console.WriteLine("Realizado: " + _realizado);
        Console.WriteLine("Observaciones: " + _observaciones);
        Console.WriteLine("================================");
    }
    public void MarcarComoRealizado(){
        Realizado = true;
    }
    public void ActualizarFecha(DateTime nuevaFecha){
        FechaProgramada = nuevaFecha;
    }
    public bool EstaVencido(){
        return !Realizado && FechaProgramada.Date < DateTime.Today;
    }
    public bool EsParaHoy(){
        return FechaProgramada.Date == DateTime.Today;
    }
    
}
