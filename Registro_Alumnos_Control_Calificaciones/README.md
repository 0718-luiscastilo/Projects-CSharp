# Sistema de Registro de Alumnos y Control de Calificaciones

Aplicación de consola desarrollada en **C# y .NET 10** para administrar
los alumnos de un grupo escolar, registrar sus calificaciones y
consultar estadísticas académicas.

## Descripción

El sistema permite gestionar un grupo escolar con capacidad máxima
configurada de 30 alumnos. Cada alumno cuenta con nombre completo,
matrícula, edad y tres calificaciones. A partir de estas calificaciones,
la aplicación calcula su promedio y determina si está aprobado o
reprobado.

También incorpora persistencia básica mediante un archivo de texto
(`alumnos.txt`), de modo que los registros se puedan guardar y cargar
entre ejecuciones.

## Funcionalidades

-   **Registrar alumnos:** captura nombre, matrícula, edad y tres
    calificaciones.
-   **Validar información:** evita datos de texto vacíos, matrículas
    duplicadas, edades fuera del rango solicitado y calificaciones fuera
    del intervalo de 0 a 10.
-   **Controlar la capacidad del grupo:** impide registrar alumnos
    cuando se alcanza el límite configurado.
-   **Mostrar alumnos:** presenta la lista de alumnos con sus datos,
    calificaciones, promedio y estatus.
-   **Buscar por matrícula:** localiza un alumno mediante su matrícula.
-   **Calcular promedios:** obtiene el promedio individual y el promedio
    general del grupo.
-   **Consultar estadísticas:** muestra total de alumnos, promedio más
    alto y más bajo, cantidad de aprobados y reprobados, y porcentaje de
    aprobación.
-   **Guardar información:** almacena los registros en `alumnos.txt`.
-   **Cargar información:** lee los registros guardados y omite las
    líneas inválidas o los alumnos que no puedan agregarse al grupo.

## Tecnologías y conceptos utilizados

-   C#
-   .NET 10
-   Aplicación de consola
-   Programación orientada a objetos
-   Clases, propiedades y constructores
-   Encapsulamiento y validación mediante propiedades
-   Enumeraciones (`enum`)
-   Colecciones genéricas (`List<Alumno>`)
-   Arreglos (`double[]`)
-   Ciclos (`for`, `while`)
-   Estructuras de decisión (`if`, `switch`)
-   Manejo de excepciones (`try`, `catch`)
-   Lectura y escritura de archivos (`StreamReader`, `StreamWriter`)
-   Manejo de archivos con `System.IO`
-   Formato numérico con `CultureInfo`

## Estructura del proyecto

``` text
Registro_Alumnos_Control_Calificaciones/
│
├── Enumeraciones/
│   ├── EstatusAlumno.cs
│   └── OpcionMenu.cs
│
├── Modelos/
│   ├── Alumno.cs
│   └── Grupo.cs
│
├── Servicios/
│   └── SistemaEscolar.cs
│
├── Program.cs
├── Registro_Alumnos_Control_Calificaciones.csproj
└── alumnos.txt
```

> `bin/` y `obj/` son carpetas generadas durante la compilación y no
> forman parte de la estructura principal del código fuente.

## Responsabilidad de las clases

### `Alumno`

Representa a un alumno. Contiene sus datos personales y calificaciones,
calcula su promedio y determina su estatus académico.

Métodos y propiedades relevantes:

-   `CalcularPromedio()`
-   `EstaAprobado()`
-   `DeterminarEstatus()`
-   `Promedio`
-   `Estatus`

El sistema considera aprobado a un alumno cuando su promedio es igual o
superior a **6.0**.

### `Grupo`

Administra la colección de alumnos y las operaciones relacionadas con el
grupo.

Entre sus responsabilidades están:

-   Agregar alumnos y comprobar matrículas.
-   Buscar alumnos por matrícula.
-   Calcular el promedio general.
-   Obtener los promedios más alto y más bajo.
-   Contar aprobados y reprobados.
-   Calcular el porcentaje de aprobación.
-   Mostrar todos los alumnos.

### `SistemaEscolar`

Coordina la aplicación y su menú principal. Gestiona la interacción por
consola, solicita y valida los datos, ejecuta las operaciones del grupo
y controla el guardado y la carga de información.

### Enumeraciones

-   `EstatusAlumno`: define los estados `Aprobado` y `Reprobado`.
-   `OpcionMenu`: representa las opciones disponibles en el menú
    principal.

## Requisitos

-   SDK de **.NET 10**.
-   Visual Studio 2026, Visual Studio Code con C# Dev Kit, o cualquier
    editor compatible con .NET.
-   Terminal para ejecutar los comandos de .NET.

Puedes comprobar la instalación del SDK con:

``` bash
dotnet --version
```

## Instalación y ejecución

1.  Descarga o clona este repositorio.
2.  Abre una terminal en la carpeta que contiene
    `Registro_Alumnos_Control_Calificaciones.csproj`.
3.  Restaura las dependencias y compila el proyecto:

``` bash
dotnet restore
dotnet build
```

4.  Ejecuta la aplicación:

``` bash
dotnet run
```

## Menú principal

Al iniciar, se presenta el siguiente menú:

``` text
--- SISTEMA ESCOLAR ---
1. Registrar alumno
2. Mostrar todos los alumnos
3. Buscar alumno por matrícula
4. Mostrar estadísticas del grupo
5. Guardar Alumno
6. Cargar Alumno
7. Salir
```

Selecciona una opción e introduce los datos solicitados.

## Almacenamiento de datos

Los alumnos se guardan en un archivo de texto llamado `alumnos.txt`.
Cada línea representa un alumno y los campos están separados por el
carácter `|`.

Formato:

``` text
NombreCompleto|Matricula|Edad|Calificacion1|Calificacion2|Calificacion3
```

Ejemplo:

``` text
Luis|1|20|8|7|8
Juan|2|19|9|7|6
Ana|3|22|10|10|9
```

Las calificaciones se escriben usando el punto como separador decimal
para mantener un formato consistente al guardar y cargar los datos.

**Importante:** el archivo se busca mediante una ruta relativa
(`alumnos.txt`). Por ello, su ubicación depende del directorio de
trabajo desde el que se ejecute la aplicación. Si no existe, la opción
de carga informa que todavía no hay archivo.

## Estadísticas disponibles

El sistema puede mostrar:

-   Total de alumnos registrados.
-   Promedio general del grupo.
-   Promedio individual más alto.
-   Promedio individual más bajo.
-   Cantidad de alumnos aprobados.
-   Cantidad de alumnos reprobados.
-   Porcentaje de alumnos aprobados.

## Alcance actual

Esta versión administra un grupo en memoria durante la ejecución y
permite guardar/cargar sus alumnos mediante un archivo de texto. El
grupo se inicializa con el nombre `3A` y una capacidad máxima de 30
alumnos.

La aplicación no incluye actualmente una interfaz gráfica ni una base de
datos. Tampoco implementa administración de múltiples grupos o edición y
eliminación de alumnos.

## Posibles mejoras futuras

-   Incorporar edición y eliminación de alumnos.
-   Permitir administrar varios grupos.
-   Añadir validaciones más estrictas para las calificaciones y los
    datos cargados.
-   Proteger la colección de calificaciones para evitar modificaciones
    externas no controladas.
-   Manejar una ruta de almacenamiento configurable.
-   Migrar el almacenamiento a JSON o a una base de datos.
-   Crear pruebas unitarias.
-   Desarrollar una interfaz gráfica o una API.

## Objetivo de aprendizaje

Este proyecto permite practicar fundamentos de C# y aplicar programación
orientada a objetos en un caso práctico: la administración de
información académica. También integra colecciones, validaciones,
estructuras de control, excepciones y persistencia mediante archivos.

------------------------------------------------------------------------

**Proyecto:** Registro de Alumnos y Control de Calificaciones\
**Lenguaje:** C#\
**Plataforma:** .NET 10\
**Tipo:** Aplicación de consola
