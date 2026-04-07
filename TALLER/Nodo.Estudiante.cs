public class NodoEstudiante
{
    public Estudiante Dato;
    public NodoEstudiante Siguiente;

    public NodoEstudiante(Estudiante dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}