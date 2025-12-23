using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public abstract class Player
    {
        public delegate void DisplayBehaviour();
        public Field MyField { get; private set; }
        public Field EnemyField { get; private set; }
        public string Name { get; private set; }
        public DisplayBehaviour DisplayEvent { get; set; }

        public Player(Field myField, Field enemyField, string name)
        {
            MyField = myField;
            EnemyField = enemyField;
            Name = name;
        }

        public abstract void MakeMove();
        public abstract void ArrangeShips();
    }
}
