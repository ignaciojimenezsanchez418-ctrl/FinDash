# FinDash CR · Manual de usuario

FinDash CR muestra en colones cuánto valen sus dólares y criptomonedas, cuánto ha ganado o perdido, y le avisa cuando un precio cruza el monto que usted definió.

La app no se conecta a bancos ni a exchanges. Usted registra sus compras y ventas, y la app calcula el resto con precios de mercado.

## Contenido

1. [Crear cuenta e iniciar sesión](#1-crear-cuenta-e-iniciar-sesión)
2. [Inicio](#2-inicio)
3. [Agregar activos a seguir](#3-agregar-activos-a-seguir)
4. [Detalle de un activo](#4-detalle-de-un-activo)
5. [Registrar una compra o una venta](#5-registrar-una-compra-o-una-venta)
6. [Portafolio](#6-portafolio)
7. [Alertas](#7-alertas)
8. [Ajustes](#8-ajustes)
9. [Sin conexión](#9-sin-conexión)
10. [Preguntas frecuentes](#10-preguntas-frecuentes)

La app tiene cuatro pestañas en la parte de abajo: **Inicio**, **Portafolio**, **Alertas** y **Ajustes**.

## 1. Crear cuenta e iniciar sesión

La primera vez toque **Crear cuenta** y escriba:

- **Correo.**
- **Contraseña:** al menos 8 caracteres, con una mayúscula, una minúscula, un número y un símbolo. Por ejemplo: `Ahorro-2026`.
- **Repetir contraseña.**

Su portafolio y sus alertas quedan guardados en la cuenta, no solo en el teléfono.

Las siguientes veces escriba su correo y contraseña y toque **Entrar**. La app recuerda la sesión aunque la cierre. Para salir, use **Cerrar sesión** en Ajustes.

## 2. Inicio

Responde de un vistazo la pregunta principal: cuánto tiene en total.

- **Patrimonio total:** la suma de todo lo que tiene, en su moneda principal (colones por defecto). Debajo aparece el equivalente en la otra moneda y cuánto cambió hoy.
- **Dólar:** el tipo de cambio de compra y de venta, con su variación. Tóquelo para ver la gráfica del dólar.
- **Mis activos:** los activos que sigue. De cada uno se ve el precio actual o, si tiene compras registradas, cuánto vale su posición, junto con su variación en 24 horas: en verde ▲ si subió y en rojo ▼ si bajó.
- **Campana** (arriba a la derecha): abre las alertas.

Los precios se actualizan solos mientras la pantalla está abierta, con el intervalo elegido en Ajustes. Para actualizarlos en el momento, deslice la pantalla hacia abajo.

Abajo de la lista, **"Actualizado hace…"** indica hace cuánto el servidor trajo los precios. El texto avanza solo mientras la pantalla está abierta.

Cuando llegan precios nuevos, la fila de cada activo se ilumina un instante en verde si el precio subió o en rojo si bajó, y el patrimonio total cuenta hasta el valor nuevo. Si hay alertas disparadas, la campana se sacude.

## 3. Agregar activos a seguir

En Inicio toque **+ Agregar**:

1. Busque por nombre o símbolo, por ejemplo `bit` o `ETH`.
2. Toque **Seguir** en el activo que quiere ver en Inicio. El botón cambia a **Siguiendo**.
3. Para dejar de seguirlo, toque **Siguiendo**.

Al registrar una compra, el activo se agrega solo a la lista.

## 4. Detalle de un activo

Toque cualquier activo en Inicio o en Portafolio para ver:

- **Precio actual** en su moneda principal y en la otra moneda, con la variación de 24 horas.
- **Gráfica histórica:** elija **24h**, **7d**, **30d** o **1a** (un año). Debajo aparecen el máximo, el mínimo y la variación del periodo.
- **Su posición**, si tiene compras de ese activo: cantidad, costo promedio, valor actual y ganancia o pérdida.
- **Seguir / Siguiendo:** agrega el activo a Inicio o lo quita.
- **Crear alerta** y **Registrar compra:** atajos que abren el formulario con este activo ya elegido.

## 5. Registrar una compra o una venta

Desde Portafolio (botón **+**) o desde el detalle de un activo (**Registrar compra**):

1. Elija **Compra** o **Venta**.
2. Elija el **Activo**.
3. Escriba la **Cantidad**, por ejemplo `0,015` de Bitcoin o `500` dólares.
4. Revise el **Precio por unidad**. La app pone el precio de hoy; cámbielo por el que usted pagó.
5. Elija la moneda del precio, **USD** o **CRC**. Los dólares siempre se compran y venden en colones.
6. Escriba la **Comisión (opcional)**, en la misma moneda del precio.
7. Elija la **Fecha**. No puede ser futura.
8. Revise el **Total** y toque **Guardar compra** o **Guardar venta**.

Puede escribir los decimales con coma o con punto: `1234,5` y `1234.5` valen lo mismo.

La cantidad, el precio y la comisión aceptan como máximo **8 decimales** (por ejemplo `0,00000001` de Bitcoin) y **10 cifras enteras**. La app revisa la cantidad mientras escribe; el precio y la comisión los revisa el servidor al guardar y, si no cumplen, muestra el motivo.

Al guardar aparece una palomita verde de confirmación y el formulario se cierra.

**Ventas:** la app muestra cuánto tiene disponible y no deja vender más de eso. Tampoco acepta una venta con fecha anterior a la compra que la respalda.

**Compras pasadas en dólares:** si la fecha no es hoy, la app usa el tipo de cambio guardado de esa fecha para calcular cuánto le costó en colones.

## 6. Portafolio

- **Valor actual:** cuánto vale hoy todo lo que tiene.
- **Invertido:** cuánto pagó por lo que todavía tiene, con comisiones.
- **Ganancia o pérdida:** la diferencia entre los dos, en monto y en porcentaje.
- **Distribución:** una gráfica de dona con qué parte de su patrimonio está en cada activo.
- **Posiciones:** cada activo con su valor y su ganancia o pérdida desde la compra.
- **Movimientos:** todas sus compras y ventas, de la más reciente a la más vieja.

### Cómo se calcula la ganancia

- **Costo promedio:** cada compra recalcula el promedio, incluyendo la comisión. Una venta no lo cambia.
- **Dólares:** la ganancia en colones refleja el cambio del tipo de cambio. Si compró $1 000 a ₡510 y hoy el dólar está a ₡520, ganó ₡10 000.
- **Cripto pagada en dólares:** el costo en colones usa el tipo de cambio del día de la compra; el valor actual, el de hoy.

## 7. Alertas

La pestaña **Alertas** tiene dos listas:

- **Mis alertas:** cada alerta con su condición y el precio de hoy. Con el interruptor la enciende o la apaga sin borrarla.
- **Disparadas:** las alertas que ya avisaron, con la hora y el precio en ese momento. Toque una para ver el activo.

### Crear una alerta

Toque **+** en Alertas, o **Crear alerta** en el detalle de un activo:

1. Elija el **Activo**.
2. En **Avisar cuando el precio**, elija **Sube de** o **Baja de**.
3. Escriba el **Monto** y elija la moneda. Las alertas del dólar van en colones; las de cripto, en USD o CRC.
4. Toque **Guardar alerta**. Aparece una palomita verde de confirmación.

Ejemplo: "Dólar · Baja de · ₡500" avisa cuando el tipo de cambio de compra llegue a ₡500 o menos.

Para cambiar o borrar una alerta, tóquela en la lista. Ahí están **Guardar alerta** y **Eliminar alerta**.

### Cómo avisa

- El servidor revisa las alertas cada minuto, aunque la app esté cerrada.
- Cada alerta avisa **una sola vez** al cruzar el monto. Vuelve a activarse cuando el precio regresa al otro lado, y no avisa de nuevo antes de una hora.
- El aviso es una notificación en el teléfono. Llega mientras la app está abierta o en cuanto la abre, si la alerta se disparó con la app cerrada.
- Al tocar la notificación se abre el detalle del activo.

**Si no le llegan notificaciones:** en Android 13 o superior la app pide permiso la primera vez. Si lo negó, la pestaña Alertas lo indica con un aviso. Toque **Abrir ajustes del sistema** y active las notificaciones de FinDash CR.

## 8. Ajustes

- **Moneda principal:** Colones (₡) o Dólares ($). Cambia cómo se muestran el patrimonio, el portafolio y las gráficas.
- **Actualizar precios cada:** 30 s, 1 min o 5 min.
- **Apariencia:** Sistema (igual que el teléfono), Claro u Oscuro.
- **Reducir animaciones:** quita el fondo animado, los saltos de los botones, los destellos y la vibración al tocar. Sirve si el movimiento en pantalla le molesta o para ahorrar batería.
- **Cuenta:** el correo de la sesión.
- **Cerrar sesión.**

## 9. Sin conexión

Sin internet, la app muestra los últimos datos que guardó y un aviso amarillo con la hora de la última actualización, por ejemplo: "Sin conexión · datos de hace 12 min".

Mientras no haya conexión no se pueden registrar compras, ventas ni alertas. Al volver el internet, los datos se actualizan solos.

## 10. Preguntas frecuentes

**¿Por qué compra y venta del dólar muestran el mismo valor?**
El tipo de cambio viene de CoinGecko, que da un solo precio de mercado. Es una referencia y no el tipo de cambio oficial del BCCR.

**¿Por qué la gráfica del dólar tiene tan pocos puntos?**
La fuente solo da el valor de hoy y el de ayer.

**¿Qué es el fondo que se mueve?**
Es decorativo: una red de puntos que se mueve sola y lanza una onda al abrir la pantalla, al llegar precios nuevos y al deslizar para actualizar. En Windows además sigue al mouse y hace una onda con cada clic. No cambia ningún dato. Se apaga con **Reducir animaciones** en Ajustes.

**¿La app tiene acceso a mi banco o a mi exchange?**
No. Solo conoce lo que usted registra.

**Dice "El servidor todavía no tiene precios".**
El servidor acaba de arrancar y está trayendo los primeros precios. Espere un minuto y deslice hacia abajo para actualizar.

**Dice "Sesión vencida".**
Inicie sesión otra vez. Sus datos se conservan.
