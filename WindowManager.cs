using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    internal static class WindowManager
    {

        private static Dictionary<Cell.Condition, Brush> brushes = new Dictionary<Cell.Condition, Brush>()
        {
            { Cell.Condition.NotClicked, Brushes.LightGray },
            { Cell.Condition.Clicked, Brushes.White },
            { Cell.Condition.Ship, Brushes.Blue },
            { Cell.Condition.ArmoredShip, Brushes.Brown},
            { Cell.Condition.Damaged, Brushes.IndianRed },
            { Cell.Condition.Destroyed, Brushes.IndianRed },
        };

        public static void DrawField(Field field, PictureBox pictureBox, bool isShow)
        {
            int size = pictureBox.Width / field.Size;

            pictureBox.Image = new Bitmap(pictureBox.Width, pictureBox.Height);

            Graphics graph = Graphics.FromImage(pictureBox.Image);

            foreach (Cell cell in field.Cells)
            {

                graph.FillRectangle(Brushes.LightGray, new Rectangle(cell.Position.X * size, cell.Position.Y * size, size, size));

                Brush brush = brushes[cell.Status];
                if (!isShow && (cell.Status == Cell.Condition.Ship || cell.Status == Cell.Condition.ArmoredShip))
                    brush = brushes[Cell.Condition.NotClicked];

                List<Point> polygon = new List<Point>();

                foreach (Vector v in cell.Polygon)
                    polygon.Add(new Point((int)((cell.Position.X + (float)v.X / 2) * size),
                        (int)((cell.Position.Y + (float)v.Y / 2) * size)));

                graph.FillPolygon(brush, polygon.ToArray());

                if (cell.Status == Cell.Condition.Destroyed)
                {
                    Pen pen = new Pen(Brushes.Red, 5f);
                    graph.DrawLine(pen,
                        new Point(cell.Position.X * size, cell.Position.Y * size),
                        new Point((cell.Position.X + 1) * size, (cell.Position.Y + 1) * size));

                    graph.DrawLine(pen, new Point((cell.Position.X + 1) * size, cell.Position.Y * size),
                        new Point(cell.Position.X * size, (cell.Position.Y + 1) * size));
                }
            }


            foreach (Cell cell in field.Cells)
                graph.DrawRectangle(Pens.Black, new Rectangle(cell.Position.X * size, cell.Position.Y * size, size, size));

            foreach (Cell cell in field.Cells)
            {
                if (cell.IsCircled)
                    graph.DrawRectangle(new Pen(Brushes.Red, 2f), new Rectangle(cell.Position.X * size, cell.Position.Y * size, size, size));
            }
        }
        public static Vector GetCell(Field field, PictureBox pictureBox, int x, int y)
        {
            int cellX = x / (pictureBox.Width / field.Size);
            int cellY = y / (pictureBox.Height / field.Size);
            return new Vector(cellX, cellY);
        }


    }
}
