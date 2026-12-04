def precio_total(lista_precios: list) -> float:
    total = 0
    for precio in lista_precios:
        total += precio
    return total

def aplicar_descuento(total, porcentaje=10) -> float:
    descuento = total * (porcentaje / 100)
    return total - descuento

def fibonacci(n: int) -> list:
    if n<= 0:
        return []
    if n == 1:
        return [0]
    serieFibonacci = [0,1]
    while len(serieFibonacci) < n:
        siguiente = serieFibonacci[-1]+ serieFibonacci[-2]
        serieFibonacci.append(siguiente)
    return serieFibonacci

precios = []

while len(precios) < 3:
    try:
        precio = float(input(f"Introduce el precio del producto {len(precios) + 1}: "))
        if precio >= 0:
            precios.append(precio)
        else:
            print("El precio no puede ser negativo.")
    except ValueError:
        print("Error: introduce un número válido.")

total = precio_total(precios)
total_descuento = aplicar_descuento(total)

lista_fibonacci = fibonacci(10)

# Mostrar resultados
print("\n--- RESULTADOS ---")
print(f"Total sin descuento: {total:.2f} €")
print(f"Total con descuento (10%): {total_descuento:.2f} €")
print(f"10 primeros números de Fibonacci: {lista_fibonacci}")