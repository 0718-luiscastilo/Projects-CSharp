using System;
using System.Collections.Generic;
using System.Linq;
    public class GestorInteracciones{
        private List<Interaccion> interacciones;
        private GestorContactos gestorContactos;

        public GestorInteracciones(GestorContactos gestorContactos){
            interacciones = new List<Interaccion>();
            this.gestorContactos = gestorContactos;
        }
        public int TotalInteracciones(){
            return interacciones.Count;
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
            interacciones.Add(nuevaInteraccion);
        }
        public void ActualizarUltimaInteraccion(int idContacto, DateTime fechaInteraccion){
            Contacto contacto = gestorContactos.BuscarPorId(idContacto);
            if (contacto == null){
                throw new InvalidOperationException("El contacto no existe.");
            }
            contacto.UltimaInterracion = fechaInteraccion;
        }
    }
