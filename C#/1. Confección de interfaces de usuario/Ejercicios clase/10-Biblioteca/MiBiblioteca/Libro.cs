namespace MiBiblioteca
{
    public class Libro
    {
        public string Ubicacion { get; set; }
        public string Titulo { get; set; }
        public int Id { get; set; }
        public bool Prestado { get; set; }

        public Libro(string ubicacion, string titulo, int id)
        {
            Ubicacion = ubicacion.Trim();
            Titulo = titulo.Trim();
            Id = id;
            Prestado = false;
        }

        public string FormatoFichero()
        {
            string ub = Ubicacion.ToLower().StartsWith("almac") ? "almacen" : "sala";
            return ub + " " + Titulo + ", " + Id;
        }

        public override string ToString()
        {
            return Id + " - " + Titulo + " (" + Ubicacion + ")";
        }
    }
}
