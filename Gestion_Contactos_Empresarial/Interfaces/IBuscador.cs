using System;
using System.Collections.Generic;
    public interface IBuscador{
        Contacto BuscarPorId(IEnumerable<Contacto> contactos, int id);
        List<Contacto> BuscarPorNombre(IEnumerable<Contacto> contactos, string nombre);
        Contacto BuscarPorTelefono(IEnumerable<Contacto> contactos, string telefono);
        Contacto BuscarPorCorreo(IEnumerable<Contacto> contactos, string correo);
    }
