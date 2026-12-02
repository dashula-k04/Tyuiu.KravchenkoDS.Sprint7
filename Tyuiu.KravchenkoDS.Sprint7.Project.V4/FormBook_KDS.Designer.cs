namespace Tyuiu.KravchenkoDS.Sprint7.Project.V4
{
    partial class FormBook_KDS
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
            labelAuthor_KDS = new Label();
            textBoxAuthor_KDS = new TextBox();
            labelTitle_KDS = new Label();
            textBoxTitle_KDS = new TextBox();
            labelYear_KDS = new Label();
            numericUpDownYear_KDS = new NumericUpDown();
            checkBoxIsNew_KDS = new CheckBox();
            labelPrice_KDS = new Label();
            numericUpDownPrice_KDS = new NumericUpDown();
            labelCopies_KDS = new Label();
            numericUpDownCopies_KDS = new NumericUpDown();
            buttonOk_KDS = new Button();
            buttonCancel_KDS = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear_KDS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice_KDS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCopies_KDS).BeginInit();
            SuspendLayout();
            // 
            // labelAuthor_KDS
            // 
            labelAuthor_KDS.AutoSize = true;
            labelAuthor_KDS.Location = new Point(28, 32);
            labelAuthor_KDS.Name = "labelAuthor_KDS";
            labelAuthor_KDS.Size = new Size(51, 20);
            labelAuthor_KDS.TabIndex = 0;
            labelAuthor_KDS.Text = "Автор";
            // 
            // textBoxAuthor_KDS
            // 
            textBoxAuthor_KDS.Location = new Point(130, 29);
            textBoxAuthor_KDS.Name = "textBoxAuthor_KDS";
            textBoxAuthor_KDS.Size = new Size(150, 27);
            textBoxAuthor_KDS.TabIndex = 1;
            // 
            // labelTitle_KDS
            // 
            labelTitle_KDS.AutoSize = true;
            labelTitle_KDS.Location = new Point(28, 66);
            labelTitle_KDS.Name = "labelTitle_KDS";
            labelTitle_KDS.Size = new Size(77, 20);
            labelTitle_KDS.TabIndex = 2;
            labelTitle_KDS.Text = "Название";
            // 
            // textBoxTitle_KDS
            // 
            textBoxTitle_KDS.Location = new Point(130, 66);
            textBoxTitle_KDS.Name = "textBoxTitle_KDS";
            textBoxTitle_KDS.Size = new Size(150, 27);
            textBoxTitle_KDS.TabIndex = 3;
            // 
            // labelYear_KDS
            // 
            labelYear_KDS.AutoSize = true;
            labelYear_KDS.Location = new Point(28, 116);
            labelYear_KDS.Name = "labelYear_KDS";
            labelYear_KDS.Size = new Size(33, 20);
            labelYear_KDS.TabIndex = 4;
            labelYear_KDS.Text = "Год";
            // 
            // numericUpDownYear_KDS
            // 
            numericUpDownYear_KDS.Location = new Point(130, 109);
            numericUpDownYear_KDS.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numericUpDownYear_KDS.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownYear_KDS.Name = "numericUpDownYear_KDS";
            numericUpDownYear_KDS.Size = new Size(150, 27);
            numericUpDownYear_KDS.TabIndex = 5;
            numericUpDownYear_KDS.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // checkBoxIsNew_KDS
            // 
            checkBoxIsNew_KDS.AutoSize = true;
            checkBoxIsNew_KDS.Location = new Point(28, 193);
            checkBoxIsNew_KDS.Name = "checkBoxIsNew_KDS";
            checkBoxIsNew_KDS.Size = new Size(138, 24);
            checkBoxIsNew_KDS.TabIndex = 6;
            checkBoxIsNew_KDS.Text = "Новое издание";
            checkBoxIsNew_KDS.UseVisualStyleBackColor = true;
            // 
            // labelPrice_KDS
            // 
            labelPrice_KDS.AutoSize = true;
            labelPrice_KDS.Location = new Point(28, 152);
            labelPrice_KDS.Name = "labelPrice_KDS";
            labelPrice_KDS.Size = new Size(45, 20);
            labelPrice_KDS.TabIndex = 7;
            labelPrice_KDS.Text = "Цена";
            // 
            // numericUpDownPrice_KDS
            // 
            numericUpDownPrice_KDS.Location = new Point(130, 150);
            numericUpDownPrice_KDS.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDownPrice_KDS.Name = "numericUpDownPrice_KDS";
            numericUpDownPrice_KDS.Size = new Size(150, 27);
            numericUpDownPrice_KDS.TabIndex = 8;
            // 
            // labelCopies_KDS
            // 
            labelCopies_KDS.AutoSize = true;
            labelCopies_KDS.Location = new Point(28, 246);
            labelCopies_KDS.Name = "labelCopies_KDS";
            labelCopies_KDS.RightToLeft = RightToLeft.No;
            labelCopies_KDS.Size = new Size(94, 20);
            labelCopies_KDS.TabIndex = 9;
            labelCopies_KDS.Text = " Количество";
            // 
            // numericUpDownCopies_KDS
            // 
            numericUpDownCopies_KDS.Location = new Point(130, 244);
            numericUpDownCopies_KDS.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDownCopies_KDS.Name = "numericUpDownCopies_KDS";
            numericUpDownCopies_KDS.Size = new Size(150, 27);
            numericUpDownCopies_KDS.TabIndex = 10;
            numericUpDownCopies_KDS.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonOk_KDS
            // 
            buttonOk_KDS.Location = new Point(332, 293);
            buttonOk_KDS.Name = "buttonOk_KDS";
            buttonOk_KDS.Size = new Size(94, 29);
            buttonOk_KDS.TabIndex = 11;
            buttonOk_KDS.Text = "ОК";
            buttonOk_KDS.UseVisualStyleBackColor = true;
            buttonOk_KDS.Click += buttonOk_KDS_Click;
            // 
            // buttonCancel_KDS
            // 
            buttonCancel_KDS.DialogResult = DialogResult.Cancel;
            buttonCancel_KDS.Location = new Point(28, 293);
            buttonCancel_KDS.Name = "buttonCancel_KDS";
            buttonCancel_KDS.Size = new Size(94, 29);
            buttonCancel_KDS.TabIndex = 12;
            buttonCancel_KDS.Text = "ОТМЕНА";
            buttonCancel_KDS.UseVisualStyleBackColor = true;
            // 
            // FormBook_KDS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 360);
            Controls.Add(buttonCancel_KDS);
            Controls.Add(buttonOk_KDS);
            Controls.Add(numericUpDownCopies_KDS);
            Controls.Add(labelCopies_KDS);
            Controls.Add(numericUpDownPrice_KDS);
            Controls.Add(labelPrice_KDS);
            Controls.Add(checkBoxIsNew_KDS);
            Controls.Add(numericUpDownYear_KDS);
            Controls.Add(labelYear_KDS);
            Controls.Add(textBoxTitle_KDS);
            Controls.Add(labelTitle_KDS);
            Controls.Add(textBoxAuthor_KDS);
            Controls.Add(labelAuthor_KDS);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBook_KDS";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Книга";
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear_KDS).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice_KDS).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCopies_KDS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAuthor_KDS;
        private TextBox textBoxAuthor_KDS;
        private Label labelTitle_KDS;
        private TextBox textBoxTitle_KDS;
        private Label labelYear_KDS;
        private NumericUpDown numericUpDownYear_KDS;
        private CheckBox checkBoxIsNew_KDS;
        private Label labelPrice_KDS;
        private NumericUpDown numericUpDownPrice_KDS;
        private Label labelCopies_KDS;
        private NumericUpDown numericUpDownCopies_KDS;
        private Button buttonOk_KDS;
        private Button buttonCancel_KDS;
    }
}