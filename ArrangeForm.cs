using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeaBattle
{
    public partial class ArrangeForm : Form
    {
        public bool IsArranged { get; private set; } = false;
        private Field field;
        public ArrangeForm(Field field)
        {
            InitializeComponent();
            this.field = field;

        }
        private void ArrangeForm_Load(object sender, EventArgs e)
        {
            WindowManager.DrawField(field, fieldBox, true);
        }
        private void fieldBox_MouseClick(object sender, MouseEventArgs e)
        {
            Vector v = WindowManager.GetCell(field, fieldBox, e.X, e.Y);

            Cell cell = field.GetCellByPosition(v);

            if (field.SelectedShip != null)
            {
                field.MoveSelectedShip(v);
                field.RemoveSelected();
                field.SetSelectedShip(null);
            }
            else
            {
                field.SetSelectedShip(field.GetShipByPosition(v));
            }

            WindowManager.DrawField(field, fieldBox, true);
        }

        private void buttonRotate_Click(object sender, EventArgs e)
        {

            field.RotateSelectedShip();
            WindowManager.DrawField(field, fieldBox, true);
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            IsArranged = true;
            field.RemoveSelected();
            Close();
        }
    }
}
