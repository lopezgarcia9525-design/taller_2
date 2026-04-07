public class NodoMateria
{
    public Materia Dato;
    public NodoMateria Siguiente;

    public NodoMateria(Materia dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}