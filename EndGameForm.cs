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
    public partial class EndGameForm : Form
    {
        public bool IsNewGame { get; private set; }
        public EndGameForm(Player winner)
        {
            InitializeComponent();
            labelWinner.Text = winner.Name;
            IsNewGame = false;
        }

        private void buttonNewGame_Click(object sender, EventArgs e)
        {
            IsNewGame = true;
            Close();
        }
    }
}
