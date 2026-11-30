using System;
public class RegistroActividad{
    private int _idRegistro;
    private DateTime _fechaHora;
    private string _tipoOperacion =string.Empty;
    private string _descripcion = string.Empty;
    private int _idContacto;
    public int IdRegistro{
        get { 
            return _idRegistro; 
        }
        set {
            if(value <= 0){
                throw new ArgumentException("El ID no puede ser negativo.");
            }
            _idRegistro = value; 
        }
    }
    public DateTime FechaHora{
        get{
            return _fechaHora;
        }
        set{
            if (value == DateTime.MinValue){
                throw new ArgumentException("La fecha no es válida.");
                }
                _fechaHora = value;
        }
    }
    public string TipoOperacion{
        get { 
            return _tipoOperacion; 
        }
        set {
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("El tipo Operacion no puede estar vacío.");
            }     
            _tipoOperacion = value; 
        }
        }
    public string Descripcion{
        get { 
            return _descripcion; 
        }
        set {
            if(string.IsNullOrWhiteSpace(value)){
                throw new ArgumentException("La descripciono no puede estar vacía.");
            }     
            _descripcion = value; 
        }
    }
    public int IdContacto{
        get { 
            return _idContacto; 
        }
        set {
            if(value <= 0){
                throw new ArgumentException("El ID no puede ser negativo.");
            }
            _idContacto = value; 
        }
    }
    public RegistroActividad(int _idRegistro, DateTime _fechaHora, string _tipoOperacion, string _descripcion, int _idContacto){
        IdRegistro = _idRegistro;
        FechaHora = _fechaHora;
        TipoOperacion = _tipoOperacion;
        Descripcion = _descripcion;
        IdContacto =_idContacto;
    }
    public void MostrarInformacion(){
            Console.WriteLine("================================");
            Console.WriteLine("     REGISTRO DE TAREA     ");
            Console.WriteLine("================================");
            Console.WriteLine("Id Regiatro: " + _idRegistro);
            Console.WriteLine("Fecha de Registro: " + _fechaHora);
            Console.WriteLine("Tipo de Operacion: " + _tipoOperacion);
            Console.WriteLine("Descripcion: " + _descripcion);
            Console.WriteLine("Id Contacto : " + _idContacto);
            Console.WriteLine("================================");
        }
}
