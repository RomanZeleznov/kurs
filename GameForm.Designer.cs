namespace SeaBattle
{
    partial class GameForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            leftFieldBox = new PictureBox();
            rightFieldBox = new PictureBox();
            menuStrip1 = new MenuStrip();
            buttonNewGame = new ToolStripMenuItem();
            labelLeftBattleships = new Label();
            labelLeftCruisers = new Label();
            labelLeftDestroyers = new Label();
            labelLeftBoats = new Label();
            labelRightBoats = new Label();
            labelRightDestroyers = new Label();
            labelRightCruisers = new Label();
            labelRightBattleships = new Label();
            ((System.ComponentModel.ISupportInitialize)leftFieldBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightFieldBox).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // leftFieldBox
            // 
            leftFieldBox.Location = new Point(144, 31);
            leftFieldBox.Name = "leftFieldBox";
            leftFieldBox.Size = new Size(450, 450);
            leftFieldBox.TabIndex = 0;
            leftFieldBox.TabStop = false;
            // 
            // rightFieldBox
            // 
            rightFieldBox.Location = new Point(614, 31);
            rightFieldBox.Name = "rightFieldBox";
            rightFieldBox.Size = new Size(450, 450);
            rightFieldBox.TabIndex = 1;
            rightFieldBox.TabStop = false;
            rightFieldBox.MouseClick += rightFieldBox_MouseClick;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { buttonNewGame });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1217, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // buttonNewGame
            // 
            buttonNewGame.Name = "buttonNewGame";
            buttonNewGame.Size = new Size(103, 24);
            buttonNewGame.Text = "Новая игра";
            buttonNewGame.Click += buttonNewGame_Click;
            // 
            // labelLeftBattleships
            // 
            labelLeftBattleships.AutoSize = true;
            labelLeftBattleships.Location = new Point(12, 111);
            labelLeftBattleships.Name = "labelLeftBattleships";
            labelLeftBattleships.Size = new Size(80, 20);
            labelLeftBattleships.TabIndex = 4;
            labelLeftBattleships.Text = "Линкоры: ";
            // 
            // labelLeftCruisers
            // 
            labelLeftCruisers.AutoSize = true;
            labelLeftCruisers.Location = new Point(12, 148);
            labelLeftCruisers.Name = "labelLeftCruisers";
            labelLeftCruisers.Size = new Size(86, 20);
            labelLeftCruisers.TabIndex = 5;
            labelLeftCruisers.Text = "Крейсеры: ";
            // 
            // labelLeftDestroyers
            // 
            labelLeftDestroyers.AutoSize = true;
            labelLeftDestroyers.Location = new Point(12, 188);
            labelLeftDestroyers.Name = "labelLeftDestroyers";
            labelLeftDestroyers.Size = new Size(81, 20);
            labelLeftDestroyers.TabIndex = 6;
            labelLeftDestroyers.Text = "Эсминцы: ";
            // 
            // labelLeftBoats
            // 
            labelLeftBoats.AutoSize = true;
            labelLeftBoats.Location = new Point(12, 227);
            labelLeftBoats.Name = "labelLeftBoats";
            labelLeftBoats.Size = new Size(64, 20);
            labelLeftBoats.TabIndex = 7;
            labelLeftBoats.Text = "Катера: ";
            // 
            // labelRightBoats
            // 
            labelRightBoats.AutoSize = true;
            labelRightBoats.Location = new Point(1092, 227);
            labelRightBoats.Name = "labelRightBoats";
            labelRightBoats.Size = new Size(64, 20);
            labelRightBoats.TabIndex = 11;
            labelRightBoats.Text = "Катера: ";
            // 
            // labelRightDestroyers
            // 
            labelRightDestroyers.AutoSize = true;
            labelRightDestroyers.Location = new Point(1092, 188);
            labelRightDestroyers.Name = "labelRightDestroyers";
            labelRightDestroyers.Size = new Size(81, 20);
            labelRightDestroyers.TabIndex = 10;
            labelRightDestroyers.Text = "Эсминцы: ";
            // 
            // labelRightCruisers
            // 
            labelRightCruisers.AutoSize = true;
            labelRightCruisers.Location = new Point(1092, 148);
            labelRightCruisers.Name = "labelRightCruisers";
            labelRightCruisers.Size = new Size(86, 20);
            labelRightCruisers.TabIndex = 9;
            labelRightCruisers.Text = "Крейсеры: ";
            // 
            // labelRightBattleships
            // 
            labelRightBattleships.AutoSize = true;
            labelRightBattleships.Location = new Point(1092, 111);
            labelRightBattleships.Name = "labelRightBattleships";
            labelRightBattleships.Size = new Size(80, 20);
            labelRightBattleships.TabIndex = 8;
            labelRightBattleships.Text = "Линкоры: ";
            // 
            // GameForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1217, 503);
            Controls.Add(labelRightBoats);
            Controls.Add(labelRightDestroyers);
            Controls.Add(labelRightCruisers);
            Controls.Add(labelRightBattleships);
            Controls.Add(labelLeftBoats);
            Controls.Add(labelLeftDestroyers);
            Controls.Add(labelLeftCruisers);
            Controls.Add(labelLeftBattleships);
            Controls.Add(rightFieldBox);
            Controls.Add(leftFieldBox);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "GameForm";
            Text = "Морской бой";
            Load += GameForm_Load;
            ((System.ComponentModel.ISupportInitialize)leftFieldBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightFieldBox).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox leftFieldBox;
        private PictureBox rightFieldBox;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem buttonNewGame;
        private Label labelLeftBattleships;
        private Label labelLeftCruisers;
        private Label labelLeftDestroyers;
        private Label labelLeftBoats;
        private Label labelRightBoats;
        private Label labelRightDestroyers;
        private Label labelRightCruisers;
        private Label labelRightBattleships;
    }
}
