using System;
using System.Collections.Generic;
using System.Net.Cache;
using System.Text;

namespace Car
{
    internal class Car
    {
        public string Color { get; set; }
        public string Model { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }

        public Car(string name , string model , string color,  int age)
        {

            Color = color;
            Model = model;
            Age = age;
            Name = name;

        }
        public void Drive()
        {

            Console.WriteLine($"You drive the {Name} {Model} from {Age} and has the color {Color}");

        }

    }




}