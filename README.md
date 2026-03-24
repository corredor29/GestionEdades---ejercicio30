# Gestión de edades (C#)

## Descripción

Este programa permite registrar edades hasta que el usuario ingrese **-1**. Luego calcula estadísticas básicas sobre los datos ingresados.

## Resultados que muestra

* Cantidad de edades registradas
* Promedio de edades
* Cantidad de mayores de edad (≥ 18)
* Cantidad de menores de edad (< 18)

## Temas utilizados

* `List<int>`
* Ciclo `while`
* Ciclo `foreach`
* Condicionales (`if`)
* Acumuladores

## ¿Cómo funciona?

1. Se crea una lista para almacenar edades.
2. Se solicita al usuario ingresar edades en un ciclo `while`.
3. Si el usuario ingresa `-1`, el programa termina el ingreso.
4. Se valida que haya datos.
5. Se recorren las edades para:

   * Sumar valores
   * Contar mayores y menores de edad
6. Se calcula el promedio.
7. Se muestran los resultados en consola.

## Ejemplo de ejecución

```id="7n2xqa"
Ingrese una edad (-1 para terminar): 20
Ingrese una edad (-1 para terminar): 15
Ingrese una edad (-1 para terminar): 30
Ingrese una edad (-1 para terminar): -1

Cantidad de edades: 3
Promedio: 21.66
Mayores de edad: 2
Menores de edad: 1
```

## Notas

* El valor **-1** no se almacena.
* Se valida que la lista no esté vacía.
* El promedio se calcula como `double`.

---

## Autor 

Felipe Corredor Silva