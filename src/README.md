# Código fuente de FinDash CR

| Proyecto | Qué es | Responsable principal |
| --- | --- | --- |
| [`FinDash.Api`](FinDash.Api) | API REST en ASP.NET Core: endpoints, JWT, EF Core con SQL Server, PriceService y AlertWorker. | Jorge |
| [`FinDash.Core`](FinDash.Core) | Librería sin dependencias de web ni de MAUI: modelos, interfaces, PortfolioCalculator y AlertRuleEngine. | Ignacio |
| [`FinDashFrontEnd`](FinDashFrontEnd) | App Android en .NET MAUI (MVVM): pantallas, navegación, cliente de la API, caché local sin conexión (`LocalCache`), notificaciones y gráficas. | David |

Las pruebas xUnit están en [`../tests/FinDash.Tests`](../tests/FinDash.Tests).

## Correr la app con la API local

Requisitos: SDK de .NET 10, la carga de trabajo de .NET MAUI con Android, y SQL Server LocalDB (viene con Visual Studio).
Los comandos se corren desde la raíz del repositorio.

**1. Llave JWT (una sola vez por máquina).** Sin ella la API usa una llave temporal que cambia en cada reinicio,
y la app pierde la sesión cada vez que se reinicia la API.

```bash
cd src/FinDash.Api
dotnet user-secrets set "Jwt:Key" "una-frase-larga-de-al-menos-32-caracteres"
```

**2. Levantar la API** (primero la API, después la app):

```bash
dotnet run --project src/FinDash.Api --launch-profile http
```

- Queda en `http://localhost:5182`. Para revisar que responde, abra `http://localhost:5182/swagger` en el navegador.
- Crea y actualiza sola la base `FinDashCR` en LocalDB al arrancar.
- Desde Visual Studio también se puede: clic derecho en la solución → *Configurar proyectos de inicio* →
  *Varios proyectos de inicio* → `FinDash.Api` y `FinDashFrontEnd` en *Iniciar*. No la levante de las dos formas
  a la vez: el puerto 5182 queda ocupado.

**3. Correr la app** en el emulador de Android (proyecto `FinDashFrontEnd`). El emulador ve la PC en
`http://10.0.2.2:5182`; la dirección está en [`FinDashFrontEnd/MauiProgram.cs`](FinDashFrontEnd/MauiProgram.cs).

**4. Primer uso.** La base no trae usuarios: toque **Crear cuenta**. Para pruebas usamos
`demo@findash.cr` / `Demo-2026` (la contraseña pide 8+ caracteres, mayúscula, minúscula, número y símbolo).
Después de iniciar sesión, la app recuerda la sesión al cerrarla y volverla a abrir.

| Mensaje en la app | Qué significa |
| --- | --- |
| *No se pudo conectar con el servidor* | La API no está corriendo o no responde en el puerto 5182. |
| *El servidor todavía no tiene precios* | La API acaba de arrancar y está trayendo los primeros precios de CoinGecko. Espere un minuto y recargue. |
| *Sesión vencida* | El token ya no sirve (por ejemplo, se reinició la API sin `Jwt:Key`). Inicie sesión otra vez; los datos se conservan. |

Más detalles del backend (fuentes de precios, migraciones, decisiones) en [`../docs/backend.md`](../docs/backend.md).

## Backlog

Cada cambio en este código corresponde a una historia de usuario (`US-xxx`) y se trabaja en la rama `feature/US-xxx`.

- **Backlog del proyecto** (épicas e historias): [`../docs/backlog`](../docs/backlog/README.md)
- **Planificación por sprint e integrante:** [`../docs/planificacion.md`](../docs/planificacion.md)
- **Issues en GitHub** (fuente de verdad y estado): https://github.com/ignaciojimenezsanchez418-ctrl/FinDash/issues
