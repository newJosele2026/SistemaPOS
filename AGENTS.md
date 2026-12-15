# POSIxoraSoft
## Resumen del proyecto

Desarrollar e implementar un sistema de Punto de Venta (POS) de escritorio en .NET Framework 4.8 y Windows Forms, diseñado para optimizar, agilizar y automatizar la gestión operativa, tarifaria y administrativa de parqueaderos en Colombia con una capacidad de al menos 10 puestos. El sistema busca resolver la problemática de control manual en patios de estacionamiento, liquidación de tiempos y tarifas, cobro de servicios adicionales (custodia de cascos y venta de artículos), administración de convenios/mensualidades, cuadres de caja y copias de seguridad de datos, minimizando pérdidas económicas, demoras en el servicio y garantizando un control integral del negocio.

## Stack técnico

- Desktop: .NET 4.8, C# (Web API)
- Base de datos: firebird 5.0.4
- Autenticación: JWT
- Pruebas: xUnit (backend)

## Estructura del repo

```
POSIxoraSoft/
├── POSIxoraSoft.slnx              → solución, 1 solo proyecto
├── POSIxoraSoft/
│   ├── POSIxoraSoft.csproj        → .NET Framework 4.8, WinExe, AnyCPU (formato clásico, no SDK)
│   ├── App.config                 → configuración de runtime y conexión Firebird (connectionStrings)
│   ├── packages.config            → paquetes NuGet (formato clásico)
│   ├── Program.cs                 → Main; punto de entrada WinForms (actual: `AdministrarRol`)
│   ├── Properties/                → AssemblyInfo, Resources, Settings
│   ├── view/                      → WinForms (código + .Designer.cs + .resx)
│   ├── model/                     → entidades POCO y contexto EF (`POSIxoraSoftContext`)
│   ├── DTO/                       → objetos de transferencia (ej. `RolDTO.cs`)
│   ├── mapper/                    → mapeos entre DTO y modelo
│   ├── repositories/              → acceso a datos (ADO.NET / EF)
│   │   └── interface/             → contratos de repositorio
│   ├── services/                  → lógica de negocio
│   ├── config/                    → configuración de BD (`DbConfig.cs`)
│   ├── util/                      → utilidades comunes (`Util.cs`)
│   ├── exception/                 → manejo de excepciones
│   ├── loggin/                    → logging (nombre actual en repo; pendiente normalizar a `logging/`)
│   ├── thread/                    → hilos/rutinas
│   └── email/                     → utilidades de correo
├── contexto/                      → contexto del proyecto
│   ├── LLMS.txt                   → alcance y requerimientos
│   └── Documentos/                → manuales, .docx, .sql, .drawio, diagramas ERD
├── data/
│   └── POS.fdb                    → base Firebird 5.0.4
├── test/
│   └── insert ligeros.sql         → script DML de ejemplo (tabla ROL)
├── docker-compose.yml             → Firebird 5.0.4, puerto 3050, volumen ./data
├── Screenshots/                   → capturas de referencia UI
├── skill/                         → skills instaladas para agentes
├── .agents/skills.json
├── AGENTS.md
├── README.md
└── memoria/                       → notas de sesión (ignorada por Git)
```

## Cómo correr el proyecto

```bash
# Desktop
cd src/backend/API
dotnet run
```

## Cómo correr las pruebas

```bash
# Desktop
dotnet test
```

**Antes de dar por terminada una tarea, corre las pruebas y asegúrate de que pasen.**

## Convenciones de código

- C#: PascalCase para clases y métodos, camelCase para variables locales
- Angular: seguir la guía de estilo oficial de Angular; componentes standalone
- Commits: formato `tipo(alcance): descripción` (ej. `feat(ventas): agregar descuento por producto`)
- No usar `any` en TypeScript salvo justificación explícita en comentario

## Reglas de negocio importantes

- Capacidad Mínima de Patio: El sistema debe controlar parqueaderos con un mínimo de 10 puestos. No se permitirá la entrada de un vehículo si la capacidad de puestos disponibles para su categoría se encuentra al 100% de ocupación.
- Liquidación Tarifaria Fraccionada: Toda salida de vehículo se liquidará automáticamente calculando el tiempo transcurrido (por minuto, fracción, hora o día) según las tarifas vigentes y aplicando los periodos de tolerancia o gracia configurados bajo la normativa de parqueaderos en Colombia.
- Independencia de Servicios Adicionales: La custodia de cascos de motociclistas y la venta de artículos de mostrador deben liquidarse de forma independiente, registrándose con tarifas propias e identificadores únicos discriminados en el recibo y en el arqueo de caja.
- Validación Obligatoria de Mensualidades: Al ingresar un vehículo afiliado a contrato o mensualidad, el sistema comprobará automáticamente la vigencia del contrato; si está vencido, se advertirá al cajero para liquidar con tarifa ordinaria o proceder con su renovación.
- Control y Trazabilidad de Anulaciones: Ningún registro de venta podrá ser eliminado físicamente de la base de datos. Cualquier anulación de venta debe ser aprobada por el Administrador, debiendo registrar una justificación explícita para auditoría.
- Cuadre Obligatorio de Turno: Ningún cajero podrá finalizar su turno sin ingresar el conteo físico de dinero en caja, el cual será confrontado automáticamente contra el total de transacciones registradas por el sistema para detectar faltantes o sobrantes.

## Qué NO hacer

- No modificar archivos bajo `/POSIxoraSoft/LLMS.txt`.
- No eliminar validaciones de negocio existentes sin aprobación explícita.
- No eliminar ni modificar validaciones que tenga el comentario `Validacion del negocio` .

## Pull requests

- Título descriptivo, referenciar el ticket si aplica
- Incluir capturas de pantalla si hay cambios visuales en el Desktop
- CI debe pasar en verde antes de pedir review

## Memoria y sesiones

- **Estas reglas aplican a cualquier IA o agente** que trabaje en este repositorio, sin importar la herramienta (OpenCode, Claude, Gemini, Copilot, Cursor, Codex, Cline, Windsurf, etc.).
- Al iniciar una sesión de trabajo, leer `memoria/MEMORY.md` y, si aplica, las notas recientes en `memoria/sesiones/`.
- Al finalizar una sesión relevante o cuando el usuario lo solicite, guardar un resumen en `memoria/sesiones/YYYY-MM-DD_<tema>.md` y mantener actualizado `memoria/MEMORY.md` (arquitectura vigente, decisiones técnicas, enlaces a las últimas sesiones y próximos pasos).
- La carpeta `memoria/` está excluida del control de versiones en `.gitignore` (`**/memoria/`).