# NeuroHealth Desktop

Aplicación de escritorio para Windows desarrollada en **C# y .NET (Windows Forms)** orientada a la gestión integral del flujo de atención en una guardia médica: admisión de pacientes, motor automático de clasificación de **triaje**, seguimiento de evolución clínica y panel de métricas en tiempo real.

![Panel Principal - NeuroHealth Desktop](./docs/screenshots/principal.png)

---

## Instalación rápida en Windows

El proyecto incluye un instalador nativo para Windows 10/11 (**autocontenido**, sin requerir que el equipo destino tenga instalado el runtime de .NET 10 ni SQL Server):

- **[Descargar NeuroHealthSetup-2.1.0.exe (Instalador Windows x64)](https://github.com/yamilacode/neurohealth-desktop/releases/download/v2.1.0/NeuroHealthSetup-2.1.0.exe)** *(o ver todas las versiones en [GitHub Releases](https://github.com/yamilacode/neurohealth-desktop/releases))*

1. Descargar y ejecutar **`NeuroHealthSetup-2.1.0.exe`**.
2. Seguir el asistente de instalación (permite crear acceso directo en el Escritorio y en el Menú Inicio, e incluye desinstalador estándar de Windows).
3. Al abrirse, si el equipo cuenta con SQL Server / LocalDB y la base `NeuroHealthDB`, se conectará automáticamente; de lo contrario operará con persistencia local en `%LOCALAPPDATA%\NeuroHealthDesktop\Datos`.

---

## Vistas del sistema

| Admisión de Pacientes | Evolución y Observaciones |
| :---: | :---: |
| ![Registro de Paciente](./docs/screenshots/registro.png) | ![Observaciones Médicas](./docs/screenshots/observaciones.png) |

| Métricas e Indicadores en Tiempo Real |
| :---: |
| ![Estadísticas Clínicas](./docs/screenshots/estadisticas.png) |

---

## Funcionalidades principales

- **Admisión y Cola de Espera (FIFO):** Registro diferenciado de pacientes de **Guardia** (con indicador de requerimiento de camilla) y **Pediátricos** (con registro obligatorio de adulto responsable), incorporados por orden de llegada en estado `SinEvaluar`.
- **Motor Automático de Triaje (`async/await`):** Clasificación objetiva basada en signos vitales (pulso, temperatura, presión arterial, saturación de oxígeno y escala de dolor), ejecutada de forma asincrónica con barra de progreso sin bloquear la interfaz gráfica:
  - **Rojo (Crítico):** Saturación < 90%, pulso > 120 lpm, temperatura ≥ 39.0 °C o dolor ≥ 9.
  - **Amarillo (Intermedio):** Saturación 90–94%, pulso 100–120 lpm, temperatura 38.0–38.9 °C o dolor 6–8.
  - **Verde (Estable):** Constantes vitales fuera de rangos de riesgo agudo.
- **Interfaz Estilo Dashboard Clínico:** Paleta moderna de alto contraste, grillas diferenciadas para cola de espera y pacientes admitidos con etiquetas cromáticas de urgencia y consulta de ficha completa con **doble clic** mediante polimorfismo (`ObtenerDescripcion()`).
- **Historial de Observaciones Médicas (LIFO):** Registro y búsqueda de evolución clínica por DNI ordenado de la nota más reciente a la más antigua, restringido exclusivamente a pacientes ya evaluados en el triaje.
- **Métricas en Tiempo Real:** Tarjetas de indicadores para pacientes en espera, admitidos, distribución por nivel de triaje, edad promedio y porcentaje de casos críticos.
- **Persistencia Híbrida Desacoplada (SQL Server + Archivos Locales):**
  - Se conecta por defecto a **SQL Server** (`NeuroHealthDB`) mediante `Microsoft.Data.SqlClient` y consultas parametrizadas (`RepositorioPacientesSql` y `RepositorioObservacionesSql`).
  - Si se instala o ejecuta en un equipo sin SQL Server disponible, cae automáticamente a persistencia en archivos planos en `%LOCALAPPDATA%\NeuroHealthDesktop\Datos` (`RepositorioPacientesArchivo` y `RepositorioObservacionesArchivo`), inicializando un lote de datos de ejemplo en el primer arranque.

---

## Arquitectura del sistema

Gracias al desacoplamiento mediante las interfaces `IRepositorioPacientes` e `IRepositorioObservaciones`, las capas de **Dominio** y **Servicios** operan de manera agnóstica al motor de almacenamiento activo:

```text
├── Database/
│   └── NeuroHealthDB.sql   # Script T-SQL de creación de base, tablas, restricciones CHECK e índices
├── Installer/
│   └── NeuroHealthSetup.iss # Script de empaquetado de instalador Windows (Inno Setup 6)
├── NeuroHealthDesktop(E)/
│   ├── Assets/             # Ícono vectorial multirresolución (neurohealth.ico)
│   ├── Datos/              # ConexionDB (SQL Server) y RutasDatosLocales (%LOCALAPPDATA%)
│   ├── Dominio/            # Entidades (Paciente, PacienteGuardia, PacientePediatrico, SignosVitales, Observacion)
│   ├── Enums/              # Tipos enumerados (NivelUrgencia, TipoPaciente, MotivoConsulta)
│   ├── Interfaces/         # Contratos de repositorios y servicio de triaje
│   ├── Servicios/          # Lógica de negocio, validaciones clínicas y ResultadoOperacion<T>
│   ├── Repositorios/       # Implementaciones para SQL Server (*Sql) y archivos planos (*Archivo)
│   ├── Forms/              # Interfaz gráfica en Windows Forms y sistema de diseño (Tema.cs)
│   └── appsettings.json    # Configuración de cadena de conexión y modo ("Auto", "SqlServer" o "Archivos")
└── docs/screenshots/       # Capturas de pantalla de la aplicación
```

---

## Configuración de Base de Datos y Desarrollo

Para utilizar el motor **SQL Server / LocalDB**, ejecutar el script [`Database/NeuroHealthDB.sql`](./Database/NeuroHealthDB.sql) en SSMS o mediante `sqlcmd`:

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i "Database/NeuroHealthDB.sql"
```

### Compilar y ejecutar en desarrollo

```powershell
dotnet run --project "NeuroHealthDesktop(E)/NeuroHealthDesktop.csproj"
```

### Generar el instalador localmente

```powershell
dotnet publish "NeuroHealthDesktop(E)/NeuroHealthDesktop.csproj" -c Release -r win-x64 --self-contained true -o "publish/win-x64"
iscc "Installer/NeuroHealthSetup.iss"
```

---

## Autora

Desarrollado por **Yamila Peña** ([@yamilacode](https://github.com/yamilacode)).
