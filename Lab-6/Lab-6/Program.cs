using System;

namespace Lab6_PetShop
{
    public class Animal
    {
        public string Name;
        public int Age;

        public Animal(string animalName, int animalAge)
        {
            Name = animalName;
            Age = animalAge;
            Console.WriteLine("Animal constructor");
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine("Some sound");
        }
    }

    public class Cat : Animal
    {
        public Cat(string catName, int catAge) : base(catName, catAge)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Meow!");
        }
    }

    public class Dog : Animal
    {
        public string Breed;

        public Dog(string dogName, int dogAge, string dogBreed) : base(dogName, dogAge)
        {
            Breed = dogBreed;
            Console.WriteLine("Dog constructor");
        }

        public void Fetch()
        {
            Console.WriteLine($"{Name} brings the Bone Toy back!");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Woof!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog("Kıtmir", 3, "Golden Retriever");
            dog.Eat();
            dog.Fetch();
            Console.WriteLine($"{dog.Name} ({dog.Breed}), {dog.Age} years old");

            Cat cat = new Cat("Şimşek", 2);
            cat.Eat();
            Console.WriteLine($"{cat.Name}, {cat.Age} years old");

            Animal[] animals = new Animal[]
            {
                dog,
                cat
            };

            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }
        }
    }
}
