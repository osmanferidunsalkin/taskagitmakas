namespace TasKagitMakasOyunu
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
            cmbSecim = new ComboBox();
            btnSecim = new Button();
            SuspendLayout();
            // 
            // cmbSecim
            // 
            cmbSecim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSecim.FormattingEnabled = true;
            cmbSecim.Items.AddRange(new object[] { "Taş", "Kağıt", "Makas" });
            cmbSecim.Location = new Point(58, 58);
            cmbSecim.Margin = new Padding(4, 3, 4, 3);
            cmbSecim.Name = "cmbSecim";
            cmbSecim.Size = new Size(140, 23);
            cmbSecim.TabIndex = 0;
            // 
            // btnSecim
            // 
            btnSecim.Location = new Point(58, 115);
            btnSecim.Margin = new Padding(4, 3, 4, 3);
            btnSecim.Name = "btnSecim";
            btnSecim.Size = new Size(88, 27);
            btnSecim.TabIndex = 1;
            btnSecim.Text = "Seçimi Yap";
            btnSecim.UseVisualStyleBackColor = true;
            btnSecim.Click += btnSecim_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(257, 208);
            Controls.Add(btnSecim);
            Controls.Add(cmbSecim);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taş Kağıt Makas Oyunu";
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSecim;
        private System.Windows.Forms.Button btnSecim;
    }
}
