def añadir_tarea(listaTareas: list):
    tarea = input("Dame la tarea que quieras añadir: ").strip()
    if tarea:
        listaTareas.append(tarea)
        print("Tarea añadida correctamente.\n")
    else:
        print("No puedes añadir una tarea vacía.\n")


def eliminar_tarea(listaTareas: list):
    if not listaTareas:
        print("La lista de tareas está vacía.\n")
        return

    tarea = input("Dame el nombre de la tarea que quieras eliminar: ").strip()

    if tarea in listaTareas:
        listaTareas.remove(tarea)
        print("Tarea eliminada correctamente.\n")
    elif f"[X] {tarea}" in listaTareas:
        listaTareas.remove(f"[X] {tarea}")
        print("Tarea eliminada correctamente.\n")
    else:
        print("No se encontró ninguna tarea con ese nombre.\n")


def mostrar_tareas(listaTareas: list):
    if not listaTareas:
        print("No hay tareas pendientes.\n")
        return

    print("\n--- LISTA DE TAREAS ---")
    for i, tarea in enumerate(listaTareas, start=1):
        print(f"{i}. {tarea}")
    print()


def completar_tarea(listaTareas: list):
    if not listaTareas:
        print("La lista de tareas está vacía.\n")
        return

    tarea = input("Dame el nombre de la tarea completada: ").strip()

    if tarea in listaTareas:
        indice = listaTareas.index(tarea)
        listaTareas[indice] = f"[X] {tarea}"
        print("¡Tarea marcada como completada!\n")
    elif f"[X] {tarea}" in listaTareas:
        print("Esa tarea ya estaba marcada como completada.\n")
    else:
        print("No se encontró ninguna tarea con ese nombre.\n")


def menu():
    salir = False
    listaTareas = []

    while not salir:
        print("1. Añadir tarea")
        print("2. Eliminar tarea")
        print("3. Mostrar tareas")
        print("4. Marcar como completada")
        print("5. Salir")
        opcion = input("Elija una opción (1-5): ")

        match opcion:
            case "1":
                añadir_tarea(listaTareas)
            case "2":
                eliminar_tarea(listaTareas)
            case "3":
                mostrar_tareas(listaTareas)
            case "4":
                completar_tarea(listaTareas)
            case "5":
                salir = True
                print("Saliendo del gestor de tareas...")
            case _:
                print("Opción no válida. Inténtalo de nuevo.\n")

menu()