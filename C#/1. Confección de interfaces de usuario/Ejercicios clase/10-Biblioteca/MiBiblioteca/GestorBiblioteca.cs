using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace MiBiblioteca
{
    public static class GestorBiblioteca
    {
        public static List<Persona> ListaPersonas = new List<Persona>();
        public static List<Libro> ListaLibros = new List<Libro>();
        public static List<Movimiento> ListaMovimientos = new List<Movimiento>();

        private static string RutaUsuarios = Path.Combine(Application.StartupPath, "usuarios.txt");
        private static string RutaLibros = Path.Combine(Application.StartupPath, "libros.txt");
        private static string RutaTransacciones = Path.Combine(Application.StartupPath, "transacciones.txt");

        public static void CargarTodo()
        {
            CargarUsuarios();
            CargarLibros();
            CargarMovimientos();
        }

        public static void CargarUsuarios()
        {
            ListaPersonas.Clear();
            if (!File.Exists(RutaUsuarios)) return;

            string[] lineas = File.ReadAllLines(RutaUsuarios);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string texto = linea.Trim();
                int primerEspacio = texto.IndexOf(' ');
                if (primerEspacio <= 0) continue;

                string tipo = texto.Substring(0, primerEspacio).Trim().ToLower();
                string resto = texto.Substring(primerEspacio + 1).Trim();
                string[] partes = resto.Split(',');

                if (partes.Length < 2) continue;
                string nombre = partes[0].Trim();
                string departamento = partes[1].Trim();
                DateTime? fechaSancion = null;

                if (partes.Length >= 3)
                {
                    fechaSancion = ParsearFechaAlmohadilla(partes[2]);
                }

                if (BuscarPersona(nombre) != null) continue;

                if (tipo == "profesor")
                    ListaPersonas.Add(new Profesor(nombre, departamento, fechaSancion));
                else if (tipo == "pas")
                    ListaPersonas.Add(new Pas(nombre, departamento, fechaSancion));
                else
                    ListaPersonas.Add(new Alumno(nombre, departamento, fechaSancion));
            }
        }

        public static void CargarLibros()
        {
            ListaLibros.Clear();
            if (!File.Exists(RutaLibros)) return;

            string[] lineas = File.ReadAllLines(RutaLibros);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string texto = linea.Trim();
                int primerEspacio = texto.IndexOf(' ');
                if (primerEspacio <= 0) continue;

                string ubicacionRaw = texto.Substring(0, primerEspacio).Trim().ToLower();
                string ubicacion = ubicacionRaw.StartsWith("almac") ? "Almacén" : "Sala";
                string resto = texto.Substring(primerEspacio + 1).Trim();
                int ultimaComa = resto.LastIndexOf(',');
                if (ultimaComa <= 0) continue;

                string titulo = resto.Substring(0, ultimaComa).Trim();
                int id;
                if (int.TryParse(resto.Substring(ultimaComa + 1).Trim(), out id))
                {
                    if (BuscarLibro(id) == null)
                    {
                        ListaLibros.Add(new Libro(ubicacion, titulo, id));
                    }
                }
            }
        }

        public static void CargarMovimientos()
        {
            ListaMovimientos.Clear();
            if (!File.Exists(RutaTransacciones)) return;

            DateTime fechaActual = DateTime.Today;
            string[] lineas = File.ReadAllLines(RutaTransacciones);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string texto = linea.Trim();

                if (texto.StartsWith("fecha ", StringComparison.OrdinalIgnoreCase))
                {
                    string[] nums = texto.Substring(6).Split(',');
                    if (nums.Length == 3)
                    {
                        int d, m, y;
                        if (int.TryParse(nums[0].Trim(), out d) &&
                            int.TryParse(nums[1].Trim(), out m) &&
                            int.TryParse(nums[2].Trim(), out y))
                        {
                            fechaActual = new DateTime(y, m, d);
                        }
                    }
                }
                else if (texto.StartsWith("prestamo ", StringComparison.OrdinalIgnoreCase))
                {
                    string[] partes = texto.Substring(9).Split(',');
                    if (partes.Length >= 3)
                    {
                        string nombreUsuario = partes[0].Trim();
                        int idLibro;
                        if (int.TryParse(partes[1].Trim(), out idLibro))
                        {
                            DateTime? fechaDev = ParsearFechaAlmohadilla(partes[2]);
                            Persona p = BuscarPersona(nombreUsuario);
                            Libro l = BuscarLibro(idLibro);
                            string depto = (p != null) ? p.Departamento : "-";
                            string titulo = (l != null) ? l.Titulo : "Libro #" + idLibro;

                            if (l != null) l.Prestado = true;
                            ListaMovimientos.Add(new Movimiento(fechaActual, "prestamo", nombreUsuario, depto, idLibro, titulo, fechaDev, false));
                        }
                    }
                }
                else if (texto.StartsWith("devolucion ", StringComparison.OrdinalIgnoreCase))
                {
                    int idLibro;
                    if (int.TryParse(texto.Substring(11).Trim(), out idLibro))
                    {
                        Libro l = BuscarLibro(idLibro);
                        string titulo = (l != null) ? l.Titulo : "Libro #" + idLibro;
                        string usuarioDevolucion = "-";
                        string deptoDevolucion = "-";

                        // Buscar el último préstamo de ese libro para asociar usuario y departamento
                        for (int i = ListaMovimientos.Count - 1; i >= 0; i--)
                        {
                            if (ListaMovimientos[i].IdLibro == idLibro && ListaMovimientos[i].Tipo == "prestamo")
                            {
                                usuarioDevolucion = ListaMovimientos[i].NombreUsuario;
                                deptoDevolucion = ListaMovimientos[i].DepartamentoUsuario;
                                break;
                            }
                        }

                        if (l != null) l.Prestado = false;
                        ListaMovimientos.Add(new Movimiento(fechaActual, "devolucion", usuarioDevolucion, deptoDevolucion, idLibro, titulo, null, false));
                    }
                }
            }
        }

        public static void GuardarAlSalir()
        {
            List<string> lineasUsuarios = new List<string>();
            foreach (Persona p in ListaPersonas)
            {
                lineasUsuarios.Add(p.FormatoFichero());
            }
            File.WriteAllLines(RutaUsuarios, lineasUsuarios.ToArray());

            List<string> lineasLibros = new List<string>();
            foreach (Libro l in ListaLibros)
            {
                lineasLibros.Add(l.FormatoFichero());
            }
            File.WriteAllLines(RutaLibros, lineasLibros.ToArray());

            List<string> nuevosMovimientos = new List<string>();
            foreach (Movimiento m in ListaMovimientos)
            {
                if (m.EsNuevo)
                {
                    if (nuevosMovimientos.Count == 0)
                    {
                        nuevosMovimientos.Add("fecha " + DateTime.Today.Day + ", " + DateTime.Today.Month + ", " + DateTime.Today.Year);
                    }
                    nuevosMovimientos.Add(m.FormatoFichero());
                }
            }

            if (nuevosMovimientos.Count > 0)
            {
                File.AppendAllLines(RutaTransacciones, nuevosMovimientos.ToArray());
            }
        }

        public static Persona BuscarPersona(string nombre)
        {
            foreach (Persona p in ListaPersonas)
            {
                if (p.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
            }
            return null;
        }

        public static Libro BuscarLibro(int id)
        {
            foreach (Libro l in ListaLibros)
            {
                if (l.Id == id)
                {
                    return l;
                }
            }
            return null;
        }

        private static DateTime? ParsearFechaAlmohadilla(string texto)
        {
            string limpio = texto.Replace("#", "").Trim();
            DateTime fecha;
            if (DateTime.TryParseExact(limpio, new[] { "d/M/yyyy", "dd/MM/yyyy", "d/MM/yyyy", "dd/M/yyyy" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                return fecha;
            }
            return null;
        }
    }
}
