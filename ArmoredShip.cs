using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class ArmoredShip : Ship
    {
        private int armor = 4;

        public ArmoredShip(Vector position, Vector direction) : base(position, direction, Ship.MaxLength)
        { }

        public override void TakeDamage()
        {
            if (armor != 0)
                armor--;
            else
                hp--;
        }
    }
}
