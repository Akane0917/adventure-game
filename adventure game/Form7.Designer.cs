namespace adventure_game
{
    partial class Form7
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.thxTextBox = new System.Windows.Forms.TextBox();
            this.sayButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe Print", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(460, 72);
            this.label1.TabIndex = 0;
            this.label1.Text = "You were rescued  and managed to escape safely!!";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe Print", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(93, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(374, 54);
            this.label2.TabIndex = 1;
            this.label2.Text = "You should tell them \"Thank you\"";
            // 
            // thxTextBox
            // 
            this.thxTextBox.Location = new System.Drawing.Point(187, 256);
            this.thxTextBox.Name = "thxTextBox";
            this.thxTextBox.Size = new System.Drawing.Size(100, 22);
            this.thxTextBox.TabIndex = 2;
            this.thxTextBox.TextChanged += new System.EventHandler(this.thxTextBox_TextChanged);
            // 
            // sayButton
            // 
            this.sayButton.Font = new System.Drawing.Font("Segoe Print", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sayButton.Location = new System.Drawing.Point(181, 339);
            this.sayButton.Name = "sayButton";
            this.sayButton.Size = new System.Drawing.Size(106, 39);
            this.sayButton.TabIndex = 3;
            this.sayButton.Text = "Say";
            this.sayButton.UseVisualStyleBackColor = true;
            this.sayButton.Click += new System.EventHandler(this.sayButton_Click);
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(581, 455);
            this.Controls.Add(this.sayButton);
            this.Controls.Add(this.thxTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form7";
            this.Text = "Form7";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox thxTextBox;
        private System.Windows.Forms.Button sayButton;
    }
}