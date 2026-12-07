# Diccionario principal de libros: clave = título, valor = diccionario con sus datos
libros = {
    "Cien años de soledad": {
        "Autor": "Gabriel García Márquez",
        "Año de publicación": 1967,
        "Disponible": True
    },
    "1984": {
        "Autor": "George Orwell",
        "Año de publicación": 1949,
        "Disponible": False
    }
}


def añadir_libro(biblioteca: dict):
    """Solicita los datos de un libro nuevo y lo añade al diccionario."""
    titulo = input("Título del libro: ").strip()
    if not titulo:
        print("El título no puede estar vacío.\n")
        return
    if titulo in biblioteca:
        print("Ese libro ya está registrado en la biblioteca.\n")
        return

    autor = input("Autor: ").strip()
    try:
        anio = int(input("Año de publicación: "))
    except ValueError:
        print("Error: el año debe ser un número entero.\n")
        return

    biblioteca[titulo] = {
        "Autor": autor,
        "Año de publicación": anio,
        "Disponible": True
    }
    print(f"Libro '{titulo}' añadido correctamente.\n")


def buscar_libro(biblioteca: dict):
    """Busca un libro por título (sin distinguir mayúsculas) y muestra sus datos."""
    titulo_buscado = input("Introduce el título del libro a buscar: ").strip().lower()
    for titulo, datos in biblioteca.items():
        if titulo.lower() == titulo_buscado:
            estado = "Sí" if datos["Disponible"] else "No (prestado)"
            print(f"\n--- {titulo} ---")
            print(f"Autor: {datos['Autor']}")
            print(f"Año de publicación: {datos['Año de publicación']}")
            print(f"Disponible: {estado}\n")
            return
    print("No se encontró ningún libro con ese título.\n")


def actualizar_disponibilidad(biblioteca: dict):
    """Permite prestar o devolver un libro cambiando su estado booleano."""
    titulo_buscado = input("Introduce el título del libro: ").strip().lower()
    for titulo, datos in biblioteca.items():
        if titulo.lower() == titulo_buscado:
            accion = input("¿Deseas (1) Prestar o (2) Devolver el libro?: ").strip()
            if accion == "1":
                if datos["Disponible"]:
                    datos["Disponible"] = False
                    print(f"El libro '{titulo}' ha sido prestado.\n")
                else:
                    print("El libro ya se encuentra prestado.\n")
            elif accion == "2":
                if not datos["Disponible"]:
                    datos["Disponible"] = True
                    print(f"El libro '{titulo}' ha sido devuelto.\n")
                else:
                    print("El libro ya estaba disponible.\n")
            else:
                print("Opción no válida.\n")
            return
    print("No se encontró ningún libro con ese título.\n")


def menu():
    """Menú principal de gestión de la biblioteca."""
    while True:
        print("=== GESTIÓN DE BIBLIOTECA ===")
        print("1. Añadir un libro nuevo")
        print("2. Buscar un libro por título")
        print("3. Actualizar disponibilidad (prestar/devolver)")
        print("4. Salir")
        opcion = input("Elija una opción (1-4): ").strip()

        match opcion:
            case "1":
                añadir_libro(libros)
            case "2":
                buscar_libro(libros)
            case "3":
                actualizar_disponibilidad(libros)
            case "4":
                print("Saliendo del sistema de biblioteca...")
                break
            case _:
                print("Opción no válida. Inténtalo de nuevo.\n")


if __name__ == "__main__":
    menu()