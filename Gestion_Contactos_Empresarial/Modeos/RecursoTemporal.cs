using System;
public class RecursoTemporal{
     public RecursoTemporal(){
        Console.WriteLine("Objeto creado.");
    }

    ~RecursoTemporal(){
        Console.WriteLine("El objeto está siendo finalizado.");
    }
    
}
