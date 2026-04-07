public class ListaEstudiantes
{
    public NodoEstudiante cabeza;

    // Agregar estudiante
    public void Agregar(Estudiante est)
    {
        NodoEstudiante nuevo = new NodoEstudiante(est);

        if (cabeza == null)
        {
            cabeza = nuevo;
        }
        else
        {
            NodoEstudiante actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }
    }

    // Listar estudiantes
    public void Listar()
    {
        NodoEstudiante actual = cabeza;

        while (actual != null)
        {
            Console.WriteLine(actual.Dato.Codigo + " - " + actual.Dato.Nombre);
            actual = actual.Siguiente;
        }
    }

    // Buscar estudiante
    public Estudiante Buscar(int codigo)
    {
        NodoEstudiante actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato;

            actual = actual.Siguiente;
        }
        return null;
    }
}
