# Asignación: CI/CD con GitHub Actions para proyecto TDD

## Proyecto utilizado

Se utilizó el proyecto **Máquina de Café TDD - C#**, desarrollado con **.NET 8** y **MSTest**. Este proyecto implementa una máquina dispensadora de café aplicando la metodología Test Driven Development.

El sistema permite seleccionar un tamaño de vaso, indicar la cantidad de azúcar y recibir un mensaje según el resultado de la operación. También valida si no hay vasos, café o azúcar suficiente.

## Ramas utilizadas

Para aplicar control de versiones se utilizaron las siguientes ramas:

- `main`: rama principal del proyecto.
- `develop`: rama de desarrollo.
- `feature/ci-pipeline`: rama creada para agregar el workflow de GitHub Actions.

## Workflow configurado

Se creó el archivo:

```text
.github/workflows/ci-pipeline.yml
```

El pipeline se ejecuta automáticamente cuando ocurre un `push` o un `pull_request` hacia las ramas principales del proyecto.

## Pasos automatizados del pipeline

El workflow realiza los siguientes pasos:

1. Clona el repositorio.
2. Configura el entorno de .NET 8.
3. Restaura las dependencias del proyecto.
4. Compila la solución.
5. Ejecuta las pruebas unitarias del proyecto TDD.
6. En la rama `main`, publica la aplicación de consola como artefacto de prueba.

## Evidencia esperada

En la pestaña **Actions** de GitHub debe aparecer el workflow **CI Pipeline** ejecutado correctamente con estado verde.

La captura de pantalla debe mostrar la ejecución del job **Compilar y ejecutar pruebas TDD** y sus pasos completados correctamente.

## Enlace del repositorio

Pegar aquí el enlace del repositorio:

```text
https://github.com/TU-USUARIO/TU-REPOSITORIO
```

Repositorio: https://github.com/Rusbert-Carpio/tdd-maquina-cafe-ci-cd
