# Hotel Brisas del Este - Sistema de Reservas (`frmReservas`)

## Datos del Estudiante
* **Nombre:** luis miguel peralta sanchez
* **Matrícula:** 2024-1259

## Descripción
Aplicación de escritorio desarrollada en C# Windows Forms (`frmReservas`) para calcular el costo de reservas de habitaciones (numeradas del `101` al `120`) en el **Hotel Brisas del Este**. Incluye validaciones con `ErrorProvider`, alertas mediante `MessageBox`, cálculo de descuento por estadía, ITBIS del `18%`, y seguimiento mediante contador de reservas y acumulador de ingresos.

## Datos de Entrada y Reglas de Validación
* **Huésped (`txtHuesped`):** No puede estar vacío ni contener números o símbolos.
* **Teléfono (`txtTelefono`):** Debe contener `10` dígitos (se permiten guiones).
* **Habitación (`txtHabitacion`):** Número entero entre `101` y `120`.
* **Tipo de habitación (`cboTipo`):** Debe tener una opción seleccionada:
  * **Sencilla:** `RD$ 2,000.00` por noche
  * **Doble:** `RD$ 3,200.00` por noche
  * **Suite:** `RD$ 5,500.00` por noche
* **Noches (`txtNoches`):** Número entero entre `1` y `30`.

## Proceso de Cálculo y Eventos
1. **Validación:** Al pulsar **Registrar**, se validan los campos con `ErrorProvider`. Si hay campos inválidos, se muestra un `MessageBox` de error (`Hay campos inválidos. Revise los indicadores de error.`).
2. **Confirmación por estadía larga:** Si las noches son mayores a `15`, se solicita confirmación de gerencia mediante un `MessageBox` de advertencia.
3. **Cálculo:**
   * `Importe = Tarifa * Noches` (con `10%` de descuento desde `5` noches).
   * `ITBIS = Importe * 0.18`.
   * `Total = Importe + ITBIS`.
4. **Acumuladores y controles:** Incrementa el contador de reservas, suma el total al acumulador de ingresos, desactiva el botón **Registrar** y muestra la información de la reserva.
5. **Nueva Reserva y Salir:**
   * **Nueva Reserva:** Limpia los campos de entrada y resultados, reactiva **Registrar** y conserva el contador y los ingresos acumulados.
   * **Salir:** Solicita confirmación (`¿Desea confirmar la reserva y salir?` - Sí/No) antes de cerrar.

## Salida y Caso de Prueba
* **Reserva 1:** Habitación `101`, tipo `Sencilla`, `2` noches -> Total `RD$ 4,720.00` (`Reservas: 1`, `Ingresos: RD$ 4,720.00`).
* **Reserva 2:** Huésped `maria santos`, teléfono `809-555-0100`, habitación `105`, tipo `Doble`, `5` noches -> Importe `RD$ 14,400.00`, ITBIS `RD$ 2,592.00`, Total `RD$ 16,992.00`.
* **Resultado acumulado:** `2` reservas e ingresos totales de **`RD$ 21,712.00`**.

## Capturas de Pantalla
* ![Reserva 1 - Habitación 101](capturas/reserva_101.png)
* ![Reserva 2 y acumulado](capturas/reserva_105_acumulado.png)
* ![Validación con ErrorProvider y MessageBox](capturas/validacion_error.png)
* ![Confirmación al salir](capturas/confirmacion_salir.png)
