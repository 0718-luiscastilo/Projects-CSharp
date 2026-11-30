using System;
using System.ComponentModel;
public class Interaccion{
        private int _idInteraccion;
        private DateTime _fecha;
        private TipoInteraccion _tipo;
        private string _descripcion = string.Empty;
        private string _resultado = string.Empty;
        private int _idContacto;
        public int IdInteraccion{
            get { 
                return _idInteraccion; 
            }
            set {
                if(value <= 0){
                    throw new ArgumentException("El ID no puede ser negativo.");
                }
                _idInteraccion = value; 
            }
        }
        public DateTime Fecha{
            get{
                return _fecha;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha no es válida.");
                    }
                    _fecha = value;
            }
        }
        public TipoInteraccion Tipo{
            get { 
                return _tipo; 
            }
            set {
                if (!Enum.IsDefined(typeof(TipoInteraccion), value)){
                    throw new ArgumentException("El tipo interacion no puede estar vacío.");
                }     
                _tipo = value; 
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
        public string Resultado{
            get { 
                return _resultado; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El resultado no puede estar vacío.");
                }     
                _resultado = value; 
            }
        }
        public int IdContacto{
            get { 
                return _idContacto; 
            }
            set {
                if(value <= 0){
                    throw new ArgumentException("El ID del contato no puede ser negativo.");
                }
                _idContacto = value; 
            }
        }
        public Interaccion(int _idInteraccion, DateTime _fecha, TipoInteraccion _tipo, string _descripcion, string _resultado, int _idContacto){
            IdInteraccion = _idInteraccion;
            Fecha =_fecha;
            Tipo = _tipo;
            Descripcion = _descripcion;
            Resultado = _resultado;
            IdContacto = _idContacto;
        }
        public void MostrarInformacion(){
            Console.WriteLine("================================");
            Console.WriteLine("     INTERACCIÓN COMERCIAL     ");
            Console.WriteLine("================================");
            Console.WriteLine("Id Interaccion: " + _idInteraccion);
            Console.WriteLine("Fecha y hora: " + _fecha);
            Console.WriteLine("Tipo: " + _tipo);
            Console.WriteLine("Descripcion: " + _descripcion);
            Console.WriteLine("Resultado: " + _resultado);
            Console.WriteLine("Id Conracto: " + _idContacto);
            Console.WriteLine("================================");
        }
        public void ActualizarResultado(string nuevoResultado){
            Resultado = nuevoResultado;
        }
        
    }
