using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class Ship
    {
        public static readonly int MaxLength = 4;
        public Vector Position { get; set; }
        public Vector Direction { get; set; }
        public int Length { get; private set; }


        protected int hp;

        public Ship(Vector position, Vector direction, int length)
        {
            Position = position;
            Direction = direction;
            Length = length;
            hp = length;
        }

        public virtual void TakeDamage() => hp--;
        public bool IsDestroyed() => hp == 0;

    }
}
