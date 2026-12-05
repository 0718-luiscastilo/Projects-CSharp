using System;
using System.Collections.Generic;
using System.Linq;
    public class GestorContactos : IBuscador{
        private List<Contacto> contactos;
        private IAlmacenamiento<Contacto> almacenamiento;
        private IBuscador buscador;
        public GestorContactos(){
            contactos = new List<Contacto>();
        }
        public int TotalContactos{
            get { 
                return contactos.Count; 
            }
        }
        public void RegistrarContacto(Contacto nuevoContacto){
            if (nuevoContacto == null){
                throw new ArgumentNullException(nameof(nuevoContacto));
            }
            if (contactos.Any(c => c.Id == nuevoContacto.Id)){
                throw new InvalidOperationException("Ya existe un contacto con ese ID.");
            }
            if (contactos.Any(c => c.Telefono == nuevoContacto.Telefono)){
                throw new InvalidOperationException("El teléfono ya está registrado.");
            }
            if (contactos.Any(c => c.Correo.Equals(nuevoContacto.Correo, StringComparison.OrdinalIgnoreCase))){
                throw new InvalidOperationException("El correo ya está registrado.");
            }
            contactos.Add(nuevoContacto);
        }
        public void ObtenerTodosLosContactos(){
            foreach (var contacto in contactos){
                contacto.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }
        public List<Contacto> ObtenerContactosIndividuales(){
            return contactos.Where(c => c is ContactoIndividual).ToList();
        }
        public List<Contacto> ObtenerContactosEmpresariales(){
            return contactos.Where(c => c is ContactoEmpresarial).ToList();
        }
        public List<Contacto> ObtenerContactosActivos(){
            return contactos.Where(c => c.Estado == EstadoContacto.Activo).ToList();
        }
        public List<Contacto> ObtenerProspectos(){
            return contactos.Where(c => c.Categoria == CategoriaComercial.Prospecto).ToList();
        }
        public List<Contacto> ObtenerProveedores(){
            return contactos.Where(c => c.Categoria == CategoriaComercial.Proveedor).ToList();
        }
        public List<Contacto> ObtenerContactosInactivos(){
            return contactos.Where(c => c.Estado == EstadoContacto.Inactivo).ToList();
        }
        public Contacto BuscarPorId(IEnumerable<Contacto> contactos, int id){
            if(contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            return contactos.FirstOrDefault(c => c.Id == id);
        }
        public Contacto BuscarPorNombre(IEnumerable<Contacto> contactos, string nombre){
            if(contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            return contactos.FirstOrDefault(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }
        public Contacto BuscarPorTelefono(IEnumerable<Contacto> contactos, string telefono){
            if(contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            return contactos.FirstOrDefault(c => c.Telefono == telefono);
        }
        public Contacto BuscarPorCorreo(IEnumerable<Contacto> contactos, string correo){
            if(contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            return contactos.FirstOrDefault(c => c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase));
        }
        public void ActualizarNombre(int id, string nuevoNombre){
            if (string.IsNullOrWhiteSpace(nuevoNombre)){
                throw new ArgumentException("El nombre no puede estar vacío.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Nombre = nuevoNombre;
        }
        public void ActualizarTelefono(int id, string nuevoTelefono){
            if (string.IsNullOrWhiteSpace(nuevoTelefono)){
                throw new ArgumentException("El teléfono no puede estar vacío.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Telefono = nuevoTelefono;
        }
        public void ActualizarCorreo(int id, string nuevoCorreo){
            if (string.IsNullOrWhiteSpace(nuevoCorreo)){
                throw new ArgumentException("El correo no puede estar vacío.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Correo = nuevoCorreo;
        }
        public void ActualizarDireccion(int id, string nuevaDireccion){
            if (string.IsNullOrWhiteSpace(nuevaDireccion)){
                throw new ArgumentException("La dirección no puede estar vacía.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Direccion = nuevaDireccion;
        }
        public void ActualizarCategoria(int id, CategoriaComercial nuevaCategoria){
            if(!Enum.IsDefined(typeof(CategoriaComercial), nuevaCategoria)){
                throw new ArgumentException("Categoría no válida.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Categoria = nuevaCategoria;
        }
        public void ActualizarPrioridad(int id, NivelPrioridad nuevaPrioridad){
            if(!Enum.IsDefined(typeof(NivelPrioridad), nuevaPrioridad)){
                throw new ArgumentException("Prioridad no válida.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Prioridad = nuevaPrioridad;
        }
        public void ActualizarEstado(int id, EstadoContacto nuevoEstado){
            if(!Enum.IsDefined(typeof(EstadoContacto), nuevoEstado)){
                throw new ArgumentException("Estado no válido.");
            }
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Estado = nuevoEstado;
        }
        public void EliminarContacto(int id){
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contactos.Remove(contacto);
        }
        public void CambiarCategoria(int id, CategoriaComercial categoria){
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Categoria = categoria;
        }
        public void CambiarPrioridad(int id, NivelPrioridad prioridad){
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Prioridad = prioridad;
        }
        public void CambiarEstado(int id, EstadoContacto estado){
            Contacto contacto = BuscarPorId(contactos, id);
            if (contacto == null){
                throw new InvalidOperationException("No se encontró el contacto.");
            }
            contacto.Estado = estado;
        }
        public void ObtenerContactosPorCategoria(CategoriaComercial categoria){
            var contactosPorCategoria = contactos.Where(c => c.Categoria == categoria).ToList();
            foreach (var contacto in contactosPorCategoria){
                contacto.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }
        public void ObtenerContactosPorPrioridad(NivelPrioridad prioridad){
            var contactosPorPrioridad = contactos.Where(c => c.Prioridad == prioridad).ToList();
            foreach (var contacto in contactosPorPrioridad){
                contacto.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }
        public void ObtenerContactosPorEstado(EstadoContacto estado){
            var contactosPorEstado = contactos.Where(c => c.Estado == estado).ToList();
            foreach (var contacto in contactosPorEstado){
                contacto.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }
        public void ObtenerTotalContactos(){
            Console.WriteLine($"Total de contactos registrados: {TotalContactos}");
        }
        public void ContarContactosIndividuales(){
            int totalIndividuales = ObtenerContactosIndividuales().Count;
            Console.WriteLine($"Total de contactos individuales: {totalIndividuales}");
        }
        public void ContarContactosEmpresariales(){
            int totalEmpresariales = ObtenerContactosEmpresariales().Count;
            Console.WriteLine($"Total de contactos empresariales: {totalEmpresariales}");
        }
        public void ContarContactosPorCategoria(CategoriaComercial categoria){
            int totalPorCategoria = contactos.Count(c => c.Categoria == categoria);
            Console.WriteLine($"Total de contactos en la categoría {categoria}: {totalPorCategoria}");
        }
        public void ContarContactosPorPrioridad(NivelPrioridad prioridad){
            int totalPorPrioridad = contactos.Count(c => c.Prioridad == prioridad);
            Console.WriteLine($"Total de contactos con prioridad {prioridad}: {totalPorPrioridad}");
        }
        public void ContarContactosPorEstado(EstadoContacto estado){
            int totalPorEstado = contactos.Count(c => c.Estado == estado);
            Console.WriteLine($"Total de contactos con estado {estado}: {totalPorEstado}");
        }
        
    }