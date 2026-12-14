# FinDash CR

App Android que suma en colones los dólares y las criptomonedas de una persona, le muestra cuánto ha ganado o perdido y le avisa cuando un precio o el tipo de cambio cruza el monto que definió.

Proyecto final de Programación Móvil (BISI10), Universidad Latina de Costa Rica.

## Qué hace

- **Patrimonio en colones:** dólares y cripto en un solo número, también en USD si el usuario lo prefiere.
- **Portafolio:** registra compras y ventas, y calcula el costo promedio y la ganancia o pérdida. Incluye comisiones y el tipo de cambio de la fecha de cada compra.
- **Alertas:** "avísame si el dólar baja de ₡500" o "si Bitcoin sube de $100 000". El servidor las revisa cada minuto y la app muestra una notificación.
- **Gráficas:** historial por activo (24 h, 7 d, 30 d y 1 año) y distribución del portafolio.
- **Sin conexión:** muestra los últimos datos guardados y la hora en que se actualizaron.

## Arquitectura

```mermaid
flowchart LR
    App["App Android<br/>.NET MAUI"] -- "REST + JWT" --> Api["API<br/>ASP.NET Core"]
    Api --> Db[("SQL Server")]
    Api -- "cada 5 min (30 s en desarrollo)" --> CG["CoinGecko"]
```

| Proyecto | Qué es |
| --- | --- |
| [`src/FinDashFrontEnd`](src/FinDashFrontEnd) | App Android en .NET MAUI (MVVM). Guarda una copia local de los últimos datos (JSON en las preferencias del teléfono, `LocalCache`) para funcionar sin conexión. |
| [`src/FinDash.Api`](src/FinDash.Api) | API REST: endpoints, JWT, EF Core con SQL Server. `PriceService` trae los precios y `AlertWorker` revisa las alertas. |
| [`src/FinDash.Core`](src/FinDash.Core) | Lógica sin dependencias de web ni de MAUI: `PortfolioCalculator` y `AlertRuleEngine`. |
| [`tests/FinDash.Tests`](tests/FinDash.Tests) | 79 pruebas xUnit: cálculos, alertas, lectura de CoinGecko, montos que caben en la base y endpoints de la API. |

Tecnología: .NET 10 (LTS), Android 8.0 (API 26) o superior.

## Cómo correrlo

Requisitos: SDK de .NET 10, la carga de trabajo de .NET MAUI con Android, SQL Server LocalDB (viene con Visual Studio) y un emulador de Android.

1. Configure la llave de sesión, una sola vez por máquina:

   ```bash
   cd src/FinDash.Api
   dotnet user-secrets set "Jwt:Key" "una-frase-larga-de-al-menos-32-caracteres"
   ```

2. Levante la API desde la raíz del repositorio:

   ```bash
   dotnet run --project src/FinDash.Api --launch-profile http
   ```

   Queda en `http://localhost:5182` (Swagger en `/swagger`) y crea la base de datos sola.

3. Corra la app `FinDashFrontEnd` en el emulador. El emulador ve la API en `http://10.0.2.2:5182`.

4. En la app toque **Crear cuenta**.

Para correr las pruebas:

```bash
dotnet test tests/FinDash.Tests
```

Más detalles en [`src/README.md`](src/README.md), que incluye los mensajes de error más comunes.

## Documentación

| Documento | Contenido |
| --- | --- |
| [Manual de usuario](docs/manual-usuario.md) | Cómo usar cada pantalla de la app. |
| [Pruebas del sistema](docs/pruebas-sistema.md) | Pruebas automáticas y lista de escenarios M1–M9 para el emulador. |
| [Backend](docs/backend.md) | Cómo funciona la API, configuración y decisiones técnicas. |
| [Contratos de la API](docs/contratos-api.md) | Endpoints, formato de los datos y reglas de cálculo. |
| [Planificación](docs/planificacion.md) y [backlog](docs/backlog/README.md) | Sprints, historias de usuario y su estado final. |
| [Cómo trabajamos](CONTRIBUTING.md) | Ramas, commits, pull requests y definición de terminado. |

## Limitaciones conocidas

- **Tipo de cambio:** viene de CoinGecko (Tether en colones), no del BCCR. Es una referencia de mercado, no el tipo de cambio oficial, y compra y venta son el mismo valor. La gráfica del dólar solo muestra ayer y hoy.
- **Notificaciones:** la app avisa mientras está abierta o al abrirla. No hay notificaciones push con la app cerrada; eso quedó fuera del alcance.
- **Demostración:** la API corre en local (en una laptop con el emulador). La publicación en la nube no se hizo.

## Equipo

| Integrante | Área |
| --- | --- |
| Jorge | Arquitectura y backend |
| Ignacio | Integraciones y lógica financiera |
| David | Aplicación móvil |
