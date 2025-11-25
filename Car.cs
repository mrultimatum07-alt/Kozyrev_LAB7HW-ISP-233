using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab7dz
{
    internal class Car
    {
        public string Model;
        public int Speed;
        public int MaxSpeed;

        public Car(string model, int maxSpeed)
        {
            this.Model = model;
            this.MaxSpeed = maxSpeed;
            this.Speed = 0;
        }

        public void Accelerate(int delta)
        {
            this.Speed = this.Speed + delta;
            if (this.Speed > this.MaxSpeed)
            {
                this.Speed = this.MaxSpeed;
            }
        }

        public void Brake()
        {
            this.Speed = 0;
        }

        public void PrintSpeed()
        {
            Console.WriteLine($"Модель: {this.Model}, Текущая скорость: {this.Speed} км/ч");
        }
    }
}
