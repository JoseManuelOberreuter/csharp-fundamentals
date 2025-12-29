// // Clase principal que contiene el punto de entrada del programa
// class Class 
// {
//     // Clase anidada Person: representa una persona con un nombre
//     // Las clases anidadas pueden acceder a los miembros de la clase contenedora
//     class Person 
//     {
//         // Propiedad auto-implementada para almacenar el nombre de la persona
//         // { get; set; } permite leer y escribir el valor de myName
//         public string myName { get; set; }

//         public int myAge { get; set; }
//         // Constructor: se ejecuta cuando se crea una nueva instancia de Person
//         // Recibe un parámetro 'name' y lo asigna a la propiedad myName
//         public Person(string name, int age)
//         {
//             myName = name;
//             myAge = age;
//         }
        
//         // Método ToString sobrescrito: define cómo se representa el objeto como string
//         // Cuando se usa Console.WriteLine con un objeto Person, se llama automáticamente este método
//         public override string ToString()
//         {
//             return $"My name is {myName} and I am {myAge} years old";
//         }
//     }

//     // Método Main: punto de entrada del programa, se ejecuta primero
//     static void Main(string[] args)
//     {
//         // 1. Crear una nueva instancia de Person pasando "John" al constructor
//         //    El constructor asigna "John" a la propiedad myName
//         var myPerson = new Person("John", 20);
        
//         // 2. Imprimir el objeto myPerson en la consola
//         //    Como Person tiene ToString() sobrescrito, se imprime "John" en lugar del nombre del tipo
//         Console.WriteLine(myPerson);
//     }
// }