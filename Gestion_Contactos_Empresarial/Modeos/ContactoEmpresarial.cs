using System;
    public class ContactoEmpresarial : Contacto{
        private string _rfc = string.Empty;
        private string _nombreRepresentante = string.Empty;
        private string _sectorEmpresarial = string.Empty;
        private string _sitioWeb = string.Empty;
        public string RFC{
            get { 
                return _rfc; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El RFC no puede estar vacío.");
                }     
                _rfc = value; 
            }
        }
        public string NombreRepresentante{
            get { 
                return _nombreRepresentante; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El Nombre del Representante no puede estar vacío.");
                }     
                _nombreRepresentante = value; 
            }
        }
        public string SectorEmpresarial{
            get { 
                return _sectorEmpresarial; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El Sector Empresarial no puede estar vacío.");
                }     
                _sectorEmpresarial = value; 
            }
        }
        public string SitioWeb{
            get { 
                return _sitioWeb; 
            }
            set {
                if(string.IsNullOrWhiteSpace(value)){
                    throw new ArgumentException("El Sitio Web no puede estar vacío.");
                }     
                _sitioWeb = value; 
            }
        }
        public ContactoEmpresarial(int _id, string _nombre,string _telefono, string _correo, string _direccion, DateTime _fechaRegistro,
        CategoriaComercial _categoria, NivelPrioridad _prioridad, EstadoContacto _estado, DateTime _ultimaInteraccion,
        DateTime _proximoSeguimiento, string _rfc, string _nombreRepresentante, string _sectorEmpresarial, string _sitioWeb ) 
        : base(_id, _nombre,_telefono, _correo, _direccion,  _fechaRegistro, _categoria, _prioridad,  _estado, _ultimaInteraccion,
        _proximoSeguimiento){
        RFC = _rfc;
        NombreRepresentante = _nombreRepresentante;
        SectorEmpresarial = _sectorEmpresarial;
        SitioWeb =_sitioWeb;
        }  
        public override void MostrarInformacion(){
            base.MostrarInformacion();
            Console.WriteLine("RFC: " + _rfc);
            Console.WriteLine("Nombre del Reprecentante: " + _nombreRepresentante);
            Console.WriteLine("Sector Empresarial: " + _sectorEmpresarial);
            Console.WriteLine("Sitio Web: " + _sitioWeb);
        }
        public override string ObtenerTipoContacto(){
            return "Empresarial";
        }
    }
