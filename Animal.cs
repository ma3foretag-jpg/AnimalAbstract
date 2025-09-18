using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalAbstract
{
    public abstract class Animal   //Abstract  klass
    {

        //abstrac method
        public abstract void MakeSound(); // Måste ovveridas i alla subKlass


        //virtual method
        public virtual void Sleeper() { // Har en standard, kan overridas
            Console.WriteLine("Sleep");
        }

        //vanlig method
        public void Eat() //Följer med som standard, kan inte overridas
        {
            Console.WriteLine("Eating");
        }
    }
}
