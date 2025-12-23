using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class PlayerHuman : Player
    {
        private ManualResetEvent waitHandle;
        private Vector shootingPoint;

        public delegate void Arrange();
        public Arrange ArrangeEvent;

        private bool isMakingMove;
        public PlayerHuman(Field myField, Field enemyField, string name) : base(myField, enemyField, name)
        {
            isMakingMove = false;
            waitHandle = new ManualResetEvent(false);
        }
        public override void MakeMove()
        {
            isMakingMove = true;

            while (isMakingMove)
            {
                waitHandle.WaitOne();
                waitHandle.Reset();

                Cell cell = EnemyField.GetCellByPosition(shootingPoint);

                if (cell != null && cell.IsShootable())
                    isMakingMove = EnemyField.Shot(shootingPoint);


                DisplayEvent();
            }
            isMakingMove = false;
        }

        public override void ArrangeShips()
        {
            ArrangeEvent();
            DisplayEvent();
        }
        public void Shot(Vector point)
        {
            if (isMakingMove)
            {
                waitHandle.Set();
                shootingPoint = point;
            }
        }
    }
}
