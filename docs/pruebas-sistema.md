# FinDash CR · Pruebas del sistema

Plan de pruebas de la sección 15 del documento del proyecto (US-602) en cuatro niveles: unitarias, integración de la API, escenarios manuales en el emulador y una prueba de sistema completa antes de la entrega.

## 1. Pruebas automáticas

Corren en el CI (`.github/workflows/ci.yml`) en cada push y pull request. Para correrlas en local:

```bash
dotnet test tests/FinDash.Tests
```

Resultado en `main` el 7 dic 2026: **71 pruebas, 0 fallas.**

Resultado en `main` el 14 dic 2026, después de integrar US-602: **79 pruebas, 0 fallas.**

| Archivo | Qué cubre |
| --- | --- |
| `PortfolioCalculatorTests` | Los 9 casos de US-303: compra simple, compras múltiples, venta parcial, venta total, venta excedida, comisiones, precio cero, portafolio vacío y conversión CRC/USD. Además: compra después de venta, orden por fecha, venta con fecha anterior a la compra y ahorro en dólares. Desde US-602: cantidad, precio y comisión deben caber en `decimal(18,8)` (máximo 8 decimales y 10 cifras enteras). |
| `AlertRuleEngineTests` | Los casos de US-402: cruce hacia arriba y hacia abajo, precio que se queda arriba (no repite), cooldown, alerta apagada y rearme. |
| `ProviderParsingTests` | Lectura de respuestas guardadas de CoinGecko (precios, historial y tipo de cambio), sin red. Límite de llamadas por minuto. |
| `CoinGeckoResilienceTests` | Reintentos ante 429 y 5xx, y un 404 que no se reintenta. |
| `PasswordPolicyTests` | Reglas de la contraseña. |
| `ApiTests` | Integración de la API con `WebApplicationFactory`: registro e inicio de sesión, 401 sin token, venta excedida rechazada (M3), cada usuario ve solo sus datos (M8) y alerta que avisa una sola vez (M4). Desde US-602: una cantidad que no cabe en la base responde 400 y no se guarda. |
| `ReviewFindingsTests` | Orden de fechas guardadas y alertas en USD sin tipo de cambio. |

La app MAUI no tiene pruebas automáticas y el CI no la compila, porque necesita la carga de trabajo de Android. Por eso los escenarios de la sección 2 se prueban a mano.

## 2. Escenarios manuales en el emulador

**Preparación:**
- La API corre en local, como indica el [README](../README.md).
- La app está instalada en un emulador Android con API 34 o superior, y en uno con API 26 para RNF-04.
- Se usa una cuenta de prueba con al menos una compra de dólares y una de Bitcoin.
- En compilación Debug, Ajustes trae **Simular sin conexión** y **Simular notificaciones negadas**. Sirven de apoyo, pero M1 y M6 deben probarse también de verdad.

Marque cada fila con ✅ o ❌. Si falla, anote qué pasó y abra un issue.

| # | Escenario | Pasos | Resultado esperado | Resultado | Probado por y fecha |
| --- | --- | --- | --- | --- | --- |
| M1 | Sin conexión | Usar la app con internet. Activar el modo avión y abrirla de nuevo. | Se ven los últimos datos, con un aviso amarillo "Sin conexión" y la hora de la última actualización. Al quitar el modo avión, los datos se actualizan. | | |
| M2 | Límite de CoinGecko | Refrescar muchas veces seguidas desde dos emuladores. Revisar los logs de la API. | La API no pasa de 25 llamadas por minuto a CoinGecko; los logs muestran el conteo. Ante un 429 se sirven los precios de la caché. | | |
| M3 | Venta excedida | Registrar una venta mayor a la cantidad que se tiene. | El formulario muestra cuánto hay disponible y no deja guardar. Si la venta llega a la API, responde 422 con "No se puede vender más de lo que se tiene." | | |
| M4 | Alerta que avisa una vez | Crear "Dólar · Baja de" con un monto apenas arriba del tipo de cambio actual. Esperar 2–3 minutos con la app abierta. | Llega **una sola** notificación, no una por refresco. La alerta aparece en "Disparadas". | | |
| M5 | Alerta con la app cerrada | Crear una alerta que se vaya a cumplir. Cerrar la app y esperar 2 minutos. Abrirla. | Al abrirla llega la notificación y la alerta aparece en "Disparadas". Tocar la notificación abre el detalle del activo. | | |
| M6 | Permiso de notificaciones negado | Negar el permiso de notificaciones (o quitarlo en los ajustes de Android) y abrir Alertas. | Aparece "Las notificaciones están desactivadas" con el botón **Abrir ajustes del sistema**, que lleva a los ajustes de la app. | | |
| M7 | Moneda base en USD | En Ajustes elegir **Dólares ($)**. Revisar Inicio, Portafolio y una gráfica de cripto. | Patrimonio, portafolio y gráficas se muestran en dólares. La gráfica del dólar sigue en colones. | | |
| M8 | Dos usuarios | Iniciar sesión con la cuenta A y registrar datos. Cerrar sesión y entrar con la cuenta B. | B no ve el portafolio, los movimientos ni las alertas de A. | | |
| M9 | Rotar la pantalla | Girar el emulador en Inicio y en el detalle de un activo con la gráfica abierta. | No se pierden datos, no se duplican las listas y la gráfica se vuelve a dibujar. | | |

## 3. Requisitos no funcionales

| Requisito | Cómo se verifica | Resultado |
| --- | --- | --- |
| RNF-01 · La UI no se congela | Probar con red lenta en el emulador (Extended controls → Cellular → Network type: EDGE). | |
| RNF-03 · Funciona sin conexión | Escenario M1. | |
| RNF-04 · Android 8.0 (API 26) o superior | Instalar y abrir la app en un emulador con API 26. | |
| RNF-05 · Llaves fuera del repositorio | Revisar que `appsettings.json` no tenga llaves y que `Jwt:Key` y `CoinGecko:ApiKey` estén en user-secrets. | |
| RNF-06 · Contraseñas con hash y JWT | Automático: `ApiTests` (401 sin token). | ✅ |
| RNF-07 · Arranque en frío menor a 3 s | Cerrar la app por completo y medir hasta que se ve Inicio. | |
| RNF-08 · Pruebas y API documentada | Automático en el CI; Swagger en `http://localhost:5182/swagger`. | ✅ |
| RNF-09 · Español, modo claro y oscuro | Recorrer todas las pantallas con Apariencia en Claro y en Oscuro. | |

## 4. Prueba de sistema completa

Antes de la entrega, recorrer el flujo principal de punta a punta con una cuenta nueva:

1. Crear cuenta e iniciar sesión.
2. Seguir el dólar y Bitcoin desde **+ Agregar**.
3. Registrar una compra de dólares en colones y una de Bitcoin en USD con fecha pasada.
4. Revisar Inicio y Portafolio: patrimonio, costo promedio, ganancia o pérdida y dona de distribución.
5. Registrar una venta parcial de Bitcoin.
6. Crear una alerta que se cumpla y esperar la notificación (M4).
7. Ver la gráfica de un activo en 24h, 7d, 30d y 1a.
8. Cambiar la moneda principal y el tema en Ajustes.
9. Cerrar sesión, volver a entrar y comprobar que los datos siguen ahí.

| Fecha | Probado por | Resultado | Errores encontrados (issues) |
| --- | --- | --- | --- |
| | | | |
