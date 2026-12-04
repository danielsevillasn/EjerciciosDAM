def contar_vocales(texto):
    vocales = "aeiouáéíóúü"
    contador = 0
    for caracter in texto.lower():
        if caracter in vocales:
            contador += 1
    return contador

def contar_vocales_recursiva(texto):
    if texto == "":
        return 0

    vocales = "aeiouáéíóúü"

    if texto[0].lower() in vocales:
        es_vocal = 1 
    else:
        es_vocal = 0

    return es_vocal + contar_vocales_recursiva(texto[1:])

frase = "Programación en Python"
print("Iterativa:", contar_vocales(frase))            # Salida: 7
print("Recursiva:", contar_vocales_recursiva(frase))  # Salida: 7