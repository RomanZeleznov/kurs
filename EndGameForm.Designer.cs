namespace SeaBattle
{
    partial class EndGameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            buttonNewGame = new Button();
            labelWinner = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(160, 9);
            label1.Name = "label1";
            label1.Size = new Size(181, 32);
            label1.TabIndex = 0;
            label1.Text = "Игра окончена";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(160, 76);
            label2.Name = "label2";
            label2.Size = new Size(152, 32);
            label2.TabIndex = 1;
            label2.Text = "Победитель:";
            // 
            // buttonNewGame
            // 
            buttonNewGame.Location = new Point(160, 184);
            buttonNewGame.Name = "buttonNewGame";
            buttonNewGame.Size = new Size(181, 52);
            buttonNewGame.TabIndex = 2;
            buttonNewGame.Text = "Новая игра";
            buttonNewGame.UseVisualStyleBackColor = true;
            buttonNewGame.Click += buttonNewGame_Click;
            // 
            // labelWinner
            // 
            labelWinner.AutoSize = true;
            labelWinner.Font = new Font("Segoe UI", 14F);
            labelWinner.Location = new Point(160, 126);
            labelWinner.Name = "labelWinner";
            labelWinner.Size = new Size(78, 32);
            labelWinner.TabIndex = 3;
            labelWinner.Text = "label2";
            // 
            // EndGameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 262);
            Controls.Add(labelWinner);
            Controls.Add(buttonNewGame);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "EndGameForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button buttonNewGame;
        private Label labelWinner;
    }
}