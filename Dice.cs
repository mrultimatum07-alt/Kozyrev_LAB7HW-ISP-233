using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab7dz
{
    internal class Dice
    {
        private int _sides;
        public Dice(int sides = 6)
        {
            this._sides = sides;
        }

        public int Roll()
        {
            Random random = new Random();
            return random.Next(1, _sides + 1);
        }
    }
}
