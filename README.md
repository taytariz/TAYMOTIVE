
# TAYMOTIVE V2

Sistema web de administración y seguimiento de actividades fitness.

## Información del proyecto

- **Universidad:** Universidad Politécnica Internacional
- **Carrera:** Ingeniería Informática
- **Curso:** Técnicas de Programación
- **Estudiante:** Tariz Taylor Calero
- **Profesor:** Luis Felipe Mora Umaña
- **Proyecto:** Proyecto #2 - TAYMOTIVE V2
- **Año:** 2026

## Descripción

TAYMOTIVE V2 es una aplicación web diseñada para facilitar la administración de gimnasios y el seguimiento de las actividades físicas de sus usuarios.

Esta versión incorpora una migración de Windows Forms a Blazor y sustituye el almacenamiento mediante archivos JSON por una base de datos relacional MySQL.

El sistema aplica programación orientada a objetos, arquitectura MVC, principios SOLID, Clean Code, patrón Repository e inyección de dependencias.

## Estado del proyecto

| Indicador | Resultado |
|---|---:|
| Pruebas unitarias | 658 |
| Pruebas aprobadas | 658 |
| Pruebas fallidas | 0 |
| Cobertura de controladores | 88% |
| Errores de compilación | 0 |
| Advertencias de compilación | 0 |
| Tablas de base de datos | 10 |
| Roles de acceso | 4 |

## Mejoras de V1 a V2

- Migración de Windows Forms a Blazor.
- Migración de archivos JSON a MySQL.
- Implementación de repositorios para el acceso a datos.
- Autenticación y autorización mediante roles.
- Registro público de usuarios.
- Creación de cuentas para entrenadores.
- Panel independiente para entrenadores.
- Administración de mensualidades.
- Registro de pagos.
- Generación de comprobantes.
- Notificaciones de vencimientos.
- Restablecimiento de contraseñas.
- Activación y desactivación de usuarios.
- Mejoras en reportes, objetivos e insignias.
- Ampliación de las pruebas unitarias.
- Incorporación de SonarAnalyzer.

## Roles y funcionalidades

### Administrador general

- Gestión de usuarios.
- Gestión de entrenadores.
- Administración y asignación de rutinas.
- Registro de mediciones físicas.
- Gestión de visitas y clases.
- Administración de objetivos fitness.
- Evaluación de insignias.
- Notificaciones de entrenadores.
- Reportes y estadísticas.

### Administrador de pagos

- Generación individual y grupal de mensualidades.
- Registro de pagos.
- Consulta de comprobantes.
- Notificaciones de vencimientos.
- Restablecimiento de contraseñas.
- Activación y desactivación de usuarios.

### Entrenador

- Consulta del perfil profesional.
- Consulta de usuarios asignados.
- Seguimiento de rutinas.
- Consulta de mediciones físicas.
- Seguimiento del progreso.
- Consulta de notificaciones.

### Usuario

- Consulta del perfil personal.
- Cambio de contraseña.
- Consulta de rutinas.
- Historial de mediciones.
- Historial de visitas.
- Seguimiento de objetivos fitness.
- Consulta de insignias.
- Registro y visualización del progreso.
- Consulta de notificaciones.
- Historial de mensualidades.
- Consulta e impresión de comprobantes.

## Tecnologías utilizadas

| Tecnología | Propósito |
|---|---|
| C# | Lenguaje de programación |
| .NET 10 | Plataforma de desarrollo |
| Blazor | Interfaz web |
| MySQL | Base de datos relacional |
| MySqlConnector | Conexión con la base de datos |
| HTML y CSS | Diseño de interfaces |
| xUnit | Pruebas unitarias |
| Moq | Simulación de dependencias |
| Coverlet | Cobertura de código |
| SonarAnalyzer | Análisis estático |
| Visual Studio Code | Entorno de desarrollo |
| Git y GitHub | Control de versiones |
| Jira | Gestión del proyecto |

## Arquitectura del sistema

El proyecto utiliza una organización basada en MVC, complementada con el patrón Repository.

- **Modelo:** representa las entidades del sistema.
- **Vista:** presenta la información mediante componentes Blazor.
- **Controlador:** ejecuta la lógica de negocio y las validaciones.
- **Repositorio:** administra el acceso a la base de datos.

### Flujo general

Usuario → Vista → Controlador → Repositorio → MySQL

### Estructura del proyecto

```text
TAYMOTIVE/
│
├── Database/
├── Documentation/
├── SampleData/
├── src/
│   ├── TaymotiveModels/
│   ├── TaymotiveController/
│   ├── TaymotiveWeb/
│   └── Taymotive/
├── tests/
│   └── TaymotiveTests/
├── .gitignore
├── README.md
└── Taymotive.sln
```

El proyecto Taymotive conserva la implementación original de Windows Forms. La aplicación web correspondiente a V2 se encuentra en TaymotiveWeb.

## Base de datos

La base de datos relacional utilizada se denomina `taymotive_v2`.

### Tablas principales

| Tabla | Descripción |
|---|---|
| Users | Información y cuentas de usuarios |
| Trainers | Información de entrenadores |
| TrainerAccounts | Relación entre entrenadores y cuentas |
| Routines | Rutinas de entrenamiento |
| Measurements | Mediciones físicas |
| Visits | Registro de visitas y clases |
| FitnessGoals | Objetivos fitness |
| Badges | Insignias |
| RoutineProgress | Seguimiento del progreso |
| MonthlyPayments | Mensualidades y pagos |

La base de datos utiliza claves primarias, claves foráneas y restricciones de unicidad para garantizar la integridad de la información.

Los archivos JSON de SampleData se conservan como datos de ejemplo y recursos para la migración, no como almacenamiento principal de la aplicación web.

## Principios de programación

Durante el desarrollo se aplicaron los siguientes conceptos:

- Encapsulamiento.
- Herencia.
- Abstracción.
- Polimorfismo.
- Responsabilidad única.
- Abierto y cerrado.
- Sustitución de Liskov.
- Segregación de interfaces.
- Inversión de dependencias.
- Inyección de dependencias.
- Clean Code.
- Patrón Repository.
- Arquitectura MVC.

## Requisitos de instalación

- Windows 10 o Windows 11.
- SDK de .NET 10.
- MySQL Server 8.
- Git.
- Visual Studio Code.
- Navegador web.
- MySQL Workbench (opcional).

## Instalación y ejecución

### 1. Clonar el repositorio

```powershell
git clone -b v2 https://github.com/taytariz/TAYMOTIVE.git

cd TAYMOTIVE
```

### 2. Verificar la versión de .NET

```powershell
dotnet --version
```

### 3. Restaurar dependencias

```powershell
dotnet restore Taymotive.sln
```

### 4. Configurar la base de datos

Abrir MySQL Workbench y preparar la base de datos taymotive_v2 utilizando los scripts SQL disponibles en la carpeta Database.

Los scripts deben ejecutarse según sus dependencias, incluyendo la creación del esquema, la migración de datos y las actualizaciones correspondientes a mensualidades y cuentas de entrenadores.

No ejecutar nuevamente las migraciones sobre una base de datos que ya se encuentre configurada sin revisar previamente su contenido.

### 5. Configurar la conexión

Ejecutar en PowerShell:

```powershell
$credential = Get-Credential `
    -UserName "root" `
    -Message "Credenciales de MySQL"

$password = $credential.GetNetworkCredential().Password

$env:TAYMOTIVE_DB_CONNECTION = "Server=localhost;Port=3306;Database=taymotive_v2;User ID=$($credential.UserName);Password=$password"

Remove-Variable password, credential
```

Verificar la existencia de la variable de entorno:

```powershell
Test-Path Env:TAYMOTIVE_DB_CONNECTION
```

Las credenciales de conexión no deben almacenarse directamente en el código fuente ni publicarse en GitHub.

### 6. Compilar el proyecto

```powershell
dotnet build Taymotive.sln --no-incremental
```

### 7. Ejecutar la aplicación web

En la misma terminal donde se configuró la conexión:

```powershell
dotnet run --project "src\TaymotiveWeb" --launch-profile https
```

Abrir el navegador en:

https://localhost:7171

Si el navegador presenta una advertencia relacionada con el certificado HTTPS de desarrollo, se puede configurar mediante:

```powershell
dotnet dev-certs https --trust
```

## Pruebas unitarias

Las pruebas unitarias se encuentran en:

```text
tests/TaymotiveTests/
```

Se utilizaron xUnit y Moq para verificar las reglas de negocio, validaciones y operaciones de los controladores.

### Ejecutar todas las pruebas

```powershell
dotnet test "tests\TaymotiveTests\TaymotiveTests.csproj"
```

### Ejecutar pruebas con cobertura

```powershell
dotnet test "tests\TaymotiveTests\TaymotiveTests.csproj" --collect:"XPlat Code Coverage"
```

El reporte generado se encuentra dentro de la carpeta TestResults, en el archivo coverage.cobertura.xml.

### Consultar la cobertura de los controladores

```powershell
$report = Get-ChildItem `
    "tests\TaymotiveTests\TestResults" `
    -Recurse `
    -Filter "coverage.cobertura.xml" |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if (-not $report) {
    throw "No se encontro el reporte de cobertura."
}

[xml]$coverage = Get-Content $report.FullName -Raw

$lines = @(
    $coverage.coverage.packages.package.classes.class |
    Where-Object {
        $_.name -like "TaymotiveController.Controllers.*"
    } |
    ForEach-Object {
        $_.lines.line
    } |
    Where-Object {
        $null -ne $_
    }
)

$total = $lines.Count

$covered = @(
    $lines |
    Where-Object {
        [int]$_.hits -gt 0
    }
).Count

if ($total -gt 0) {
    $percentage = [math]::Round(
        ($covered / $total) * 100,
        2
    )

    Write-Host "Lineas totales: $total"
    Write-Host "Lineas cubiertas: $covered"
    Write-Host "Cobertura de controladores: $percentage%"
}
```

### Resultados obtenidos

| Indicador | Resultado |
|---|---:|
| Pruebas iniciales | 460 |
| Pruebas nuevas | 198 |
| Total de pruebas | 658 |
| Pruebas aprobadas | 658 |
| Pruebas fallidas | 0 |
| Pruebas omitidas | 0 |
| Líneas totales de controladores | 2599 |
| Líneas cubiertas | 2287 |
| Cobertura inicial | 52.14% |
| Cobertura final | 88% |

La cobertura obtenida supera el mínimo académico del 60% y el objetivo adicional del 80%.

## Análisis de calidad

El proyecto incorpora SonarAnalyzer.CSharp para realizar análisis estático del código.

### Verificar SonarAnalyzer

```powershell
dotnet list Taymotive.sln package |
Select-String -Pattern "SonarAnalyzer"
```

### Compilar tratando advertencias como errores

```powershell
dotnet build Taymotive.sln --no-incremental -warnaserror
```

La última compilación de verificación finalizó correctamente, sin errores ni advertencias.

## Gestión del proyecto

El desarrollo se organizó mediante la metodología Scrum, utilizando Jira para administrar épicas, funcionalidades, tareas y avances.

Git y GitHub se utilizaron para mantener el historial de cambios y controlar las versiones del código fuente.

### Versiones

- **V1:** aplicación original desarrollada con Windows Forms y JSON.
- **V2:** aplicación web desarrollada con Blazor y MySQL.
- **Etiqueta v1.0:** referencia histórica de la primera versión.
- **Rama v2:** desarrollo de la segunda versión.

## Documentación técnica

La documentación técnica incluye:

- Introducción y objetivos.
- Descripción del sistema.
- Arquitectura.
- Diseño de base de datos.
- Diagrama entidad-relación.
- Principios de programación.
- Manual de instalación.
- Manual de usuario.
- Resultados de pruebas unitarias.
- Cobertura de código.
- Aprendizajes y conclusiones.

[Consultar documentación técnica de TAYMOTIVE V2](Documentation/TAYMOTIVE_Documentacion_Tecnica_v2.pdf)

## Limitaciones y mejoras futuras

- Incorporar almacenamiento seguro de contraseñas mediante hash.
- Ampliar las pruebas del controlador TrainerAccountsController.
- Incorporar pruebas de integración y de interfaz.
- Mejorar la separación del acceso a datos de cuentas de entrenadores.
- Incorporar notificaciones externas por correo electrónico.
- Revisar determinadas validaciones y reportes.
- Incorporar facturación electrónica para un eventual uso comercial.

Los comprobantes generados corresponden a recibos internos y las notificaciones se presentan dentro de la aplicación.

## Repositorio

https://github.com/taytariz/TAYMOTIVE

## Autora

Tariz Taylor Calero

Ingeniería Informática

Universidad Politécnica Internacional

2026

---

TAYMOTIVE V2 - Fitness Management System

Proyecto desarrollado con fines académicos.
