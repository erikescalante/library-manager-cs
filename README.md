# LibraryManagerCs — Sistema de Gestión de Biblioteca

Aplicación de consola desarrollada en **C# (.NET 10)** para la administración de una biblioteca: gestión del catálogo de libros, registro de socios, control de préstamos y devoluciones, consultas estadísticas mediante **LINQ** y persistencia de datos en **archivos JSON**.

Proyecto integrador orientado a poner en práctica los fundamentos de la **Programación Orientada a Objetos (POO)**, arquitectura por capas, colecciones genéricas, manejo de excepciones y serialización JSON.

> **Estado del proyecto:** En desarrollo.

---

## Tabla de contenidos

- [Funcionalidades principales](#funcionalidades-principales)
- [Reglas de negocio](#reglas-de-negocio)
- [Arquitectura y estructura del proyecto](#arquitectura-y-estructura-del-proyecto)
- [Diagramas de diseño](#diagramas-de-diseño)
- [Tecnologías y dependencias](#tecnologías-y-dependencias)
- [Requisitos previos y ejecución](#requisitos-previos-y-ejecución)
- [Documentación de referencia](#documentación-de-referencia)

---

## Funcionalidades principales

El alcance del sistema (detallado en [`Statement.pdf`](Statement.pdf)) se organiza en seis módulos:

1. **Gestión de libros (`BookService`)**
   - Registro, modificación y baja/retiro de libros con código identificador único generado automáticamente.
   - Búsquedas por código, título, autor o género literario (incluyendo coincidencias parciales).
   - Listado completo del catálogo, libros disponibles y libros actualmente prestados.

2. **Gestión de socios (`MemberService`)**
   - Registro de dos tipos de usuarios mediante herencia (`Member` como clase base abstracta):
     - **Socio lector (`ReaderMember`)**: habilitado para préstamos a domicilio.
     - **Lector de sala (`RoomReader`)**: habilitado exclusivamente para lectura dentro de la biblioteca.
   - Modificación de datos, baja lógica, reactivación, búsqueda por DNI o nombre/apellido y consulta de historial de préstamos.

3. **Gestión de préstamos (`LoanService`)**
   - Registro de préstamos con actualización automática del estado de disponibilidad del libro.
   - Consultas por código de préstamo, préstamos activos, vencidos, por socio, por libro y por rango de fechas.

4. **Gestión de devoluciones (`LoanService`)**
   - Registro de devoluciones mediante código de préstamo con marca de fecha efectiva.
   - Consulta de devoluciones realizadas, devoluciones fuera de término y préstamos pendientes.

5. **Consultas y estadísticas con LINQ (`ReportService`)**
   - Libros más prestados y autores con mayor cantidad de préstamos acumulados.
   - Totales de préstamos realizados, activos y vencidos.
   - Agrupación de libros por género y de socios por tipo.
   - Socios con mayor cantidad de préstamos históricos, préstamos por mes, porcentaje de catálogo prestado y búsquedas con filtros combinados.

6. **Persistencia en JSON (`JsonFileManager`)**
   - Carga inicial de datos desde archivos JSON (`books.json`, `members.json`, `loans.json`) e inicialización automática cuando los archivos aún no existen.
   - Serialización y deserialización mediante `System.Text.Json` y DTOs internos de almacenamiento (`*StorageDto`) para preservar el encapsulamiento del dominio.

---

## Reglas de negocio

- **Libros:** el ISBN debe ser único y no se permite eliminar o retirar un libro mientras tenga un préstamo activo.
- **Socios:** el DNI debe ser único; la baja es lógica (conserva el registro y su historial) y no puede efectuarse si el socio posee préstamos activos. Un socio inactivo no puede solicitar nuevos préstamos.
- **Socio lector (`ReaderMember`):** puede mantener como máximo **1 préstamo activo simultáneo**, con un plazo de **15 días** para su devolución.
- **Lector de sala (`RoomReader`):** puede solicitar múltiples libros simultáneamente dentro de la biblioteca, con devolución requerida **dentro de la misma jornada**.
- **Préstamos:** un préstamo vencido continúa considerándose activo hasta que se registre su devolución efectiva.

---

## Arquitectura y estructura del proyecto

La solución sigue una arquitectura en capas con separación de responsabilidades:

```text
LibraryManagerCs/
├── Diagrams/                           # Diagramas de diseño (.drawio y .jpg)
│   ├── DomainModel.jpg
│   ├── RepositoryModel.jpg
│   └── ServiceModel.jpg
├── LibraryManagerCs/
│   ├── Data/                           # Archivos de persistencia JSON
│   │   ├── books.json
│   │   ├── members.json
│   │   └── loans.json
│   ├── Domain/
│   │   ├── DTOs/                       # Objetos de transferencia para actualizaciones
│   │   ├── Entities/                   # Book, Member, ReaderMember, RoomReader, Loan
│   │   ├── Enums/                      # LoanStatus, LoanType
│   │   └── Helpers/                    # Utilidades (generación de IDs)
│   ├── Persistence/
│   │   └── JsonFileManager.cs          # Lectura y escritura genérica en JSON
│   ├── Repositories/
│   │   ├── Interfaces/                 # IBookRepository, IMemberRepository, ILoanRepository
│   │   └── Implementations/            # Repositorios con mapeo a DTOs de almacenamiento
│   ├── Services/                       # Lógica de negocio y reportes LINQ
│   ├── Exceptions/                     # Excepciones personalizadas del dominio
│   ├── Presentation/                   # Interfaz de usuario en consola
│   ├── LibraryManagerCs.csproj
│   └── Program.cs
├── LibraryManagerCs.slnx
├── global.json
└── Statement.pdf                       # Enunciado y especificación funcional
```

---

## Diagramas de diseño

Los diagramas editables (`.drawio`) y exportados (`.jpg`) se encuentran en la carpeta [`Diagrams/`](Diagrams/):

- **Modelo de dominio:** [`Diagrams/DomainModel.jpg`](Diagrams/DomainModel.jpg)
- **Modelo de repositorios:** [`Diagrams/RepositoryModel.jpg`](Diagrams/RepositoryModel.jpg)
- **Modelo de servicios:** [`Diagrams/ServiceModel.jpg`](Diagrams/ServiceModel.jpg)

---

## Tecnologías y dependencias

- **Lenguaje y runtime:** C# / .NET 10.0 (`net10.0`, configurado en [`global.json`](global.json))
- **Persistencia:** `System.Text.Json`
- **Consultas:** LINQ
- **Interfaz de consola:** [`BetterConsoleTables`](https://www.nuget.org/packages/BetterConsoleTables) (`2.0.5-rc1`) para el formateo de tablas en terminal

---

## Requisitos previos y ejecución

### Requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) o superior compatible según `global.json`.

### Clonar y compilar

```bash
git clone git@github.com:erikescalante/library-manager-cs.git
cd library-manager-cs
dotnet restore
dotnet build
```

### Ejecutar

```bash
dotnet run --project LibraryManagerCs
```

---

## Documentación de referencia

- [`Statement.pdf`](Statement.pdf): Enunciado general, entidades, reglas de negocio por módulo, criterios de aceptación y requisitos técnicos del proyecto integrador.
