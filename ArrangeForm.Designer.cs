namespace SeaBattle
{
    partial class ArrangeForm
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
            fieldBox = new PictureBox();
            buttonRotate = new Button();
            buttonPlay = new Button();
            ((System.ComponentModel.ISupportInitialize)fieldBox).BeginInit();
            SuspendLayout();
            // 
            // fieldBox
            // 
            fieldBox.Location = new Point(12, 12);
            fieldBox.Name = "fieldBox";
            fieldBox.Size = new Size(450, 450);
            fieldBox.TabIndex = 1;
            fieldBox.TabStop = false;
            fieldBox.MouseClick += fieldBox_MouseClick;
            // 
            // buttonRotate
            // 
            buttonRotate.Location = new Point(480, 63);
            buttonRotate.Name = "buttonRotate";
            buttonRotate.Size = new Size(111, 46);
            buttonRotate.TabIndex = 2;
            buttonRotate.Text = "Повернуть";
            buttonRotate.UseVisualStyleBackColor = true;
            buttonRotate.Click += buttonRotate_Click;
            // 
            // buttonPlay
            // 
            buttonPlay.Location = new Point(480, 358);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new Size(111, 45);
            buttonPlay.TabIndex = 3;
            buttonPlay.Text = "В бой!";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // ArrangeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(612, 471);
            Controls.Add(buttonPlay);
            Controls.Add(buttonRotate);
            Controls.Add(fieldBox);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ArrangeForm";
            ShowIcon = false;
            Load += ArrangeForm_Load;
            ((System.ComponentModel.ISupportInitialize)fieldBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox fieldBox;
        private Button buttonRotate;
        private Button buttonPlay;
    }
}