# Control de Inventario de TecnoPunto

Actividad práctica de **Programación Básica** sobre clases, objetos y propiedades en C#.

## Datos del autor
* **Nombre:** Kendy Manuel Bonilla
* **Matrícula:** 2026-0068
* **Asignatura:** Programación Básica
* **Profesor:** Gamalier Reyes del Carmen

## Descripción del programa
Aplicación de consola desarrollada en C# para gestionar el registro de productos de la tienda **TecnoPunto**. Modela la entidad `Producto` aplicando encapsulamiento mediante propiedades con validaciones en los bloques `set`, evitando datos inválidos (como nombres vacíos, precios negativos o cantidades negativas) y permitiendo calcular automáticamente el valor total en existencia de cada producto.

## Datos de entrada
Por cada producto (mínimo 3), el usuario ingresa por teclado:
* **Código:** identificador del producto (`string`).
* **Nombre:** nombre descriptivo del producto (`string`, no puede estar vacío).
* **Precio:** precio unitario (`decimal`, debe ser mayor que `0`).
* **Cantidad:** unidades en existencia (`int`, no puede ser negativa).

## Datos que procesa
* Validación de formato numérico para precio y cantidad (`TryParse`).
* Validación de reglas de negocio en la clase `Producto`:
  * `Codigo`: no vacío.
  * `Nombre`: no vacío.
  * `Precio`: mayor que `0`.
  * `Cantidad`: mayor o igual que `0`.
* Cálculo automático de la propiedad de solo lectura: `ValorTotal = Precio * Cantidad`.
* Manejo de excepciones (`try / catch`) para mostrar mensajes claros sin que el programa se cierre inesperadamente.

## Datos de salida
* Mensajes de confirmación cuando un producto se registra correctamente.
* Mensajes claros de error cuando se introduce un dato inválido.
* Resumen final en consola mostrando por cada producto válido: código, nombre, precio, cantidad y valor total en existencia.

## Estructura del repositorio
* `Producto.cs`: definición de la clase `Producto`, campos privados, propiedades con validación, constructor y método `MostrarInfo()`.
* `Program.cs`: método `Main`, lectura de datos por teclado para 3 productos sin arreglos ni colecciones, manejo de errores y visualización del resumen.
* `README.md`: documentación del proyecto y capturas de ejecución

<img width="1920" height="1080" alt="Screenshot 2026-12-19 182833" src="https://github.com/user-attachments/assets/049f7e65-6348-401b-9d51-04826c693261" />

<img width="1920" height="1080" alt="Screenshot 2026-12-19 182956" src="https://github.com/user-attachments/assets/9089d368-138b-46e0-9d70-effea6871bd2" />



