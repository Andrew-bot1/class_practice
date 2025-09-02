using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter animal name:");
            string animalName = Console.ReadLine();
            Console.WriteLine("Enter animal species:");
            string animalSpecies = Console.ReadLine();
            Console.WriteLine("Enter animal noise:");
            string animalNoise = Console.ReadLine();

            //Animal newAnim = new Animal();
            //Console.WriteLine($"Name of animal is: {newAnim.Name}");

            Animal newAnim2 = new Animal(animalSpecies,animalName, animalNoise);
            Console.WriteLine($"Name of animal is: {newAnim2.Name}");
            newAnim2.makeNoise(10);
        }
    }
}
