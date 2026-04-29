using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8NewMy
{
    public class Hybrid : Car, IDriving, IEdriving
    {
        //public string Name { get; set; }

        //private int weight;

        private int haveBat;

        public Hybrid():this("Приус", 2500, 4)
        {
        }

        public Hybrid(string name, int weight, int haveBat)
        {
            Name = name;
            Weight = weight;
            HaveBat = haveBat;
        }

        //public int Weight
        //{
        //    get => weight;
        //    set
        //    {
        //        if (value < 0 || value > 10000)
        //            throw new ArgumentOutOfRangeException("Не верное значение веса автомобиля");
        //        weight = value;
        //    }
        //}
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

        public void Drive(int speed)
        {
            Console.WriteLine($"Гибридный автомобиль: {Name}, едет со скоростью {speed} на бензине");
        }

        public override void Beep() //склеивание
        {
            Console.WriteLine("Бип-Бип"); 
        }

        void IEdriving.Beep() //кастинг
        {
            Console.WriteLine("Электро Бип-Бип");
        }
        void IDriving.Beep()
        {
            Console.WriteLine("Бип-Бип с запахом бензина");
        }

        public void DrivingBeep() //обертывание
        {
            ((IDriving)this).Beep();
        }

        public void EDrivingBeep() //обертывание
        {
            ((IEdriving)this).Beep();
        }
        public void EDrive(int speed)
        {
            Console.WriteLine($"Гибридный автомобиль: {Name}, едет со скоростью {speed} на электричестве");
        }
        public override string? ToString()
        {
            return $"Гибридный автомобиль: {Name}, вес: {Weight}, в наличии {HaveBat} батарей";
        }


    }
}
