static void Main(string[] args)
{
    ListaEstudaintes lista = new ListaEstudiantes();
    int opcion;

    do
    {
        Console.WriteLine("\n1. Agregar estudiante");
        Console.WriteLine("2. Listar estudiantes");
        Console.WriteLine("3. Buscar estudiante");
        Console.WriteLine("4. Eliminar estudiante");
        Console.WriteLine("5. Gestionar materias");
        Console.WriteLine("6. Salir");

        opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                // pedir datos y agregar
                break;

            case 2:
                lista.Listar();
                break;

            case 3:
                // buscar
                break;

            case 4:
                // eliminar
                break;

            case 5:
                // gestionar materias
                break;
        }

    } while (opcion != 6);
}