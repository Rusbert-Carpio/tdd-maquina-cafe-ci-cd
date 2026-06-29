# Máquina de Café TDD - C# / Visual Studio

Este proyecto implementa la práctica de **Test Driven Development (TDD)** de la máquina dispensadora de café usando **C#**, **.NET 8** y **MSTest**.

La guía original muestra la práctica con Java y JUnit, pero esta versión mantiene la misma idea, las mismas clases principales y los mismos casos de prueba, adaptados para ejecutarse cómodamente en Visual Studio 2022.

## Objetivo de la práctica

Construir una máquina dispensadora de café aplicando TDD.

La máquina permite:

1. Seleccionar el tamaño del vaso.
2. Seleccionar la cantidad de azúcar.
3. Recoger el vaso.
4. Mostrar un mensaje si no hay vasos, café o azúcar suficiente.

## Estructura del proyecto

```text
MaquinaCafeTDD_CSharp
│
├── MaquinaCafeTDD_CSharp.sln
│
├── src
│   ├── MaquinaCafe.Core
│   │   ├── Vaso.cs
│   │   ├── Cafetera.cs
│   │   ├── Azucarero.cs
│   │   └── MaquinaDeCafe.cs
│   │
│   └── MaquinaCafe.App
│       └── Program.cs
│
└── tests
    └── MaquinaCafe.Tests
        ├── TestVaso.cs
        ├── TestCafetera.cs
        ├── TestAzucarero.cs
        └── TestMaquinaDeCafe.cs
```

## Cómo abrirlo en Visual Studio 2022

1. Descomprime el archivo `.zip`.
2. Entra a la carpeta `MaquinaCafeTDD_CSharp`.
3. Abre el archivo:

```text
MaquinaCafeTDD_CSharp.sln
```

4. Espera a que Visual Studio restaure los paquetes NuGet.
5. Ve al menú:

```text
Test > Test Explorer
```

6. Presiona:

```text
Run All Tests
```

El resultado esperado es que todas las pruebas pasen en verde.

## Cómo ejecutar desde terminal

Desde la carpeta raíz del proyecto:

```bash
dotnet test
```

Para ejecutar la aplicación de consola:

```bash
dotnet run --project src/MaquinaCafe.App
```

## Clases principales

### Vaso

Administra la cantidad de vasos disponibles y el contenido de café que requiere cada vaso.

### Cafetera

Administra la cantidad de café disponible.

### Azucarero

Administra la cantidad de azúcar disponible.

### MaquinaDeCafe

Coordina el proceso completo: valida si hay vaso, café y azúcar, descuenta los recursos y devuelve el mensaje correspondiente.

## Mensajes implementados

```text
No hay Vasos
No hay Cafe
No hay Azucar
Felicitaciones
```

## Nota importante

La guía original usa Java/JUnit, pero esta versión está adaptada a C# porque Visual Studio 2022 trabaja mucho mejor con proyectos C# que con Java.

---

## CI/CD con GitHub Actions

Este repositorio incluye un workflow de GitHub Actions en:

```text
.github/workflows/ci-pipeline.yml
```

El pipeline se ejecuta automáticamente en eventos de `push` y `pull_request`. Sus pasos principales son:

1. Clonar el repositorio.
2. Configurar .NET 8.
3. Restaurar dependencias.
4. Compilar la solución.
5. Ejecutar las pruebas unitarias TDD.
6. Publicar un artefacto de prueba cuando el cambio llega a la rama `main`.

Para verificarlo en GitHub:

```text
Repositorio > Actions > CI Pipeline
```
