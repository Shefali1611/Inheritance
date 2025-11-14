using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{

    //derives class na object no use kri ne base class ni method call  kravi chhe
    //inhetitance use child class inhiritance bade on parent class
    internal class Program
    {
        static void Main(string[] args)
        { 
            //Create object of derived class
            Vegiis myveggii = new Vegiis();

            //call based class method using derived class object
            myveggii.Test();

            //Print msg
            Console.WriteLine(myveggii.fruitName + " " + myveggii.name);
        }
    }

    class fruit // base class
    {
        public string name = "Mango"; // base class field

        public void Test() // base class method
        {
            Console.WriteLine("Yummy");
        } 
    }

    class Vegiis : fruit  // derived class from base
    {
        public string fruitName = "Apple";  // derive class field

    }
}
//Inheritance
//mak a base class with one field and method
//make derived class inherit with based class => add string on it

//Main method
//Make a derived class obejct and use of object call base class mehtod.
// Print the resullt.

//NOTE : If you dont want yoour base class used bt any derived class then you wailll use sheled class.