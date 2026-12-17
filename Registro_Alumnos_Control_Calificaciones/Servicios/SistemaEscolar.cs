using System;
using System.Globalization;

namespace SistemaEscolar.Servicios
{
public class SistemaEscolar{
    public Grupo GrupoActual { get; set; }
    public bool EnEjecucion { get; set; }
    private const string RutaArchivo = "alumnos.txt";
    public SistemaEscolar(){
        GrupoActual = new Grupo("3A", new List<Alumno>(), 30);
        EnEjecucion = false;
    }
    public void Iniciar(){
        EnEjecucion = true;
        while (EnEjecucion){
            MostrarMenu();
            int opcion = LeerEntero("Seleccione una opción: ", 1, 7);
            switch ((OpcionMenu)opcion){
                case OpcionMenu.RegistrarAlumno:
                    RegistrarAlumno();
                    break;
                case OpcionMenu.MostrarAlumnos:
                    MostrarAlumnos();
                    break;
                case OpcionMenu.BuscarAlumno:
                    BuscarAlumno();
                    break;
                case OpcionMenu.MostrarEstadisticas:
                    MostrarEstadisticas();
                    break;
                case OpcionMenu.GuardarAlumos:
                    GuardarAlumnos();
                    break;
                case OpcionMenu.CargarAlumnos:
                    CargarAlumnos();
                    break;
                case OpcionMenu.Salir:
                    EnEjecucion = false;
                    Console.WriteLine("Saliendo del sistema...");
                    break;
            }
            if (EnEjecucion){
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }
        }
    }
    public void MostrarMenu(){
        Console.WriteLine("\n--- SISTEMA ESCOLAR ---");
        Console.WriteLine("1. Registrar alumno");
        Console.WriteLine("2. Mostrar todos los alumnos");
        Console.WriteLine("3. Buscar alumno por matrícula");
        Console.WriteLine("4. Mostrar estadísticas del grupo");
        Console.WriteLine("5. Guardar Alumno");
        Console.WriteLine("6. Cargar Alumno");
        Console.WriteLine("7. Salir");
    }
    public void RegistrarAlumno(){
        if (GrupoActual.TotalAlumnos >= GrupoActual.CapacidadMaxima){
            Console.WriteLine("El grupo ya alcanzó su capacidad máxima.");
            return;
        }
        string nombreCompleto = LeerTexto("Nombre completo: ");
        string matricula = LeerTexto("Matrícula: ");
        if (GrupoActual.ExisteMatricula(matricula)){
            Console.WriteLine("Ya existe un alumno con esa matrícula.");
            return;
        }
        int edad = LeerEntero("Edad: ", 5, 100);
        double[] calificaciones = new double[3];
        for (int i = 0; i < calificaciones.Length; i++){
            calificaciones[i] = LeerCalificacion($"Calificación {i + 1}: ");
        }
        Alumno alumno = new Alumno(nombreCompleto, matricula, edad, calificaciones);
        if (GrupoActual.AgregarAlumno(alumno)){
            Console.WriteLine("Alumno registrado correctamente.");
        }
        else{
            Console.WriteLine("No se pudo registrar al alumno.");
        }
    }
    public void MostrarAlumnos(){
        if (GrupoActual.TotalAlumnos == 0){
            Console.WriteLine("No hay alumnos registrados.");
            return;
        }
        GrupoActual.MostrarTodosLosAlumnos();
    }
    public void BuscarAlumno(){
        if (GrupoActual.TotalAlumnos == 0){
            Console.WriteLine("No hay alumnos registrados.");
            return;
        }
        string matricula = LeerTexto("Ingrese la matrícula a buscar: ");
        Alumno alumno = GrupoActual.BuscarPorMatricula(matricula);
        if (alumno == null){
            Console.WriteLine("No se encontró ningún alumno con esa matrícula.");
        }
        else{
            Console.WriteLine("Matrícula | Nombre | Edad | Cal. 1 | Cal. 2 | Cal. 3 | Promedio | Estatus");
            Console.WriteLine(alumno.ToString());
        }
    }
    public void MostrarEstadisticas(){
        if (GrupoActual.TotalAlumnos == 0){
            Console.WriteLine("No hay alumnos registrados.");
            return;
        }
        Console.WriteLine("\n--- ESTADÍSTICAS DEL GRUPO ---");
        Console.WriteLine($"Total de alumnos: {GrupoActual.TotalAlumnos}");
        Console.WriteLine($"Promedio general: {GrupoActual.CalcularPromedioGeneral():F1}");
        Console.WriteLine($"Promedio más alto: {GrupoActual.ObtenerPromedioMasAlto():F1}");
        Console.WriteLine($"Promedio más bajo: {GrupoActual.ObtenerPromedioMasBajo():F1}");
        Console.WriteLine($"Aprobados: {GrupoActual.ContarAprobados()}");
        Console.WriteLine($"Reprobados: {GrupoActual.ContarReprobados()}");
        Console.WriteLine($"Porcentaje de aprobados: {GrupoActual.CalcularPorcentajeAprobados():F1}%");
    }
    public string LeerTexto(string mensaje){
        while (true){
            Console.Write(mensaje);
            string texto = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(texto)){
                return texto.Trim();
            }
            Console.WriteLine("El dato no puede estar vacío. Inténtelo de nuevo.");
        }
    }
    public int LeerEntero(string mensaje, int minimo, int maximo){
        while (true){
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            try{
                int numero = int.Parse(entrada);
                if (numero >= minimo && numero <= maximo){
                    return numero;
                }
                Console.WriteLine($"Ingrese un número entre {minimo} y {maximo}.");
            }
            catch (FormatException){
                Console.WriteLine("Ingrese un número entero válido.");
            }
            catch (OverflowException){
                Console.WriteLine("El número es demasiado grande.");
            }
            catch (ArgumentNullException){
                Console.WriteLine("Ingrese un número entero válido.");
            }
        }
    }
    public double LeerCalificacion(string mensaje){
        while (true){
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            try{
                double calificacion = double.Parse(entrada);
                if (calificacion >= 0 && calificacion <= 10){
                    return calificacion;
                }
                Console.WriteLine("La calificación debe estar entre 0 y 10.");
            }
            catch (FormatException){
                Console.WriteLine("Ingrese una calificación válida.");
            }
            catch (OverflowException){
                Console.WriteLine("La calificación es demasiado grande.");
            }
            catch (ArgumentNullException){
                Console.WriteLine("Ingrese una calificación válida.");
            }
        }
    }
    public void GuardarAlumnos(){
        try{
            using (StreamWriter escritor = new StreamWriter(RutaArchivo)){
                for (int i = 0; i < GrupoActual.Alumnos.Count; i++){
                    Alumno alumno = GrupoActual.Alumnos[i];
                    escritor.WriteLine($"{alumno.NombreCompleto}|{alumno.Matricula}|{alumno.Edad}|" +
                        $"{alumno.Calificaciones[0].ToString(CultureInfo.InvariantCulture)}|" +
                        $"{alumno.Calificaciones[1].ToString(CultureInfo.InvariantCulture)}|" +
                        $"{alumno.Calificaciones[2].ToString(CultureInfo.InvariantCulture)}");
            }
        }
        Console.WriteLine($"Se guardaron {GrupoActual.TotalAlumnos} alumnos en {RutaArchivo}.");
        }
        catch (IOException ex){
            Console.WriteLine($"No se pudo guardar el archivo: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex){
            Console.WriteLine($"No se pudo guardar el archivo: {ex.Message}");
        }
    }
    public void CargarAlumnos(){
        if (!File.Exists(RutaArchivo)){
            Console.WriteLine("Todavía no existe el archivo de alumnos.");
            return;
        }
        int cargados = 0;
        int omitidos = 0;
        try{
            using (StreamReader lector = new StreamReader(RutaArchivo)){
                string? linea;
                while ((linea = lector.ReadLine()) != null){
                    if (string.IsNullOrWhiteSpace(linea)){
                        continue;
                    }
                    string[] datos = linea.Split('|');
                    if (datos.Length != 6){
                        omitidos++;
                        continue;
                    }
                    try{
                        string nombreCompleto = datos[0].Trim();
                        string matricula = datos[1].Trim();
                        int edad = int.Parse(datos[2]);
                        double[] calificaciones = new double[3];
                        for (int i = 0; i < calificaciones.Length; i++){
                            calificaciones[i] = double.Parse(datos[3 + i], CultureInfo.InvariantCulture);
                        }
                        Alumno alumno = new Alumno(nombreCompleto, matricula, edad, calificaciones);
                        if (GrupoActual.AgregarAlumno(alumno)){
                            cargados++;
                        }
                        else{
                            omitidos++;
                        }
                    }catch (FormatException){
                        omitidos++;
                    }
                    catch (ArgumentException){
                        omitidos++;
                    }
                }
            }
            Console.WriteLine($"Se cargaron {cargados} alumnos. Omitidos: {omitidos}.");
            }catch (IOException ex){
                Console.WriteLine($"No se pudo cargar el archivo: {ex.Message}");
            }
    }
}
}
