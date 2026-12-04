def estadisticas(numeros: list):
    maximo = 0
    media = 0
    if (len(numeros) == 0):
        return 0,None
    else:
        for numero in numeros:
            if numero > maximo:
                maximo = numero
            media += numero
    media = media / len(numeros)
    return media,maximo

print(estadisticas([3, 7, 2, 9])) # (5.25, 9) 
print(estadisticas([])) # (0, None)
            