namespace TP1._5;

class Program
{
    static void Main(string[] args)
    {
        list<Alumno> alumnos = new List<Alumno>();
        
        Menu();
        
    }
    public void Menu() {
        int opcion;
        Curso curso = new Curso(alumnos);
        do {
            do {
            Console.WriteLine("1. Agregar nuevos alumnos \n2. Buscar alumno por su dni \n3. Agregar una falta o media falta a un alumno \n4. Mostrar todos los alumnos \n5. Mostrar los alumnos con más de 15 faltas (libres) \n6. Salir");
            opcion = int.Parse(Console.ReadLine());
            } while (opcion < 1 || opcion > 6);
            switch (opcion) { 
                case 1:
                    curso.AgregarAlumno();
                    break;
                case 2:
                    curso.BuscarAlumno();
                    break;
                case 3:
                    curso.AgregarFalta();
                    break;
                case 4:
                    curso.MostrarAlumnos();
                    break;
                case 5:
                    curso.MostrarAlumnosLibres();
                    break;     
            }       
        } while (opcion != 6);
    }
}
