using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab8NewMy
{
    public class Car:IDriving, IComparable<Car>
    {
        public string Name { get; set; }

        private int weight;

        public Car():this("Гонка", 800)
        {
        }

        public Car(string name, int weight)
        {
            Name = name;
            Weight = weight;
        }

        public int Weight
        {
            get => weight;
            set
            {
                if (value < 0 || value > 10000)
                    throw new ArgumentOutOfRangeException("Не верное значение веса автомобиля");
                weight = value;
            }
        }

        public void Drive(int speed)
        {
            Console.WriteLine($"Автомобиль: {Name}, едет со скоростью {speed}");
        }

        public virtual void Beep()
        {
            Console.WriteLine("Бип-Бип");
        }

        public int CompareTo(Car? other)
        {
            return Name.CompareTo(other.Name);
        }

        public override string? ToString()
        {
            return $"Автомобиль: {Name}, вес: {Weight}";
        }
    }
}
