# MiNegocio_CirjaliHrytsyshyn_Sofia
Codigo Para Proyecto de Clase, Nombre de la empresa del proyecto HealthyProducts

Aplicación de consola desarrollada en C# para gestionar las ventas de productos ecológicos, el cobro en caja, el historial de tickets y el informe de actividad de una sesión. Es la ampliación modular de la aplicación base de la UT2.

## Funcionalidades principales

- **Registrar una nueva venta:** datos del cliente, selección de producto principal, gestión de extras (añadir y quitar sin duplicados), modalidad de entrega (recogida en tienda o envío a domicilio con dirección obligatoria), cálculo de descuento y cobro con cálculo de cambio.
- **Consultar la caja registradora:** muestra el número de operaciones, la recaudación total, el importe medio y la venta más cara con su cliente.
- **Historial y consulta de tickets:** lista las ventas confirmadas en orden de registro y permite recuperar el ticket completo por número de operación.
- **Informe por producto y entrega:** tabla cruzada que cuenta las operaciones confirmadas según el producto principal y la modalidad de entrega, con totales por fila, columna y general.
- **Ficha de la última venta:** resumen rápido con los datos de la última operación registrada.

## Reglas de negocio

- **Descuento:** 15 % sobre el subtotal (producto + extras) cuando este es igual o superior a **20,00 €**.
- **Envío a domicilio:** suplemento de **3,00 €** y dirección de entrega obligatoria.
- **Cobro:** si el importe entregado es inferior al total, se solicita de nuevo el importe completo hasta que sea suficiente.
- **Registro:** las ventas solo se guardan en las estructuras de la sesión una vez confirmado el cobro.


Desde la carpeta raíz del repositorio, ejecuta:

dotnet run

