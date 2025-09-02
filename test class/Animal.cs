using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace test_class
{
    internal class Animal
    {
        private string name;
        private string species;
        private string description;
        private string noise;

        public Animal()
        {
            name = "Unknown";
            species = "None specified";
            noise = "Howoo";
        }

        public Animal(string mySpecies)
        {
            species = mySpecies;
            noise = "Howoo";
        }

        public Animal(string mySpecies, string myName)
        {
            species = mySpecies;
            name = myName;
            noise = "Howoo";
        }

        public Animal(string mySpecies, string myName, string myNoise)
        {
            species = mySpecies;
            name = myName;
            noise = myNoise;
        }

        public string Species
        {
            get { return species; }
        }

        public string Name
        {
            get { return name;  }
            set { name = value; }
        }

        public void makeNoise(int howManyTimes)
        {
            int count = 0;
            while (count < howManyTimes)
            {
                Console.WriteLine(noise);
                count++;
            }
            
        }
    }
}
