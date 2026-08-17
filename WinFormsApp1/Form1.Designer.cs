namespace WinFormsApp1
{
    partial class Form1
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            knopkaUpravlenie = new Button();
            knopkaOtchety = new Button();
            knopkaVihod = new Button();
            zagolovok = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // knopkaUpravlenie
            // 
            knopkaUpravlenie.Location = new Point(24, 67);
            knopkaUpravlenie.Margin = new Padding(3, 4, 3, 4);
            knopkaUpravlenie.Name = "knopkaUpravlenie";
            knopkaUpravlenie.Size = new Size(344, 49);
            knopkaUpravlenie.TabIndex = 1;
            knopkaUpravlenie.Text = "Управление";
            knopkaUpravlenie.UseVisualStyleBackColor = true;
            knopkaUpravlenie.Click += KnopkaUpravlenie_Click;
            // 
            // knopkaOtchety
            // 
            knopkaOtchety.Location = new Point(24, 124);
            knopkaOtchety.Margin = new Padding(3, 4, 3, 4);
            knopkaOtchety.Name = "knopkaOtchety";
            knopkaOtchety.Size = new Size(344, 49);
            knopkaOtchety.TabIndex = 2;
            knopkaOtchety.Text = "Отчеты";
            knopkaOtchety.UseVisualStyleBackColor = true;
            knopkaOtchety.Click += KnopkaOtchety_Click;
            // 
            // knopkaVihod
            // 
            knopkaVihod.Location = new Point(24, 374);
            knopkaVihod.Margin = new Padding(3, 4, 3, 4);
            knopkaVihod.Name = "knopkaVihod";
            knopkaVihod.Size = new Size(64, 37);
            knopkaVihod.TabIndex = 3;
            knopkaVihod.Text = "Выход";
            knopkaVihod.UseVisualStyleBackColor = true;
            knopkaVihod.Click += KnopkaVihod_Click;
            // 
            // zagolovok
            // 
            zagolovok.AutoSize = true;
            zagolovok.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            zagolovok.Location = new Point(14, 22);
            zagolovok.Name = "zagolovok";
            zagolovok.Size = new Size(365, 31);
            zagolovok.TabIndex = 0;
            zagolovok.Text = "Система учета персонала";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(316, 377);
            label1.Name = "label1";
            label1.Size = new Size(41, 27);
            label1.TabIndex = 4;
            label1.Text = "info";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 437);
            Controls.Add(label1);
            Controls.Add(knopkaVihod);
            Controls.Add(knopkaOtchety);
            Controls.Add(knopkaUpravlenie);
            Controls.Add(zagolovok);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Главное меню";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button knopkaUpravlenie;
        private System.Windows.Forms.Button knopkaOtchety;
        private System.Windows.Forms.Button knopkaVihod;
        private System.Windows.Forms.Label zagolovok;
        private Label label1;
    }
}
