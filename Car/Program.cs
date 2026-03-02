namespace Car
{
    internal class Program
    {



        static void Main(string[] args)
        {
            Car car1 = new Car("Skoda","Fabia","Green", 2003);
            Car car2 = new Car("Audi", "A3", "Black", 2026);

            car1.Drive();
            car2.Drive();
            //Console.WriteLine($"The car color is  {car1.Color}, It a {car1.Model} , and its {car1.Age} year old , the model is {car1.Name} ");
        }

    }


}
