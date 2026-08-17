namespace WinFormsApp1
{
    partial class ManagementForm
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
            tablicaDannih = new DataGridView();
            viborTablici = new ComboBox();
            knopkaDobavit = new Button();
            knopkaRedaktirovat = new Button();
            knopkaUdalit = new Button();
            knopkaObnovit = new Button();
            ((System.ComponentModel.ISupportInitialize)tablicaDannih).BeginInit();
            SuspendLayout();
            // 
            // tablicaDannih
            // 
            tablicaDannih.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablicaDannih.Location = new Point(11, 63);
            tablicaDannih.Margin = new Padding(3, 4, 3, 4);
            tablicaDannih.Name = "tablicaDannih";
            tablicaDannih.RowHeadersWidth = 51;
            tablicaDannih.RowTemplate.Height = 24;
            tablicaDannih.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablicaDannih.Size = new Size(1112, 437);
            tablicaDannih.TabIndex = 0;
            // 
            // viborTablici
            // 
            viborTablici.DropDownStyle = ComboBoxStyle.DropDownList;
            viborTablici.FormattingEnabled = true;
            viborTablici.Items.AddRange(new object[] { "Сотрудники", "Отделы", "Должности", "Вакансии", "Кадровые изменения" });
            viborTablici.Location = new Point(11, 15);
            viborTablici.Margin = new Padding(3, 4, 3, 4);
            viborTablici.Name = "viborTablici";
            viborTablici.Size = new Size(150, 28);
            viborTablici.TabIndex = 1;
            viborTablici.SelectedIndexChanged += ViborTablici_SelectedIndexChanged;
            // 
            // knopkaDobavit
            // 
            knopkaDobavit.Location = new Point(169, 15);
            knopkaDobavit.Margin = new Padding(3, 4, 3, 4);
            knopkaDobavit.Name = "knopkaDobavit";
            knopkaDobavit.Size = new Size(118, 39);
            knopkaDobavit.TabIndex = 2;
            knopkaDobavit.Text = "Добавить";
            knopkaDobavit.UseVisualStyleBackColor = true;
            knopkaDobavit.Click += KnopkaDobavit_Click;
            // 
            // knopkaRedaktirovat
            // 
            knopkaRedaktirovat.Location = new Point(294, 15);
            knopkaRedaktirovat.Margin = new Padding(3, 4, 3, 4);
            knopkaRedaktirovat.Name = "knopkaRedaktirovat";
            knopkaRedaktirovat.Size = new Size(107, 39);
            knopkaRedaktirovat.TabIndex = 3;
            knopkaRedaktirovat.Text = "Изменить";
            knopkaRedaktirovat.UseVisualStyleBackColor = true;
            knopkaRedaktirovat.Click += KnopkaRedaktirovat_Click;
            // 
            // knopkaUdalit
            // 
            knopkaUdalit.Location = new Point(408, 13);
            knopkaUdalit.Margin = new Padding(3, 4, 3, 4);
            knopkaUdalit.Name = "knopkaUdalit";
            knopkaUdalit.Size = new Size(115, 40);
            knopkaUdalit.TabIndex = 4;
            knopkaUdalit.Text = "Удалить";
            knopkaUdalit.UseVisualStyleBackColor = true;
            knopkaUdalit.Click += KnopkaUdalit_Click;
            // 
            // knopkaObnovit
            // 
            knopkaObnovit.Location = new Point(530, 13);
            knopkaObnovit.Margin = new Padding(3, 4, 3, 4);
            knopkaObnovit.Name = "knopkaObnovit";
            knopkaObnovit.Size = new Size(121, 40);
            knopkaObnovit.TabIndex = 5;
            knopkaObnovit.Text = "Обновить";
            knopkaObnovit.UseVisualStyleBackColor = true;
            knopkaObnovit.Click += KnopkaObnovit_Click;
            // 
            // ManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 525);
            Controls.Add(knopkaObnovit);
            Controls.Add(knopkaUdalit);
            Controls.Add(knopkaRedaktirovat);
            Controls.Add(knopkaDobavit);
            Controls.Add(viborTablici);
            Controls.Add(tablicaDannih);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление данными";
            ((System.ComponentModel.ISupportInitialize)tablicaDannih).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView tablicaDannih;
        private System.Windows.Forms.ComboBox viborTablici;
        private System.Windows.Forms.Button knopkaDobavit;
        private System.Windows.Forms.Button knopkaRedaktirovat;
        private System.Windows.Forms.Button knopkaUdalit;
        private System.Windows.Forms.Button knopkaObnovit;
    }
}