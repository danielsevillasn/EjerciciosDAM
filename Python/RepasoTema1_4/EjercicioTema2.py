listaProductos = ["Camiseta", "Pantalón", "Zapatillas", "Chaqueta"]
precios = [15, 25, 50, 40]
opcion = ""
productoEscogido = 0
precioTotal = 0
while True:
    for i in range(len(listaProductos)):
        print(f"{i+1}- {listaProductos[i]} -> {precios[i]}€")
    opcion = input("Eliga los productos de los que quieres calcular el total: ")

    if opcion == "salir":
        break
    try:
        productoEscogido = int(opcion) - 1
        if productoEscogido >= 0 and productoEscogido <= len(listaProductos)+1:
            precioTotal += precios[productoEscogido]
            print("El precio actual es de",precioTotal,"€")
        else:
            print("No hay ningun producto en la posicion:",productoEscogido)
    except ValueError:
        print("Tiene que ser un numero")