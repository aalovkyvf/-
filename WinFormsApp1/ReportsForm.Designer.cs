namespace WinFormsApp1
{
    partial class ReportsForm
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
            viborOtcheta = new ComboBox();
            viborParametra = new ComboBox();
            knopkaGenerirovat = new Button();
            tablicaOtcheta = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)tablicaOtcheta).BeginInit();
            SuspendLayout();
            // 
            // viborOtcheta
            // 
            viborOtcheta.DropDownStyle = ComboBoxStyle.DropDownList;
            viborOtcheta.FormattingEnabled = true;
            viborOtcheta.Items.AddRange(new object[] { "Сотрудники по отделам", "Сотрудники с высшим образованием", "Открытые вакансии", "Все сотрудники", "Кадровые изменения по типу", "Информация о сотруднике" });
            viborOtcheta.Location = new Point(11, 15);
            viborOtcheta.Margin = new Padding(3, 4, 3, 4);
            viborOtcheta.Name = "viborOtcheta";
            viborOtcheta.Size = new Size(201, 28);
            viborOtcheta.TabIndex = 0;
            viborOtcheta.SelectedIndexChanged += ViborOtcheta_SelectedIndexChanged;
            // 
            // viborParametra
            // 
            viborParametra.DropDownStyle = ComboBoxStyle.DropDownList;
            viborParametra.FormattingEnabled = true;
            viborParametra.Location = new Point(230, 15);
            viborParametra.Margin = new Padding(3, 4, 3, 4);
            viborParametra.Name = "viborParametra";
            viborParametra.Size = new Size(201, 28);
            viborParametra.TabIndex = 1;
            // 
            // knopkaGenerirovat
            // 
            knopkaGenerirovat.Location = new Point(450, 15);
            knopkaGenerirovat.Margin = new Padding(3, 4, 3, 4);
            knopkaGenerirovat.Name = "knopkaGenerirovat";
            knopkaGenerirovat.Size = new Size(190, 31);
            knopkaGenerirovat.TabIndex = 2;
            knopkaGenerirovat.Text = "Сформировать";
            knopkaGenerirovat.UseVisualStyleBackColor = true;
            knopkaGenerirovat.Click += KnopkaGenerirovat_Click;
            // 
            // tablicaOtcheta
            // 
            tablicaOtcheta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablicaOtcheta.Location = new Point(11, 63);
            tablicaOtcheta.Margin = new Padding(3, 4, 3, 4);
            tablicaOtcheta.Name = "tablicaOtcheta";
            tablicaOtcheta.RowHeadersWidth = 51;
            tablicaOtcheta.RowTemplate.Height = 24;
            tablicaOtcheta.Size = new Size(1345, 437);
            tablicaOtcheta.TabIndex = 3;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1368, 525);
            Controls.Add(tablicaOtcheta);
            Controls.Add(knopkaGenerirovat);
            Controls.Add(viborParametra);
            Controls.Add(viborOtcheta);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчеты";
            ((System.ComponentModel.ISupportInitialize)tablicaOtcheta).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox viborOtcheta;
        private System.Windows.Forms.ComboBox viborParametra;
        private System.Windows.Forms.Button knopkaGenerirovat;
        private System.Windows.Forms.DataGridView tablicaOtcheta;
    }
}