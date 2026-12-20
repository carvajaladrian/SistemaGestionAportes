# Sistema de Gestión de Aportes

## Información académica

- Universidad Estatal Amazónica (UEA)
- Carrera: Tecnologías de la Información
- Asignatura: Estructura de Datos
- Lenguaje de programación: C#

## Descripción del proyecto

El sistema permite registrar, administrar y consultar
los aportes económicos de los integrantes de una
asociación de empleados.

Fue desarrollado mediante una aplicación de consola
en C#, aplicando Programación Orientada a Objetos,
tipos de datos básicos, vectores, matrices y estructuras.

## Funcionalidades

1. Registrar integrantes.
2. Registrar aportes mensuales.
3. Visualizar integrantes registrados.
4. Consultar integrantes y aportes por cédula.
5. Generar reportes de totales y promedios.
6. Salir del sistema.

## Estructuras de datos utilizadas

- Vector de integrantes.
- Vector de meses.
- Matriz bidimensional de aportes.
- Estructura Aporte.
- Clases Integrante y SistemaAportes.

## Tipos de datos utilizados

- string: cédula, nombres y cargo.
- int: meses, contadores y opciones.
- decimal: valores económicos.
- char: forma de pago.
- bool: estado del aporte.

## Requisitos de ejecución

- Visual Studio compatible con .NET 10.
- SDK de .NET 10.
- Sistema operativo compatible.

## Instrucciones de ejecución

1. Descargar o clonar el repositorio.
2. Abrir el archivo SistemaGestionAportes.slnx
   en Visual Studio.
3. Compilar la solución.
4. Presionar Ctrl + F5 para ejecutar el programa.
5. Seleccionar una opción del menú principal.

También se puede ejecutar desde una terminal,
ubicándose en la carpeta del repositorio:

```bash
dotnet run --project SistemaGestionAportes/SistemaGestionAportes.csproj
```

## Validaciones

El sistema controla entradas incorrectas,
cédulas duplicadas, meses fuera de rango,
valores no válidos y aportes duplicados.

## Limitaciones

- Capacidad máxima de 100 integrantes.
- Registro de aportes durante 12 meses.
- Un pago por integrante y mes.
- Almacenamiento temporal en memoria.
- Los datos se eliminan al cerrar el programa.
- La cédula se valida por longitud y formato numérico.
- Los meses sin pago se consideran pendientes.

## Uso de inteligencia artificial

Se utilizó ChatGPT como herramienta de apoyo
para el diseño, desarrollo y explicación del código.

El funcionamiento del programa fue comprobado
mediante pruebas de ejecución en Visual Studio.

## Finalidad

Proyecto académico desarrollado para la práctica
experimental de la asignatura Estructura de Datos
de la Universidad Estatal Amazónica.
