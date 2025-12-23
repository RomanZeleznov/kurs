using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class PlayerComputer : Player
    {
        private enum State { FindingBasePoint, FindingDirection, Shooting }

        private readonly Vector rightDirection = new Vector(1, 0);
        private const int sleepTime = 200;

        private Vector basePoint, direction;
        private State state;

        private int indent = 0;

        public PlayerComputer(Field myField, Field enemyField, string name) : base(myField, enemyField, name)
        {
            state = State.FindingBasePoint;
        }

        public override void MakeMove()
        {
            if (state == State.FindingBasePoint)
                FindBasePoint();

            if (state == State.FindingDirection)
                FindDirectionPoint();

            if (state == State.Shooting)
                ShootToShip();
        }
        public override void ArrangeShips()
        {
            MyField.Clear();

            Random rand = new Random();
            Vector[] directions = new Vector[] { new Vector(1, 0), new Vector(0, 1), new Vector(-1, 0), new Vector(0, -1) };
            do
            {
                Vector pos = new Vector(rand.Next() % MyField.Size, (rand.Next() + 100) % MyField.Size);
                Vector dir = directions[rand.Next() % directions.Length];

                MyField.AddShip(new ArmoredShip(pos, dir));
            } while (MyField.GetShipCount(Ship.MaxLength) == 0);

            for (int i = 1; i < Ship.MaxLength; i++)
            {
                do
                {
                    Vector pos = new Vector(rand.Next() % MyField.Size, (rand.Next() + 100) % MyField.Size);
                    Vector dir = directions[rand.Next() % directions.Length];

                    MyField.AddShip(new Ship(pos, dir, i));
                } while (MyField.GetShipCount(i) < Ship.MaxLength - i + 1);
            }

            DisplayEvent();
        }
        private void FindBasePoint()
        {
            Thread.Sleep(sleepTime);

            Random rand = new Random();
            Cell cell;

            do
            {
                basePoint = new Vector(rand.Next() % EnemyField.Size, (rand.Next() + 100) % EnemyField.Size);

                cell = EnemyField.GetCellByPosition(basePoint);

            } while (cell != null && !cell.IsShootable());


            if (EnemyField.Shot(basePoint))
            {
                state = State.FindingDirection;
                direction = rightDirection;
            }
            DisplayEvent();
        }
        private void FindDirectionPoint()
        {
            Thread.Sleep(sleepTime);

            Cell cell = EnemyField.GetCellByPosition(basePoint + direction);

            while (cell == null || !cell.IsShootable())
            {
                direction = Vector.RotateAt90(direction);

                if (direction.X == rightDirection.X && direction.Y == rightDirection.Y)
                {

                    state = State.FindingBasePoint;
                    return;
                }

                cell = EnemyField.GetCellByPosition(basePoint + direction);
            }

            if (EnemyField.Shot(cell.Position))
            {
                state = State.Shooting;
                indent = 2;
            }
            DisplayEvent();
        }
        private void ShootToShip()
        {
            Cell cell = EnemyField.GetCellByPosition(basePoint + direction * indent);

            while (cell != null && cell.IsShootable() && EnemyField.Shot(cell.Position))
            {
                Thread.Sleep(sleepTime);

                DisplayEvent();

                indent += indent < 0 ? -1 : 1;
                cell = EnemyField.GetCellByPosition(basePoint + direction * indent);
            }

            if (indent > 0)
                indent = -1;
            else
            {
                state = State.FindingBasePoint;
                MakeMove();
            }
        }

    }
}
