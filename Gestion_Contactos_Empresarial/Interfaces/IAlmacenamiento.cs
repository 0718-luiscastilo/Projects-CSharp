using System;
using System.Collections.Generic;
public interface IAlmacenamiento<T>{
    void Guardar(List<T> elementos, string ruta);

    List<T> Cargar(string ruta);    
}
