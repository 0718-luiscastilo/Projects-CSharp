# Diagnóstico de Fallas - Flota de Robots

Aplicación de consola desarrollada en **C#** para administrar una pequeña flota de robots industriales, consultar su información operativa y llevar un registro de reportes de fallas.

El proyecto está orientado a practicar programación orientada a objetos, herencia, polimorfismo, arreglos y persistencia básica mediante archivos de texto.

## Características

### Administración de robots
- Registrar robots de ensamblaje, soldadura y transporte.
- Mostrar la información de todos los robots.
- Buscar robots por ID o fabricante.
- Actualizar el estado operativo.
- Modificar las horas de funcionamiento.
- Ejecutar un diagnóstico individual.
- Consultar los robots que superan el umbral de horas de funcionamiento establecido en el programa (más de 2,000 horas).

### Reportes de fallas
- Registrar reportes asociados a un ID de robot.
- Consultar reportes de fallas.
- Actualizar el estado de un reporte.
- Generar reportes de información de robots y de fallas.
- Registrar datos como fecha, descripción, severidad, estado y solución.

### Persistencia de datos
La aplicación permite guardar y cargar información mediante archivos de texto:

- `robots.txt`: datos de los robots registrados.
- `falla.txt`: reportes de fallas.

La lectura y escritura se implementa con clases como `StreamReader`, `StreamWriter` y `File`.

## Tipos de robots

| Clase | Información específica |
|---|---|
| `RobotEnsamblaje` | Cantidad de piezas ensambladas, precisión milimétrica y tipo de herramienta |
| `RobotSoldadura` | Temperatura de soldadura, tipo de soldadura y cantidad de soldaduras |
| `RobotTransporte` | Capacidad de carga, velocidad de transporte y distancia recorrida |

Las tres clases derivan de `RobotIndustrial`, una clase abstracta que contiene los datos y comportamientos comunes.

## Estructura del proyecto

```text
Diagnóstico_Fallas_Flota_Robots/
├── Program.cs
├── Funciones.cs
├── RobotIndustrial.cs
├── RobotEnsamblaje.cs
├── RobotSoldadura.cs
├── RobotTransporte.cs
├── ReporteFalla.cs
├── robots.txt
├── falla.txt
└── Diagnóstico_Fallas_Flota_Robots.csproj
```

### Responsabilidad de los archivos

- **`Program.cs`**: punto de entrada de la aplicación; administra los arreglos, muestra el menú y dirige las opciones.
- **`Funciones.cs`**: contiene las operaciones del menú, el registro, las consultas, los diagnósticos y la lectura/escritura de archivos.
- **`RobotIndustrial.cs`**: clase abstracta con los atributos, propiedades y métodos comunes de los robots.
- **`RobotEnsamblaje.cs`**: especialización para robots de ensamblaje.
- **`RobotSoldadura.cs`**: especialización para robots de soldadura.
- **`RobotTransporte.cs`**: especialización para robots de transporte.
- **`ReporteFalla.cs`**: representa un reporte de falla asociado a un robot.

## Tecnologías y conceptos utilizados

- C#
- .NET 10
- Aplicación de consola
- Clases y objetos
- Encapsulamiento mediante propiedades
- Constructores
- Herencia
- Clase y métodos abstractos
- Polimorfismo mediante sobrescritura (`override`)
- Arreglos de objetos
- Validación de entradas con `TryParse`
- Manejo de fechas con `DateTime`
- Manejo de archivos de texto
- `StreamReader`, `StreamWriter` y `File`
- Manejo de excepciones con `try/catch`

## Requisitos

- .NET SDK 10.0
- Visual Studio, Visual Studio Code u otro editor compatible con proyectos .NET

El archivo del proyecto (`.csproj`) establece `net10.0` como framework de destino.

## Cómo ejecutar

1. Descarga o clona el repositorio.
2. Abre una terminal en la carpeta que contiene `Diagnóstico_Fallas_Flota_Robots.csproj`.
3. Ejecuta:

```bash
dotnet restore
dotnet run
```

También puedes abrir el archivo `.csproj` desde Visual Studio y ejecutar el proyecto.

## Uso general

Al iniciar, la aplicación presenta un menú con opciones para:

1. Registrar un robot.
2. Mostrar todos los robots.
3. Buscar un robot por ID.
4. Buscar robots por fabricante.
5. Actualizar el estado operativo.
6. Modificar las horas de funcionamiento.
7. Ejecutar un diagnóstico.
8. Mostrar robots que requieren mantenimiento.
9. Registrar un reporte de falla.
10. Consultar reportes de fallas.
11. Actualizar el estado de una falla.
12. Generar un reporte de robots.
13. Generar un reporte de fallas.
14. Guardar información de robots.
15. Cargar información de robots.
16. Guardar información de fallas.
17. Cargar información de fallas.
18. Salir.

## Archivos de datos

La aplicación trabaja con `robots.txt` y `falla.txt` en el directorio de trabajo desde el que se ejecuta.

Se recomienda conservar una copia de estos archivos antes de probar operaciones de guardado, ya que el programa los vuelve a escribir al guardar los datos.

Los archivos incluidos en el proyecto contienen registros de ejemplo. Si deseas comenzar desde cero, realiza una copia de seguridad y prepara archivos vacíos o elimina los registros de prueba antes de ejecutar la aplicación.

## Alcance y mejoras futuras

Este proyecto utiliza arreglos de tamaño fijo para almacenar robots y reportes, y archivos de texto para conservar la información. No utiliza base de datos ni una interfaz gráfica.

Algunas mejoras que se pueden desarrollar posteriormente:

- Reforzar la validación de datos al cargar archivos.
- Gestionar de forma más robusta los registros duplicados y las referencias a robots inexistentes.
- Mejorar el tratamiento de campos de texto que contengan comas en los archivos.
- Separar la lógica de negocio, el acceso a archivos y la interfaz de consola.
- Incorporar pruebas unitarias.
- Añadir una interfaz gráfica o una API.

## Propósito de aprendizaje

**Diagnóstico de Fallas - Flota de Robots** es un proyecto práctico para integrar los fundamentos de C# y la programación orientada a objetos en un escenario industrial: administrar equipos, consultar su estado y documentar incidencias de mantenimiento.
