def estadisticas(numeros: list):
    """Calcula la media aritmética y el valor máximo de una lista de números."""
    if len(numeros) == 0:
        return 0, None

    # Inicializamos el máximo con el primer elemento para soportar números negativos
    maximo = numeros[0]
    suma = 0

    for numero in numeros:
        if numero > maximo:
            maximo = numero
        suma += numero

    media = suma / len(numeros)
    return media, maximo

print(estadisticas([3, 7, 2, 9])) # (5.25, 9) 
print(estadisticas([])) # (0, None)
            