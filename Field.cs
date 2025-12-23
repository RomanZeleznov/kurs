using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class Field
    {
        public List<Cell> Cells { get; private set; }
        public Ship SelectedShip { get; private set; }
        public int Size { get; private set; }

        private List<Ship> ships;
        private int notDestroyedShipCount;

        public Field(int size)
        {
            Size = size;
            notDestroyedShipCount = 0;

            Cells = new List<Cell>();
            ships = new List<Ship>();

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                    Cells.Add(new Cell(new Vector(x, y)));
            }
        }

        public void SetSelectedShip(Ship ship)
        {
            RemoveSelected();

            SelectedShip = ship;
            if (ship != null)
                EncircleSelectedShip();

        }
        public void AddShip(Ship ship)
        {
            if (!IsCorrectShipPosition(ship))
                return;

            ships.Add(ship);
            notDestroyedShipCount++;
            CompileCells();
        }
        public void MoveSelectedShip(Vector position)
        {
            if (SelectedShip == null)
                return;

            Vector oldPosition = SelectedShip.Position;
            SelectedShip.Position = position;

            if (IsCorrectShipPosition(SelectedShip))
                CompileCells();
            else
                SelectedShip.Position = oldPosition;
        }
        public void RotateSelectedShip()
        {
            if (SelectedShip == null)
                return;

            do
            {
                SelectedShip.Direction = Vector.RotateAt90(SelectedShip.Direction);
            } while (!IsCorrectShipPosition(SelectedShip));

            CompileCells();
            RemoveSelected();
            EncircleSelectedShip();
        }
        public bool Shot(Vector point)
        {
            Cell cell = GetCellByPosition(point);

            Ship ship = GetShipByPosition(point);

            if (ship == null)
            {
                cell.Status = Cell.Condition.Clicked;
                return false;
            }
            ship.TakeDamage();

            if (cell.Status == Cell.Condition.ArmoredShip)
            {
                cell.Status = Cell.Condition.Damaged;
                return false;
            }

            cell.Status = Cell.Condition.Destroyed;

            if (ship.IsDestroyed())
            {
                notDestroyedShipCount--;
                ClickNearCells(ship);
            }

            return true;
        }

        public bool IsAllShipsDestroyed() => notDestroyedShipCount == 0;

        public Cell GetCellByPosition(Vector position) =>
        Cells.FirstOrDefault(c => c.Position.X == position.X && c.Position.Y == position.Y);

        public Ship GetShipByPosition(Vector position)
        {
            Cell cell = GetCellByPosition(position);

            if (cell != null)
                return ships.FirstOrDefault(s => IsCellInsideShip(cell, s));

            return null;
        }
        public int GetShipCount(int length) =>
        ships.Count(s => s.Length == length && !s.IsDestroyed());
        public void RemoveSelected()
        {
            foreach (Cell cell in Cells)
                cell.IsCircled = false;

        }
        public void Clear()
        {
            ships.Clear();
            CompileCells();
        }
        private bool IsCellInsideShip(Cell cell, Ship ship)
        {
            foreach (Vector point in GetShipCells(ship))
                if (point.X == cell.Position.X && point.Y == cell.Position.Y)
                    return true;

            return false;
        }
        private bool IsCellNearShip(Cell cell, Ship ship)
        {

            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    Cell c = GetCellByPosition(cell.Position + new Vector(x, y));
                    if (c == null)
                        continue;
                    if (IsCellInsideShip(c, ship))
                        return true;
                }
            return false;

        }
        private bool IsCorrectShipPosition(Ship ship)
        {
            foreach (Vector point in GetShipCells(ship))
            {
                Cell cell = GetCellByPosition(point);

                if (cell == null)
                    return false;

                foreach (Ship s in ships)
                {
                    if (s == ship)
                        continue;
                    if (IsCellNearShip(cell, s))
                        return false;
                }
            }
            return true;
        }
        private List<Vector> GetShipCells(Ship ship)
        {
            List<Vector> cells = new List<Vector>();
            for (int i = 0; i < ship.Length; i++)
                cells.Add(ship.Position + ship.Direction * i);
            return cells;
        }

        private void ClickNearCells(Ship ship)
        {
            foreach (Cell cell in Cells)
                if (cell.Status == Cell.Condition.NotClicked && IsCellNearShip(cell, ship))
                    cell.Status = Cell.Condition.Clicked;
        }
        private void EncircleSelectedShip()
        {
            foreach (Vector point in GetShipCells(SelectedShip))
                GetCellByPosition(point).IsCircled = true;
        }
        private void CompileCells()
        {
            foreach (Cell cell in Cells)
            {
                cell.Status = Cell.Condition.NotClicked;
                cell.SetPolygonSquare();
            }
            foreach (Ship s in ships)
            {
                for (int i = 0; i < s.Length; i++)
                {
                    Cell cell = GetCellByPosition(s.Position + s.Direction * i);

                    if (s.GetType() == typeof(ArmoredShip))
                        cell.Status = Cell.Condition.ArmoredShip;
                    else
                        cell.Status = Cell.Condition.Ship;
                }

                GetCellByPosition(s.Position + s.Direction * (s.Length - 1)).SetPolygonTriangle(s.Direction);
            }
        }

    }
}
