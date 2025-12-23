
namespace SeaBattle
{
    public partial class GameForm : Form
    {
        private const int FieldSize = 10;

        private GameManager gameManager;
        private PlayerHuman user;

        public GameForm()
        {
            InitializeComponent();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            gameManager = new GameManager();

            gameManager.EndGameEvent = EndGame;

            user = new PlayerHuman(new Field(FieldSize), new Field(FieldSize), "Пользователь");
            user.ArrangeEvent = OpenArrangeForm;
            user.DisplayEvent = UpdateFormData;

            PlayerComputer pc = new PlayerComputer(user.EnemyField, user.MyField, "Компьютер");
            pc.DisplayEvent = UpdateFormData;

            gameManager.AddPlayer(user);
            gameManager.AddPlayer(pc);

            gameManager.StartGame();
        }
        private void rightFieldBox_MouseClick(object sender, MouseEventArgs e)
        {
            user.Shot(WindowManager.GetCell(user.EnemyField, rightFieldBox, e.X, e.Y));
        }
        private void buttonNewGame_Click(object sender, EventArgs e)
        {
            gameManager.StartGame();
        }

        private void OpenArrangeForm()
        {
            user.MyField.Clear();

            user.MyField.AddShip(new ArmoredShip(new Vector(0, 0), new Vector(0, 1)));
            user.MyField.AddShip(new Ship(new Vector(2, 0), new Vector(0, 1), 3));
            user.MyField.AddShip(new Ship(new Vector(4, 0), new Vector(0, 1), 3));
            user.MyField.AddShip(new Ship(new Vector(2, 4), new Vector(1, 0), 2));
            user.MyField.AddShip(new Ship(new Vector(5, 4), new Vector(1, 0), 2));
            user.MyField.AddShip(new Ship(new Vector(8, 4), new Vector(1, 0), 2));
            user.MyField.AddShip(new Ship(new Vector(6, 0), new Vector(1, 0), 1));
            user.MyField.AddShip(new Ship(new Vector(8, 0), new Vector(1, 0), 1));
            user.MyField.AddShip(new Ship(new Vector(6, 2), new Vector(1, 0), 1));
            user.MyField.AddShip(new Ship(new Vector(8, 2), new Vector(1, 0), 1));

            Hide();

            ArrangeForm arrangeForm = new ArrangeForm(user.MyField);
            arrangeForm.ShowDialog();

            if (arrangeForm.IsArranged)
                Show();
            else
                Close();

        }
        private void UpdateFormData()
        {
            Invoke(() =>
            {
                labelLeftBattleships.Text = "Линкоры: " + user.MyField.GetShipCount(4).ToString();
                labelLeftDestroyers.Text = "Эсминцы: " + user.MyField.GetShipCount(3).ToString();
                labelLeftCruisers.Text = "Крейсеры: " + user.MyField.GetShipCount(2).ToString();
                labelLeftBoats.Text = "Катера: " + user.MyField.GetShipCount(1).ToString();

                labelRightBattleships.Text = "Линкоры: " + user.EnemyField.GetShipCount(4).ToString();
                labelRightDestroyers.Text = "Эсминцы: " + user.EnemyField.GetShipCount(3).ToString();
                labelRightCruisers.Text = "Крейсеры: " + user.EnemyField.GetShipCount(2).ToString();
                labelRightBoats.Text = "Катера: " + user.EnemyField.GetShipCount(1).ToString();

                WindowManager.DrawField(user.MyField, leftFieldBox, true);
                WindowManager.DrawField(user.EnemyField, rightFieldBox, false);
            });
        }
        private void EndGame(Player winner)
        {
            Invoke(() =>
            {
                Hide();

                EndGameForm form = new EndGameForm(winner);
                form.ShowDialog();

                if (!form.IsNewGame)
                    Close();

                Show();

                gameManager.StartGame();
            });
        }

    }
}
