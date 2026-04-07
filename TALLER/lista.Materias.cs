public class ListaMaterias
{
    public NodoMateria cabeza;

    // Agregar materia (validando repetidos)
    public void Agregar(string nombre, double nota)
    {
        if (Existe(nombre))
        {
            Console.WriteLine("La materia ya existe.");
            return;
        }

        Materia m = new Materia { Nombre = nombre, Nota = nota };
        NodoMateria nuevo = new NodoMateria(m);

        if (cabeza == null)
        {
            cabeza = nuevo;
        }
        else
        {
            NodoMateria actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }
    }

    // Verificar duplicados
    public bool Existe(string nombre)
    {
        NodoMateria actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Nombre == nombre)
                return true;

            actual = actual.Siguiente;
        }
        return false;
    }

    // Listar materias
    public void Listar()
    {
        NodoMateria actual = cabeza;

        while (actual != null)
        {
            Console.WriteLine(actual.Dato.Nombre + " - " + actual.Dato.Nota);
            actual = actual.Siguiente;
        }
    }
}