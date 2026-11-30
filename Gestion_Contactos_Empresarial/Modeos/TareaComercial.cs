using System;
public class TareaComercial{
        private int _idTarea;
        private int _idContacto;
        private string _descripcion = string.Empty;
        private DateTime _fechaCreacion;
        private DateTime _fechaLimite;
        private NivelPrioridad _prioridad;
        private EstadoTarea _estado;
        public int IdTarea{
            get { 
                return _idTarea; 
            }
            set {
                if(value <= 0){
                    throw new ArgumentException("El ID no puede ser negativo.");
                }
                _idTarea = value; 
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
        public DateTime FechaCreacion{
            get{
                return _fechaCreacion;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha no es válida.");
                    }
                    _fechaCreacion = value;
            }
        }
        public DateTime FechaLimite{
            get{
                return _fechaLimite;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha no es válida.");
                    }
                    _fechaLimite = value;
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
        public EstadoTarea Estado{
            get { 
                return _estado; 
            }
            set {
                if (!Enum.IsDefined(typeof(NivelPrioridad), value)){
                    throw new ArgumentException("El tipo interacion no puede estar vacío.");
                }     
                _estado = value; 
            }
        }
        public TareaComercial(int _idTarea,int _idContacto, string _descripcion, DateTime _fechaCreacion, DateTime _fechaLimite,
        NivelPrioridad _prioridad, EstadoTarea _estado){
            IdTarea = _idTarea;
            IdContacto = _idContacto;
            Descripcion = _descripcion;
            FechaCreacion =_fechaCreacion;
            FechaLimite = _fechaLimite;
            Prioridad =_prioridad;
            Estado =_estado;
        }
        public void MostrarInformacion(){
            Console.WriteLine("================================");
            Console.WriteLine("     TAREA COMERCIAL     ");
            Console.WriteLine("================================");
            Console.WriteLine("Id Tarea: " + _idTarea);
            Console.WriteLine("Id Contacto: " + _idContacto);
            Console.WriteLine("Descripcion: " + _descripcion);
            Console.WriteLine("Fecha de Creacion: " + _fechaCreacion);
            Console.WriteLine("Fecha Limite : " + _fechaLimite);
            Console.WriteLine("Prioridad: " + _prioridad);
            Console.WriteLine("Estado: " + _estado);
            Console.WriteLine("================================");
        }
        public void CompletarTarea(EstadoTarea nuevoEstado){
            Estado = nuevoEstado;
        }
        public void CancelarTarea(){
            Estado = EstadoTarea.Cancelada;
        }
        public bool EstaVencida(){
            return Estado == EstadoTarea.Pendiente &&
            FechaLimite.Date < DateTime.Today;
        }
        public int ObtenerDiasRestantes(){
            return (FechaLimite.Date - DateTime.Today).Days;
        }

    }

