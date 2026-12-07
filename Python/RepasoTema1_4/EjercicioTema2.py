listaProductos = ["Camiseta", "Pantalón", "Zapatillas", "Chaqueta"]
precios = [15, 25, 50, 40]
precioTotal = 0

while True:
    for i in range(len(listaProductos)):
        print(f"{i+1}- {listaProductos[i]} -> {precios[i]}€")
    opcion = input("Elija los productos (o escriba 'salir' para finalizar): ").strip()

    if opcion.lower() == "salir":
        break
    try:
        productoEscogido = int(opcion) - 1
        if 0 <= productoEscogido < len(listaProductos):
            precioTotal += precios[productoEscogido]
            print(f"El precio actual es de {precioTotal:.2f} €\n")
        else:
            print("No hay ningún producto en esa posición.\n")
    except ValueError:
        print("Error: tiene que ser un número.\n")

if precioTotal > 100:
    precioTotal *= 0.90
    print("Se ha aplicado un 10 % de descuento por superar los 100 €.")

print(f"Total a pagar: {precioTotal:.2f} €")