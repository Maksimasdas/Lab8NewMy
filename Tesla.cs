using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8NewMy
{
    public class Tesla : IEdriving
    {
        public string Name { get; set; }

        private int weight;

        private int haveBat;

        public Tesla() : this("Тесла", 4000, 9)
        {
        }

        public Tesla(string name, int weight, int haveBat)
        {
            Name = name;
            Weight = weight;
            HaveBat = haveBat;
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
        public int HaveBat
        {
            get => haveBat;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentOutOfRangeException("Не верное значение элементов питания");
                haveBat = value;
            }
        }
        public void Beep()
        {
            Console.WriteLine("Электро Бип-Бип");
        }

        public void EDrive(int speed)
        {
            Console.WriteLine($"Электроавтомобиль: {Name}, едет со скоростью {speed} на электричестве");
        }

        public override string? ToString()
        {
            return $"Я электромобиль - {Name}, еду только на электричестве, вешу {Weight} кг и у меня {HaveBat} батарей";
        }
    }
}
