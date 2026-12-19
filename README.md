# NeuroHealth Desktop

Aplicación de escritorio desarrollada en **C# / .NET (Windows Forms)** para automatizar el flujo de atención en el servicio de guardia de una clínica médica: admisión de pacientes, clasificación automática de **triaje**, registro de observaciones de evolución clínica y panel de estadísticas en tiempo real.

---

## Características principales

- **Admisión y Cola de Espera (FIFO):** Registro de pacientes adultos de **Guardia** (con requerimiento de camilla) y **Pediátricos** (con adulto responsable obligatorio), ingresando inicialmente en estado `SinEvaluar`.
- **Motor Automático de Triaje (`async/await`):** Evaluación objetiva de signos vitales (pulso, temperatura, presión arterial, saturación de oxígeno y nivel de dolor) ejecutada de forma asincrónica con indicador visual de progreso sin bloquear la interfaz:
  - **Nivel Rojo (Crítico):** Saturación < 90%, pulso > 120 lpm, temperatura ≥ 39.0 °C o dolor ≥ 9.
  - **Nivel Amarillo (Intermedio):** Saturación 90–94%, pulso 100–120 lpm, temperatura 38.0–38.9 °C o dolor 6–8.
  - **Nivel Verde (Estable):** Constantes dentro de parámetros fuera de riesgo agudo.
- **Panel Visual Interactivo:** Grillas diferenciadas para pacientes en espera y admitidos, resaltado por colores según nivel de urgencia y consulta rápida de ficha clínica mediante **doble clic** aprovechando polimorfismo (`ObtenerDescripcion()`).
- **Observaciones Médicas (LIFO):** Historial clínico por DNI ordenado de la nota más reciente a la más antigua, habilitado únicamente para pacientes que ya fueron evaluados en el triaje.
- **Estadísticas en Tiempo Real:** Conteo de pacientes en espera y admitidos, distribución por nivel de urgencia, edad promedio y porcentaje de pacientes críticos.
- **Persistencia en Archivos:** Almacenamiento desacoplado en archivos de texto delimitados por `|` (`pacientes.txt` y `observaciones.txt`).

---

## Arquitectura del proyecto

El sistema aplica separación de responsabilidades en capas desacopladas:

```text
├── NeuroHealthDesktop(E)/
│   ├── Dominio/        # Entidades de negocio (Paciente, PacienteGuardia, PacientePediatrico, SignosVitales, Observacion)
│   ├── Enums/          # Tipos enumerados (NivelUrgencia, TipoPaciente, MotivoConsulta)
│   ├── Interfaces/     # Contratos de repositorios y servicio de triaje
│   ├── Servicios/      # Lógica de negocio, validaciones y ResultadoOperacion<T>
│   ├── Repositorios/   # Persistencia física en archivos planos (.txt)
│   └── Forms/          # Capa de presentación Windows Forms
├── Demo/Datos/         # Archivos .txt con lote de datos de prueba
└── InformeTecnico.pdf  # Documentación técnica completa de arquitectura y diseño
```

Para más detalles sobre decisiones de diseño y Programación Orientada a Objetos aplicada, consultar el **[Informe Técnico](./InformeTecnico.pdf)**.

---

## Requisitos y ejecución

- **Sistema Operativo:** Windows 10 / 11
- **SDK:** .NET 10.0 (`net10.0-windows`) / Visual Studio 2022 o superior

### Compilar y ejecutar desde consola

```powershell
dotnet run --project "NeuroHealthDesktop(E)/NeuroHealthDesktop.csproj"
```

*(Opcional)* Para iniciar con el lote de datos de prueba en modo desarrollo, copiar la carpeta `Demo/Datos` dentro del directorio de salida `bin/Debug/net10.0-windows/Datos`.

---

## Contexto académico y autores

Proyecto desarrollado para la asignatura **Programación en C# / .NET** — **UPSO** (Año lectivo 2026).

- **Integrantes:**
  - Yamila Gisele Peña
  - Tadeo Angel Mion Griggio
- **Docentes:** Martín Montaña, Haydee Gabriela Heded
