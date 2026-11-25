using System;
public class ContactoIndividual : Contacto{
        private string _apellidos = string.Empty;
        private DateTime _fechaNacimiento;
        private string _puestoTrabajo =string.Empty;
        public string Apellidos{
            get { 
                return _apellidos; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El Apellido no puede estar vacío.");
                }     
                _apellidos = value; 
            }
        }
        public DateTime FechaNacimiento{
            get{
                return _fechaNacimiento;
            }
            set{
                if (value == DateTime.MinValue){
                    throw new ArgumentException("La fecha del nacimiento no es válida.");
                    }
                    _fechaNacimiento = value;
            }
        }
        public string PuestoTrabajo{
            get { 
                return _puestoTrabajo; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El puesto de trabajo no puede estar vacío.");
                }     
                _puestoTrabajo = value; 
            }
        }
        public ContactoIndividual(int _id, string _nombre,string _telefono, string _correo, string _direccion, DateTime _fechaRegistro,
        CategoriaComercial _categoria, NivelPrioridad _prioridad, EstadoContacto _estado, DateTime _ultimaInteraccion,
        DateTime _proximoSeguimiento, string _apellidos, DateTime _fechaNacimiento, string _puestoTrabajo) 
        : base(_id, _nombre,_telefono, _correo, _direccion,  _fechaRegistro, _categoria, _prioridad,  _estado, _ultimaInteraccion,
        _proximoSeguimiento){
        Apellidos = _apellidos;
        FechaNacimiento = _fechaNacimiento;
        PuestoTrabajo = _puestoTrabajo;
        }
        public override void MostrarInformacion(){
            base.MostrarInformacion();
            Console.WriteLine("Apellidos: " + _apellidos);
            Console.WriteLine("Fecha de Nacimiento: " + _fechaNacimiento);
            Console.WriteLine("Puesto de Trabajo: " + _puestoTrabajo);
        }
        public override string ObtenerTipoContacto(){
            return "Individual";
        }





    }
