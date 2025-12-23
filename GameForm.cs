using System.Numerics;

namespace SeaBattle
{
    public partial class GameForm : Form
    {

        public GameForm()
        {
            InitializeComponent();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            Field field = new Field(5);
            field.AddShip(new ArmoredShip(new Vector(0, 0), new Vector(0, 1)));
            field.AddShip(new Ship(new Vector(0, 4), new Vector(1, 0), 2));
        }
        private void rightFieldBox_MouseClick(object sender, MouseEventArgs e)
        {
        }
        private void buttonNewGame_Click(object sender, EventArgs e)
        {
        }
    }
}
