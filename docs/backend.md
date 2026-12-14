# FinDash CR · Backend

API REST de FinDash (ASP.NET Core, .NET 10) que cumple `docs/contratos-api.md`.

```
src/FinDash.Core     Modelos, interfaces, PortfolioCalculator y AlertRuleEngine (sin web ni MAUI)
src/FinDash.Api      Controllers, EF Core, JWT, integraciones, PriceService y AlertWorker
tests/FinDash.Tests  xUnit: lógica, lectura de CoinGecko y endpoints
```

## Correrlo

```bash
dotnet test tests/FinDash.Tests
```

```bash
dotnet run --project src/FinDash.Api
```

- La API queda en `http://localhost:5182`; desde el emulador de Android es `http://10.0.2.2:5182`.
- Swagger: `http://localhost:5182/swagger`.
- Usa SQL Server: en local, la base `FinDashCR` en LocalDB (`(localdb)\MSSQLLocalDB`), que la
  API crea y actualiza sola al arrancar. Solo las pruebas usan SQLite (`Database:Provider = Sqlite`).
- Sin configurar nada, usa precios **reales** de la API pública de CoinGecko y el tipo de cambio
  de CoinGecko (Tether en colones), y una llave JWT temporal.
- No uses `dotnet build FinDash.slnx` en Linux o macOS sin la carga de trabajo de MAUI: la
  solución incluye la app. El CI compila solo el backend.

## Llaves (nunca en el repositorio)

```bash
cd src/FinDash.Api
dotnet user-secrets set "Jwt:Key" "una-frase-larga-de-al-menos-32-caracteres"
dotnet user-secrets set "CoinGecko:ApiKey" "CG-..."
```

En otro servidor van como variables de entorno: `Jwt__Key` y `CoinGecko__ApiKey`.
Fuera de Development la API no arranca sin `Jwt:Key`.

`Providers:Mode` decide las fuentes:
- `Real` (por defecto): CoinGecko, con o sin llave, para las cripto y para el tipo de cambio.
- `Fake`: siempre las falsas, para pruebas, CI y el plan B de la demo.

## Migraciones

La API aplica las migraciones al arrancar. Si se cambia una entidad:

```bash
dotnet tool restore
dotnet ef migrations add NombreDelCambio --project src/FinDash.Api --output-dir Data/Migrations
```

El CI falla si alguien cambia el modelo y olvida la migración.

## Cómo funciona

- **PriceService** pide todas las cripto del catálogo en UNA llamada a CoinGecko cada 5 min
  (`Prices:CryptoRefreshSeconds`; en desarrollo cada 30 s, ver abajo) y
  el tipo de cambio cada hora (también de CoinGecko). Guarda cada ciclo en `PriceSnapshots` y en una caché en
  memoria compartida por todos los usuarios. `/api/market/snapshot` lee esa caché y nunca llama
  a CoinGecko (RNF-02).
- **CallBudget** no deja pasar de 25 llamadas por minuto a CoinGecko. Ante un 429 espera lo que
  pida la API y mientras tanto se sirve la caché.
- **Gráficas:** `/api/market/history` pide el historial a la fuente al abrir la gráfica y lo guarda
  en memoria (10 min para 24h, 1 h para el resto).
- **AlertWorker** evalúa cada minuto todas las alertas con `AlertRuleEngine`.
  - Dispara al cruzar el umbral (usa `LastPrice`).
  - Queda `Triggered` sin repetir hasta que el precio vuelve al otro lado (`Rearmed`).
  - Respeta un cooldown de 60 min (`Alerts:CooldownMinutes`).
- **Costo promedio:**
  - Las transacciones se procesan por fecha, no por orden de registro.
  - Una venta no cambia el promedio y deja ganancia realizada (`realizedPnlCrc` en el resumen).
  - Una venta que deja saldo negativo en su fecha, aunque sea con fecha anterior a la compra,
    responde 422.

## Decisiones tomadas

- **Tipo de cambio desde CoinGecko, no desde el BCCR:** todas las consultas externas van a
  CoinGecko. Como CoinGecko no cotiza el dólar, se usa Tether (USDT ≈ 1 USD) en colones,
  corregido por su precio en dólares. Da un solo valor (compra = venta) y no es el tipo de cambio
  oficial del BCCR. Hoy la gráfica del dólar muestra solo ayer y hoy.
- **CoinGecko cada 5 min**, no cada 30–60 s (D2): además del límite por minuto, el plan Demo
  tiene un tope mensual de llamadas. En desarrollo (la demo, sin llave) `appsettings.Development.json`
  lo baja a 30 s: la API pública sin llave no tiene tope mensual y son solo 2 llamadas por minuto.
  Así el ajuste "Actualizar precios cada 30 s / 1 min / 5 min" de la app se nota. Si se usa una
  llave del plan Demo, conviene volver a 300.
- **Transacciones en USD:** si la app manda `fxRate` > 0, se guarda ese. Si manda 0, el servidor
  pone el tipo de cambio guardado de esa fecha. La app manda el tipo de cambio actual solo cuando
  la fecha es hoy; con fecha pasada manda 0.
- **Alertas creadas con la condición ya cumplida** avisan una vez en la siguiente evaluación.
  Editar el activo, la condición, el umbral o la moneda la deja como nueva. Editar no la enciende
  si estaba apagada.

- **Base de datos:** SQL Server (D14). Las pruebas y el CI usan SQLite para no depender de un
  servidor.
- **Sin publicación en la nube:** US-604 se descartó. Para la demostración la API corre en local y
  el emulador la ve en `http://10.0.2.2:5182`.
- **Sin notificaciones push:** el servidor evalúa las alertas siempre, pero la app solo notifica
  mientras está abierta o al abrirla (US-405 quedó fuera del alcance).
