using System;
using System.Collections.Generic;
using System.Linq;
    public class GestorInteracciones{
        private List<Interaccion> interacciones;
        private GestorContactos gestorContactos;
        private IAlmacenamiento<Interaccion> almacenamiento;

        public GestorInteracciones(GestorContactos gestorContactos, IAlmacenamiento<Interaccion> almacenamiento){
            if (gestorContactos == null){
                throw new ArgumentNullException(nameof(gestorContactos));
            }
            if (almacenamiento == null){
                throw new ArgumentNullException(nameof(almacenamiento));
            }
            interacciones = new List<Interaccion>();
            this.gestorContactos = gestorContactos;
            this.almacenamiento = almacenamiento;
        }
        public int TotalInteracciones{
            get { 
                return interacciones.Count; 
            }
        }
        public void RegistrarInteraccion(Interaccion nuevaInteraccion){
            if(nuevaInteraccion == null){
                throw new ArgumentNullException(nameof(nuevaInteraccion), "La interacción no puede ser nula.");
            }
            if(interacciones.Any(i => i.IdInteraccion == nuevaInteraccion.IdInteraccion)){
                throw new InvalidOperationException($"Ya existe una interacción con el ID {nuevaInteraccion.IdInteraccion}.");
            }
            Contacto contacto = gestorContactos.BuscarPorId(nuevaInteraccion.IdContacto);
            if (contacto == null){
                throw new InvalidOperationException("El contacto asociado no existe.");
            }
            // Actualizar la última interacción del contacto
            ActualizarUltimaInteraccion(nuevaInteraccion.IdContacto, nuevaInteraccion.Fecha);
            interacciones.Add(nuevaInteraccion);
        }
        public void ActualizarUltimaInteraccion(int idContacto, DateTime fechaInteraccion){
            Contacto contacto = gestorContactos.BuscarPorId(idContacto);
            if (contacto == null){
                throw new InvalidOperationException("El contacto no existe.");
            }
            contacto.UltimaInterracion = fechaInteraccion;
        }
        public void ObtenerTodasLasInteracciones(){
            foreach (var interaccion in interacciones){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, ID Contacto: {interaccion.IdContacto}, Fecha: {interaccion.Fecha}, Tipo: {interaccion.Tipo}, Notas: {interaccion.Descripcion}");
            }
        }
        public void ObtenerInteraccionesPorContacto(int idContacto){
            var interaccionesDelContacto = interacciones.Where(i => i.IdContacto == idContacto).ToList();
            if (!interaccionesDelContacto.Any()){
                Console.WriteLine("No se encontraron interacciones para el contacto con ID: " + idContacto);
                return;
            }
            foreach (var interaccion in interaccionesDelContacto){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, Fecha: {interaccion.Fecha}, Tipo: {interaccion.Tipo}, Notas: {interaccion.Descripcion}");
            }
        }
        public void BuscarInteraccionPorId(int id){
            var interaccion = interacciones.FirstOrDefault(i => i.IdInteraccion == id);
            if (interaccion == null){
                Console.WriteLine("No se encontró la interacción con ID: " + id);
                return;
            }
            interaccion.MostrarInformacion();
        }
        public void ObtenerInteraccionesPorTipo(TipoInteraccion tipo){
            var interaccionesPorTipo = interacciones.Where(i => i.Tipo == tipo).ToList();
            if (!interaccionesPorTipo.Any()){
                Console.WriteLine("No se encontraron interacciones del tipo: " + tipo);
                return;
            }
            foreach (var interaccion in interaccionesPorTipo){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, ID Contacto: {interaccion.IdContacto}, Fecha: {interaccion.Fecha}, Notas: {interaccion.Descripcion}");
            }
        }
        public void ObtenerInteraccionesPorPeriodo(DateTime inicio, DateTime fin){
            if (inicio > fin){
                throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.");
            }
            var interaccionesEnPeriodo = interacciones.Where(i => i.Fecha >= inicio && i.Fecha <= fin).ToList();
            if (!interaccionesEnPeriodo.Any()){
                Console.WriteLine($"No se encontraron interacciones entre {inicio} y {fin}");
                return;
            }
            foreach (var interaccion in interaccionesEnPeriodo){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, ID Contacto: {interaccion.IdContacto}, Fecha: {interaccion.Fecha}, Tipo: {interaccion.Tipo}, Notas: {interaccion.Descripcion}");
            }
        }
        public void ObtenerInteraccionesRecientes(int cantidad){
            if (cantidad <= 0){
                throw new ArgumentException("La cantidad debe ser mayor que cero.");
            }
            var interaccionesRecientes = interacciones.OrderByDescending(i => i.Fecha).Take(cantidad).ToList();
            if (!interaccionesRecientes.Any()){
                Console.WriteLine("No se encontraron interacciones recientes.");
                return;
            }
            foreach (var interaccion in interaccionesRecientes){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, ID Contacto: {interaccion.IdContacto}, Fecha: {interaccion.Fecha}, Tipo: {interaccion.Tipo}, Notas: {interaccion.Descripcion}");
            }
        }
        public void ActualizarDescripcion(int id, string nuevaDescripcion){
            if (string.IsNullOrWhiteSpace(nuevaDescripcion)){
                throw new ArgumentException("La descripción no puede estar vacía.");
            }
            var interaccion = interacciones.FirstOrDefault(i => i.IdInteraccion == id);
            if (interaccion == null){
                throw new InvalidOperationException("No se encontró la interacción con ID: " + id);
            }
            interaccion.Descripcion = nuevaDescripcion;
        }
        public void ActualizarResultado(int id, string nuevoResultado){
            if (string.IsNullOrWhiteSpace(nuevoResultado)){
                throw new ArgumentException("El resultado no puede estar vacío.");
            }
            var interaccion = interacciones.FirstOrDefault(i => i.IdInteraccion == id);
            if (interaccion == null){
                throw new InvalidOperationException("No se encontró la interacción con ID: " + id);
            }
            interaccion.Resultado = nuevoResultado;
        }
        public void ActualizarTipo(int id, TipoInteraccion nuevoTipo){
            if (string.IsNullOrWhiteSpace(nuevoTipo.ToString())){
                throw new ArgumentException("El tipo de interacción no puede estar vacío.");
            }
            var interaccion = interacciones.FirstOrDefault(i => i.IdInteraccion == id);
            if (interaccion == null){
                throw new InvalidOperationException("No se encontró la interacción con ID: " + id);
            }
            interaccion.Tipo = nuevoTipo;
        }
        public void ActualizarFecha(int id, DateTime nuevaFecha){
            var interaccion = interacciones.FirstOrDefault(i => i.IdInteraccion == id);
            if (interaccion == null){
                throw new InvalidOperationException("No se encontró la interacción con ID: " + id);
            }
            interaccion.Fecha = nuevaFecha;
        }
        public void EliminarInteraccion(int id){
            var interaccion = interacciones.FirstOrDefault(i => i.IdInteraccion == id);
            if (interaccion == null){
                throw new InvalidOperationException("No se encontró la interacción con ID: " + id);
            }
            interacciones.Remove(interaccion);
        }
        public void ObtenerTotalInteracciones(){
            Console.WriteLine("Total de interacciones registradas: " + TotalInteracciones);
        }
        public void ContarInteraccionesPorTipo(TipoInteraccion tipo){
            int cantidad = interacciones.Count(i => i.Tipo == tipo);
            Console.WriteLine($"Total de interacciones del tipo {tipo}: {cantidad}");
        }
        public void ContarInteraccionesPorContacto(int idContacto){
            int cantidad = interacciones.Count(i => i.IdContacto == idContacto);
            Console.WriteLine($"Total de interacciones para el contacto con ID {idContacto}: {cantidad}");
        }
        public void ObtenerInteraccionesDelDia(){
            DateTime hoy = DateTime.Today;
            var interaccionesDelDia = interacciones.Where(i => i.Fecha.Date == hoy).ToList();
            if (!interaccionesDelDia.Any()){
                Console.WriteLine("No se encontraron interacciones para el día de hoy.");
                return;
            }
            foreach (var interaccion in interaccionesDelDia){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, ID Contacto: {interaccion.IdContacto}, Fecha: {interaccion.Fecha}, Tipo: {interaccion.Tipo}, Notas: {interaccion.Descripcion}");
            }
        }
        public void ObtenerInteraccionesDelMes(int mes, int año){
            if (mes < 1 || mes > 12){
                throw new ArgumentOutOfRangeException(nameof(mes), "El mes debe estar entre 1 y 12.");
            }
            var interaccionesDelMes = interacciones.Where(i => i.Fecha.Month == mes && i.Fecha.Year == año).ToList();
            if (!interaccionesDelMes.Any()){
                Console.WriteLine($"No se encontraron interacciones para el mes {mes} del año {año}.");
                return;
            }
            foreach (var interaccion in interaccionesDelMes){
                Console.WriteLine($"ID Interacción: {interaccion.IdInteraccion}, ID Contacto: {interaccion.IdContacto}, Fecha: {interaccion.Fecha}, Tipo: {interaccion.Tipo}, Notas: {interaccion.Descripcion}");
            }
        }

  }
