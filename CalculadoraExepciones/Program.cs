using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraExepciones
{
    // Excepción personalizada para operador inválido
    public class OperacionInvalidaException : Exception
    {
        // Constructor que recibe un mensaje
        public OperacionInvalidaException(string mensaje) : base(mensaje)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true; // Controla si el programa se repite

            // Bucle para permitir múltiples cálculos
            while (continuar)
            {
                try
                {
                    Console.WriteLine("=== CALCULADORA BÁSICA ===");

                    // Solicitar primer número
                    Console.Write("Ingrese el primer número: ");
                    int num1 = int.Parse(Console.ReadLine());
                    // Puede lanzar FormatException o OverflowException

                    // Solicitar segundo número
                    Console.Write("Ingrese el segundo número: ");
                    int num2 = int.Parse(Console.ReadLine());
                    // Puede lanzar FormatException o OverflowException

                    // Solicitar operador
                    Console.Write("Ingrese la operación (+, -, *, /): ");
                    string operador = Console.ReadLine();

                    int resultado = 0; // Variable donde se guardará el resultado

                    // Evaluar qué operación hacer
                    switch (operador)
                    {
                        case "+":
                            resultado = num1 + num2; // Suma
                            break;

                        case "-":
                            resultado = num1 - num2; // Resta
                            break;

                        case "*":
                            resultado = num1 * num2; // Multiplicación
                            break;

                        case "/":
                            // Validar división por cero
                            if (num2 == 0)
                            {
                                // Lanza excepción si intenta dividir entre 0
                                throw new DivideByZeroException("No se puede dividir entre cero.");
                            }
                            resultado = num1 / num2; // División
                            break;

                        default:
                            // Si el operador no es válido, lanzar excepción personalizada
                            throw new OperacionInvalidaException("Operador no válido. Use +, -, * o /.");
                    }

                    // Mostrar resultado si todo salió bien
                    Console.WriteLine($"Resultado: {resultado}");
                }
                catch (FormatException)
                {
                    // Error cuando el usuario escribe texto en vez de número
                    Console.WriteLine("Error: Debe ingresar un valor numérico válido.");
                }
                catch (OverflowException)
                {
                    // Error cuando el número es demasiado grande o pequeño para int
                    Console.WriteLine("Error: El número ingresado está fuera del rango permitido.");
                }
                catch (DivideByZeroException ex)
                {
                    // Error al dividir entre cero
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (OperacionInvalidaException ex)
                {
                    // Error cuando el operador no es válido
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Captura cualquier otro error inesperado
                    Console.WriteLine($"Error inesperado: {ex.Message}");
                }
                finally
                {
                    // Este bloque SIEMPRE se ejecuta, haya error o no
                    Console.WriteLine("Ejecución finalizada.\n");
                }

                // Preguntar si el usuario quiere continuar
                Console.Write("¿Desea realizar otra operación? (s/n): ");
                string respuesta = Console.ReadLine().ToLower();

                // Si la respuesta no es "s", termina el programa
                if (respuesta != "s")
                {
                    continuar = false;
                }

                Console.WriteLine(); // Espacio visual
            }

            // Mensaje final al salir del programa
            Console.WriteLine("Gracias por usar la calculadora.");
        }
    }
}
