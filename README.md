# POSIxoraSoft Versión 0.0.4
Sistema POS para parqueadero inicialmente hecho .Net 4.8 y Windows Forms.  

El objetivo principal de este proyecto es ofrecer un sistema POS que ayude a las parqueaderos de Colombia al menos que posea 10 puestos.

Desarrollar e implementar un sistema de Punto de Venta (POS) de escritorio en .NET Framework 4.8 y Windows Forms, diseñado para optimizar, agilizar y automatizar la gestión operativa, tarifaria y administrativa de parqueaderos en Colombia con una capacidad de al menos 10 puestos. El sistema busca resolver la problemática de control manual en patios de estacionamiento, liquidación de tiempos y tarifas, cobro de servicios adicionales (custodia de cascos y venta de artículos), administración de convenios/mensualidades, cuadres de caja y copias de seguridad de datos, minimizando pérdidas económicas, demoras en el servicio y garantizando un control integral del negocio.

## Alcance, funciones y tareas pendientes
- Debe permitir registrar otras ventas como por ejemplo registro de cascos y artículos.
- Debe Permitir visualizar un patio de parqueadero y registrar la entrada y salida de vehículos.
- Debe permitir imprimir en impresoras relacionados a un sistema POS.
- Debe poder ser ejecutado en un .exe o instalador sencillo de entender.
- Debe permitir la configuración del sistema POS. Modificar el logo, nombre del negocio, dirección, teléfono, correo electrónico y otros datos, horario y tarifas.
- Debe permitir manejo de roles
- Debe permitir registro de clientes o mensualidades.
- Debe permitir anular ventas.
- Debe permitir realizar reportes de ventas detallada, resumen y generar PDF.
- Debe permitir realizar copias de seguridad de la base de datos.
- Debe permitir restaurar copias de seguridad de la base de datos.
- Debe permitir conectarse a una base de datos SQL local.
- Debe permitir registrar ventas por medio de código de barras.
- Debe permitir visualizar la información de los clientes y sus ventas por medio de un grafico.
- Debe permitir registrar egresos y gastos del negocio.
- Crear un documento de ayuda para el usuario final. Manual de usuario.
- Crear un documento de ayuda para el desarrollador. Manual tecnico.
- Crear un documento de levantamiento de requerimientos y diseño del sistema. Documento de requerimientos y diseño.

## Alcance opcional por ahora
- Permitir realizar pagos en linea (v2).
- Permitir analisis de datos de ventas con los criterios contables (v2).
- Funcionar con el sistema NFC con tarjetas (v2).
- Registro de ventas por medio de código QR (v2).
- Registrar la información en un sistema en la nube (v3).
- Permitir que el admin pueda manejar las diferente pantallas del sistema POS (v2).
- Corrección de errores y mejoras en la interfaz de usuario (v2).

#Estructura

## Evolución
En caso de exito evolucionarlo .net 3.0 para pasarlos a multiplataformas y no solo quedarse en Windows pero además. Debería permitir instalarse en Otras plataformas diferentes a windows como mac y las principales distribuciones de linux y tratar de mejorarlo para que funcione en negocios tipicos de Colombia.

git branch -M main
git remote add origin git@github.com:newJosele2026/SistemaPOS.git
git push -u origin main