using System;
public abstract class Contacto{
    private int _id;
    private string _nombre = string.Empty;
    private string _telefono = string.Empty;
    private string _correo = string.Empty;
    private string _direccion = string.Empty;
    private DateTime _fechaRegistro;
    private CategoriaComercial _categoria;
    private NivelPrioridad _prioridad;
    private EstadoContacto _estado;
    private DateTime _ultimaInteraccion;
    private DateTime _proximoSeguimiento;
    public int Id{
            get { 
                return _id; 
            }
            set {
                if(value <= 0){
                    throw new ArgumentException("El ID no puede ser negativo.");
                }
                _id = value; 
            }
        }
        public string Nombre{
            get { 
                return _nombre; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El modelo no puede estar vacío.");
                }     
                _nombre = value; 
            }
        }
        public string Telefono{
            get { 
                return _telefono; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El modelo no puede estar vacío.");
                }     
                _telefono = value; 
            }
        }
        public string Correo{
            get { 
                return _correo; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El modelo no puede estar vacío.");
                }     
                _correo = value; 
            }
        }
        public string Direccion{
            get { 
                return _direccion; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El modelo no puede estar vacío.");
                }     
                _direccion = value; 
            }
        }
        public DateTime FechaRegistro{
            get{
                return _fechaRegistro;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha del reporte no es válida.");
                    }
                    _fechaRegistro = value;
            }
        }
        public CategoriaComercial Categoria{
            get { 
                return _categoria; 
            }
            set {
                if (!Enum.IsDefined(typeof(CategoriaComercial), value)){
                    throw new ArgumentException("La categoria no puede estar vacío.");
                }     
                _categoria = value; 
            }
        }
        public NivelPrioridad Prioridad{
            get { 
                return _prioridad; 
            }
            set {
                if(!Enum.IsDefined(typeof(NivelPrioridad),value)){
                    throw new ArgumentException("La Proriedad no puede estar vacío.");
                }     
                _prioridad = value; 
            }
        }
        public EstadoContacto Estado{
            get { 
                return _estado; 
            }
            set {
                if (!Enum.IsDefined(typeof(EstadoContacto), value)){
                    throw new ArgumentException("El estado no puede estar vacío.");
                }     
                _estado = value; 
            }
        }
        public DateTime UltimaInterracion{
            get{
                return _ultimaInteraccion;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha del la ultima interaccion no es válida.");
                    }
                    _ultimaInteraccion = value;
            }
        }
        public DateTime ProximoSeguimiento{
            get{
                return _proximoSeguimiento;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha del seguimiento no es válida.");
                    }
                    _proximoSeguimiento = value;
            }
        }
        public Contacto(int _id, string _nombre,string _telefono, string _correo, string _direccion, DateTime _fechaRegistro,
        CategoriaComercial _categoria, NivelPrioridad _prioridad, EstadoContacto _estado, DateTime _ultimaInteraccion,
        DateTime _proximoSeguimiento){
        Id =_id;
        Nombre = _nombre;
        Telefono = _telefono;
        Correo = _correo;
        Direccion = _direccion;
        FechaRegistro = _fechaRegistro;
        Categoria = _categoria;
        Prioridad = _prioridad;
        Estado = _estado;
        UltimaInterracion =_ultimaInteraccion;
        ProximoSeguimiento = _proximoSeguimiento;
        }
        public  virtual void MostrarInformacion(){
            Console.WriteLine("Id: " + _id);
            Console.WriteLine("Nombre: " + _nombre);
            Console.WriteLine("Telefono: " + _telefono);
            Console.WriteLine("Correo: " + _correo);
            Console.WriteLine("Direccion: " + _direccion);
            Console.WriteLine("Fecha de Registro: " + _fechaRegistro);
            Console.WriteLine("Categoria: " + _categoria);
            Console.WriteLine("Prioridad: " + _prioridad);
            Console.WriteLine("Estado: " + _estado);
            Console.WriteLine("Ultima Interacciob: " + _ultimaInteraccion);
            Console.WriteLine("Proximo Seguimiento: " + _proximoSeguimiento);

        }
        public void ActualizarPrioridad(NivelPrioridad nuevaPrioridad){
            Prioridad = nuevaPrioridad;
        }
        public void CambiarCategoria(CategoriaComercial nuevaCategoria){
            Categoria = nuevaCategoria;
        }
        public void CambiarEstado(EstadoContacto nuevoEstado){
            Estado = nuevoEstado;
        }
        public void RegistrarInteraccion(DateTime nuevaInteracion){
            UltimaInterracion = nuevaInteracion;
        }
        public void ProgramarSeguimiento(DateTime nuevaFecha){
            ProximoSeguimiento = nuevaFecha;
        }
        public abstract string ObtenerTipoContacto();

    }
