using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class Cell
    {
        public enum Condition
        {
            NotClicked, Clicked, Ship, ArmoredShip, Damaged, Destroyed
        }
        public Vector Position { get; private set; }
        public Vector[] Polygon { get; private set; }
        public Condition Status { get; set; }
        public bool IsCircled { get; set; }

        public Cell(Vector position)
        {
            Position = position;
            IsCircled = false;
            Status = Condition.NotClicked;
            SetPolygonSquare();
        }

        public void SetPolygonSquare()
        {
            Polygon = new Vector[] { new Vector(0, 0), new Vector(2, 0), new Vector(2, 2), new Vector(0, 2) };
        }
        public void SetPolygonTriangle(Vector direction)
        {
            if (direction.X == 1 && direction.Y == 0)
            {
                Polygon = new Vector[] { new Vector(0, 0), new Vector(2, 1), new Vector(0, 2) };
            }
            if (direction.X == 0 && direction.Y == 1)
            {
                Polygon = new Vector[] { new Vector(0, 0), new Vector(2, 0), new Vector(1, 2) };
            }
            if (direction.X == -1 && direction.Y == 0)
            {
                Polygon = new Vector[] { new Vector(0, 1), new Vector(2, 0), new Vector(2, 2) };
            }
            if (direction.X == 0 && direction.Y == -1)
            {
                Polygon = new Vector[] { new Vector(1, 0), new Vector(2, 2), new Vector(0, 2) };
            }
        }

        public bool IsShootable() => !(Status == Condition.Clicked || Status == Condition.Destroyed);

    }
}
