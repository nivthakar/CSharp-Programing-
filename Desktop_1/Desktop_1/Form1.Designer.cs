namespace Desktop_1
{
    partial class Form1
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
            this.Nirav = new System.Windows.Forms.Button();
            this.Btn_Click = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Nirav
            // 
            this.Nirav.BackColor = System.Drawing.SystemColors.Desktop;
            this.Nirav.ForeColor = System.Drawing.Color.Salmon;
            this.Nirav.Location = new System.Drawing.Point(277, 99);
            this.Nirav.Name = "Nirav";
            this.Nirav.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Nirav.Size = new System.Drawing.Size(75, 23);
            this.Nirav.TabIndex = 0;
            this.Nirav.Text = "Click Me";
            this.Nirav.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Nirav.UseVisualStyleBackColor = false;
            this.Nirav.Click += new System.EventHandler(this.btnClick_Click);
            // 
            // Btn_Click
            // 
            this.Btn_Click.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.Btn_Click.Location = new System.Drawing.Point(317, 170);
            this.Btn_Click.Name = "Btn_Click";
            this.Btn_Click.Size = new System.Drawing.Size(164, 53);
            this.Btn_Click.TabIndex = 1;
            this.Btn_Click.Text = "Submit";
            this.Btn_Click.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(810, 450);
            this.Controls.Add(this.Btn_Click);
            this.Controls.Add(this.Nirav);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Nirav;
        private System.Windows.Forms.Button Btn_Click;
    }
}

