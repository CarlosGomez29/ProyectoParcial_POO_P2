using System;
using System.Collections.Generic;

namespace ProyectoParcial_P2
{
    class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // EJERCICIO 1 - SINTAXIS BÁSICA Y VARIABLES
            // ==========================================

            Console.WriteLine("Bienvenidos al Proyecto de POO");
            Console.WriteLine("Grupo: Grupo OBG ");

            // Declaración de variabless
            int edad = 21;
            string nombre = "Joelin Nayesca";
            double promedio = 95.5;
            bool estudiante = true;

            // Mostrar variables
            Console.WriteLine("\nVariables:");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Edad: " + edad);
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("¿Es estudiante?: " + estudiante);

            // ==========================================
            // EJERCICIO 2 - ESTRUCTURAS DE CONTROL
            // ==========================================

            Console.Write("\nIngrese un número: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            if (numero % 2 == 0)
            {
                Console.WriteLine("El número es PAR.");
            }
            else
            {
                Console.WriteLine("El número es IMPAR.");
            }

            Console.WriteLine("\nNúmeros del 1 al 10:");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            // ==============================
            // EJERCICIO 3 - CLASES Y OBJETOS
            //===============================

            Persona persona1 = new Persona(); // Creación de un objeto de la clase Persona 1
            persona1.Nombre = "Joelin Nayesca";
            persona1.Edad = 21;

            Persona persona2 = new Persona(); // Creación de un objeto de la clase Persona 2
            persona2.Nombre = "Randolph Bueno";
            persona2.Edad = 23;

            Persona persona3 = new Persona(); // Creación de un objeto de la clase Persona 3
            persona3.Nombre = "Carlos Gomez";
            persona3.Edad = 23;

            persona1.Presentarse(); //llama al metodo para presentar a la persona 1
            persona2.Presentarse(); //llama al metodo para presentar a la persona 2
            persona3.Presentarse(); //llama al metodo para presentar a la persona 3

            // ==============================
            // EJERCICIO 4 - HERENCIA
            // ==============================

            Perro perro = new Perro(); // Creación de un objeto de la clase Perro
            Gato gato = new Gato(); // Creación de un objeto de la clase Gato

            perro.HacerSonido(); // Llama al método heredado de la clase Animal
            gato.HacerSonido(); // Llama al método heredado de la clase Animal

            // ==============================
            // EJERCICIO 5 - POLIMORFISMO
            // ==============================

            List<Animal> animales = new List<Animal>();

            animales.Add(new Perro());
            animales.Add(new Gato());

            Console.WriteLine("\nPolimorfismo:");

            foreach (Animal animal in animales)
            {
                animal.HacerSonido();
            }

            // ==============================
            // EJERCICIO 6 - ENCAPSULAMIENTO
            // ==============================

            CuentaBancaria cuenta = new CuentaBancaria();

            cuenta.Depositar(5000);

            Console.WriteLine("\nEncapsulamiento:");
            Console.WriteLine("Saldo actual: RD$" + cuenta.ObtenerSaldo());

            // ==============================
            // EJERCICIO 7 - INTERFACES Y ABSTRACCIÓN
            // ==============================

            Carro carro = new Carro();
            Motocicleta motocicleta = new Motocicleta();

            Console.WriteLine("\nInterfaces y Abstracción:");

            carro.Encender();
            carro.Apagar();

            motocicleta.Encender();
            motocicleta.Apagar();
        }
    }

    // ==============================
    // EJERCICIO 3 - CLASES Y OBJETOS
    //===============================
    public class Persona // Clase Persona fuera de la clase Program y main 
    {
        // Propiedades
        public string Nombre { get; set; } // Propiedad para el nombre de la persona
        public int Edad { get; set; } // Propiedad para la edad de la persona

        public void Presentarse() // creacion de metodo para presentar a la persona
        {
            Console.WriteLine($"Hola, mi nombre es {Nombre} y tengo {Edad} años."); // Imprime el mensaje con el nombre y edad de la persona
        }
    }

    //==============================
    // EJERCICIO 4 - HERENCIA
    //==============================
    public class Animal // Clase base Animal
    {
        public virtual void HacerSonido() // Método para hacer sonido
        {
            Console.WriteLine("El animal hace un sonido.");
        }

    }

    public class Perro : Animal // Clase derrivada que hereda de Animal 
    {
        public override void HacerSonido() // Método específico de la clase Perro
        {
            Console.WriteLine("El perro ladra: ¡Guau!");
        }
    }

    public class Gato : Animal // Clase derrivada que hereda de Animal 
    {
        public override void HacerSonido() // Método específico de la clase Gato
        {
            Console.WriteLine("El gato maulla: ¡Miau!");
        }
    }

    // ==============================
    // EJERCICIO 6 - ENCAPSULAMIENTO
    // ==============================

    public class CuentaBancaria
    {
        private decimal saldo; // atributo privado

        public void Depositar(decimal monto)
        {
            saldo += monto;
        }

        public decimal ObtenerSaldo()
        {
            return saldo;
        }
    }

    // ==============================
    // EJERCICIO 7 - INTERFACES Y ABSTRACCIÓN
    // ==============================

    public interface IVehiculo
    {
        void Encender();
        void Apagar();
    }

    public class Carro : IVehiculo
    {
        public void Encender()
        {
            Console.WriteLine("El carro ha encendido.");
        }

        public void Apagar()
        {
            Console.WriteLine("El carro ha sido apagado.");
        }
    }

    public class Motocicleta : IVehiculo
    {
        public void Encender()
        {
            Console.WriteLine("La motocicleta ha encendido.");
        }

        public void Apagar()
        {
            Console.WriteLine("La motocicleta ha sido apagada.");
        }
    }
}