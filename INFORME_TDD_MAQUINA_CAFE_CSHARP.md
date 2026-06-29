# Informe breve - Práctica TDD Máquina de Café en C#

## Introducción

La metodología Test Driven Development, conocida como TDD, consiste en escribir primero las pruebas que describen el comportamiento esperado del sistema. Después se implementa el código mínimo necesario para que esas pruebas pasen y, finalmente, se refactoriza para mejorar la estructura sin cambiar el comportamiento.

En esta práctica se construyó una máquina dispensadora de café utilizando TDD. Aunque la guía original muestra ejemplos en Java con JUnit, el proyecto fue implementado en C# con MSTest para poder ejecutarlo fácilmente en Visual Studio 2022.

## Historia de usuario

Como consumidor de café, deseo tomar un vaso de café para mitigar el sueño.

## Criterios de aceptación

- El usuario puede seleccionar entre tres tamaños de vaso: pequeño, mediano y grande.
- El usuario puede seleccionar la cantidad de azúcar.
- El sistema muestra un mensaje cuando no existen vasos, café o azúcar suficiente.
- Si todos los recursos están disponibles, la máquina entrega el café y muestra el mensaje `Felicitaciones`.

## Clases desarrolladas

### Vaso

La clase `Vaso` representa los vasos disponibles dentro de la máquina. Guarda la cantidad de vasos y el contenido de café necesario para ese tipo de vaso.

Métodos principales:

- `HasVasos(int cantidadDeVasos)`
- `GiveVasos(int cantidadDeVasos)`
- `GetCantidadVasos()`
- `GetContenido()`

### Cafetera

La clase `Cafetera` representa el depósito de café disponible en la máquina.

Métodos principales:

- `HasCafe(int cantidadCafe)`
- `GiveCafe(int cantidadCafe)`
- `GetCantidadCafe()`

### Azucarero

La clase `Azucarero` representa el depósito de azúcar disponible.

Métodos principales:

- `HasAzucar(int cantidadAzucar)`
- `GiveAzucar(int cantidadAzucar)`
- `GetCantidadAzucar()`

### MaquinaDeCafe

La clase `MaquinaDeCafe` coordina el proceso completo. Recibe el tipo de vaso solicitado, valida la existencia de vasos, café y azúcar, descuenta los recursos utilizados y devuelve el mensaje correspondiente.

Métodos principales:

- `GetTipoDeVaso(string tipoDeVaso)`
- `GetVasoDeCafe(Vaso? vaso, int cantidadDeVasos, int cantidadDeAzucar)`

## Pruebas realizadas

Se implementaron pruebas para comprobar:

- Si existen vasos suficientes.
- Si no existen vasos suficientes.
- Si se resta correctamente la cantidad de vasos.
- Si existe café suficiente.
- Si no existe café suficiente.
- Si se resta correctamente el café.
- Si existe azúcar suficiente.
- Si no existe azúcar suficiente.
- Si se resta correctamente el azúcar.
- Si la máquina devuelve el vaso pequeño, mediano o grande.
- Si la máquina devuelve los mensajes `No hay Vasos`, `No hay Cafe`, `No hay Azucar` y `Felicitaciones`.

## Flujo TDD aplicado

1. Se identificaron los casos de prueba de la guía.
2. Se escribieron pruebas unitarias usando MSTest.
3. Se crearon las clases mínimas necesarias para compilar.
4. Se implementó la lógica hasta que las pruebas pasaran.
5. Se refactorizó el código separando responsabilidades entre `Vaso`, `Cafetera`, `Azucarero` y `MaquinaDeCafe`.

## Conclusión

El proyecto cumple con los criterios de aceptación de la práctica. La solución permite simular una máquina de café que valida recursos disponibles, descuenta los elementos utilizados y devuelve mensajes claros según el resultado de la operación.
