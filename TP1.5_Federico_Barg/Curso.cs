namespace TP1._5;

class Curso
{
    List<Alumno> alumnos;
    public Curso() {
        alumnos = new List<Alumno>();
    }
    public void AgregarAlumno() {
        Console.WriteLine("Ingrese el nombre del alumno");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese la cantidad de faltas del alumno");
        double cantFaltas = double.Parse(Console.ReadLine());
        Alumno alumno;
        int dni;
        do {
            Console.WriteLine("Ingrese el dni del alumno");
            dni = int.Parse(Console.ReadLine());
            alumno = alumnos.Find(a => a.DNI == dni);
            if (alumno != null) {
                Console.WriteLine("Ya existe un alumno con ese dni, ingrese otro");
            }
        } while (alumno != null);
        alumno = new Alumno(dni, nombre, cantFaltas);
        alumnos.Add(alumno);
    }
    public void BuscarAlumno() {
        Console.WriteLine("Ingrese el dni del alumno a buscar");
        int dni = int.Parse(Console.ReadLine());
        Alumno alumno = alumnos.Find(a => a.DNI == dni);
        if (alumno != null) {
            Console.WriteLine($"Nombre: {alumno.Nombre} \nCantidad de faltas: {alumno.cantFaltas}");
        } else {
            Console.WriteLine("Alumno no encontrado");
        }
    }
    public void AgregarFalta() {
        Console.WriteLine("Ingrese el dni del alumno al que desea agregar una falta");
        int dni = int.Parse(Console.ReadLine());
        Alumno alumno = alumnos.Find(a => a.DNI == dni);
        if (alumno != null) {
            int opcion;
            do{
            Console.WriteLine("Desea agregar una o media falta? (1 para una falta, 2 para media falta)");
            opcion = int.Parse(Console.ReadLine());
            } while (opcion != 1 && opcion != 2);
            if (opcion == 1) {
                alumno.cantFaltas += 1;
            } else if (opcion == 2) {
                alumno.cantFaltas += 0.5;
            }
            Console.WriteLine("Falta agregada");
        } else {
            Console.WriteLine("Alumno no encontrado");
        }
    }
    public void MostrarAlumnos() {
        foreach (Alumno alumno in alumnos) {
            Console.WriteLine($"DNI: {alumno.DNI} \nNombre: {alumno.Nombre} \nCantidad de faltas: {alumno.cantFaltas}");
        }
    }
    public void MostrarAlumnosLibres() {
        foreach (Alumno alumno in alumnos) {
            if (alumno.cantFaltas > 15) {
                Console.WriteLine($"DNI: {alumno.DNI} \nNombre: {alumno.Nombre} \nCantidad de faltas: {alumno.cantFaltas}");
            }
        }
    }
    
}