namespace ooplab5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.buttonCircle = new System.Windows.Forms.Button();
            this.buttonRhomb = new System.Windows.Forms.Button();
            this.buttonSquare = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonCircle
            // 
            this.buttonCircle.Location = new System.Drawing.Point(1, 2);
            this.buttonCircle.Name = "buttonCircle";
            this.buttonCircle.Size = new System.Drawing.Size(90, 25);
            this.buttonCircle.TabIndex = 0;
            this.buttonCircle.Text = "Коло";
            this.buttonCircle.UseVisualStyleBackColor = true;
            this.buttonCircle.Click += new System.EventHandler(this.buttonCircle_Click);
            // 
            // buttonRhomb
            // 
            this.buttonRhomb.Location = new System.Drawing.Point(193, 2);
            this.buttonRhomb.Name = "buttonRhomb";
            this.buttonRhomb.Size = new System.Drawing.Size(90, 25);
            this.buttonRhomb.TabIndex = 1;
            this.buttonRhomb.Text = "Ромб";
            this.buttonRhomb.UseVisualStyleBackColor = true;
            this.buttonRhomb.Click += new System.EventHandler(this.buttonRhomb_Click);
            // 
            // buttonSquare
            // 
            this.buttonSquare.Location = new System.Drawing.Point(97, 2);
            this.buttonSquare.Name = "buttonSquare";
            this.buttonSquare.Size = new System.Drawing.Size(90, 25);
            this.buttonSquare.TabIndex = 2;
            this.buttonSquare.Text = "Квадрат";
            this.buttonSquare.UseVisualStyleBackColor = true;
            this.buttonSquare.Click += new System.EventHandler(this.buttonSquare_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Controls.Add(this.buttonCircle);
            this.Controls.Add(this.buttonRhomb);
            this.Controls.Add(this.buttonSquare);
            this.Name = "Form1";
            this.Text = "Фігури";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonCircle;
        private System.Windows.Forms.Button buttonRhomb;
        private System.Windows.Forms.Button buttonSquare;
    }
}
