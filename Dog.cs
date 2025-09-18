using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalAbstract
{
    public class Dog : Animal
    {
     //Måste finnas annars Errorrrrr
     public override void MakeSound()
        {
            Console.WriteLine("wof wof");
        }


        //Friviligg override annars skrivs standard beteende ut
        public override void Sleeper()
        {
           Console.WriteLine("The black dog is sleeping");
        }
    }
}
