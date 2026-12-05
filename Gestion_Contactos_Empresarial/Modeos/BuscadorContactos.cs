using System;
using System.Collections.Generic;
using System.Linq;
   public class BuscadorContactos{
        public Contacto BuscarPorId(IEnumerable<Contacto> contactos, int id){
            if (contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            return contactos.FirstOrDefault(c => c.Id == id);
        }
        public Contacto BuscarPorNombre(IEnumerable<Contacto> contactos, string nombre){
            if (contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            if (string.IsNullOrWhiteSpace(nombre)){
                throw new ArgumentException("El nombre no puede estar vacío.");
            }
            return contactos.FirstOrDefault( c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }
        public Contacto BuscarPorTelefono(IEnumerable<Contacto> contactos, string telefono){
            if (contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            if (string.IsNullOrWhiteSpace(telefono)){
                throw new ArgumentException("El teléfono no puede estar vacío.");
            }
            return contactos.FirstOrDefault(c => c.Telefono == telefono);
        }
        public Contacto BuscarPorCorreo(IEnumerable<Contacto> contactos, string correo){
            if (contactos == null){
                throw new ArgumentNullException(nameof(contactos));
            }
            if (string.IsNullOrWhiteSpace(correo)){
                throw new ArgumentException("El correo no puede estar vacío.");
            }

            return contactos.FirstOrDefault(c => c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase));
        }
        
    }
