namespace Tyuiu.KravchenkoDS.Sprint7.Project.V4
{
    partial class FormMain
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            menuStripItem_KDS = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            открытьToolStripMenuItem = new ToolStripMenuItem();
            сохранитьКакToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            выходToolStripMenuItem = new ToolStripMenuItem();
            данныеToolStripMenuItem = new ToolStripMenuItem();
            строкаToolStripMenuItem = new ToolStripMenuItem();
            сортировкаToolStripMenuItem = new ToolStripMenuItem();
            фильтрToolStripMenuItem = new ToolStripMenuItem();
            статистикаToolStripMenuItem = new ToolStripMenuItem();
            графикToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            руководствоПользователяToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            toolTipOpen_KDS = new ToolTip(components);
            buttonOpen_KDS = new Button();
            panelTools_KDS = new Panel();
            buttonHelp_KDS = new Button();
            buttonChart_KDS = new Button();
            buttonStat_KDS = new Button();
            buttonSearch_KDS = new Button();
            buttonSave_KDS = new Button();
            toolTipSave_KDS = new ToolTip(components);
            toolTipSearch_KDS = new ToolTip(components);
            toolTipStat_KDS = new ToolTip(components);
            toolTipChart_KDS = new ToolTip(components);
            toolTipHelp_KDS = new ToolTip(components);
            groupBoxControl_KDS = new GroupBox();
            buttonDelete_KDS = new Button();
            buttonEdit_KDS = new Button();
            buttonAdd_KDS = new Button();
            buttonReset_KDS = new Button();
            buttonFilterYear_KDS = new Button();
            numericUpDownTo_KDS = new NumericUpDown();
            labelTo_KDS = new Label();
            numericUpDownFrom_KDS = new NumericUpDown();
            labelFrom_KDS = new Label();
            checkBoxNew_KDS = new CheckBox();
            comboBoxSort_KDS = new ComboBox();
            labelSort_KDS = new Label();
            buttonSearch2_KDS = new Button();
            textBoxSearch_KDS = new TextBox();
            labelSearch_KDS = new Label();
            splitContainerMain_KDS = new SplitContainer();
            dataGridViewBooks_KDS = new DataGridView();
            ColumnAuthor_KDS = new DataGridViewTextBoxColumn();
            ColumnTitle_KDS = new DataGridViewTextBoxColumn();
            ColumnYear_KDS = new DataGridViewTextBoxColumn();
            ColumnPrice_KDS = new DataGridViewTextBoxColumn();
            ColumnIsNew_KDS = new DataGridViewCheckBoxColumn();
            ColumnCopies_KDS = new DataGridViewTextBoxColumn();
            chartBooks_KDS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxStat_KDS = new GroupBox();
            labelMax_KDS = new Label();
            labelMin_KDS = new Label();
            labelAvg_KDS = new Label();
            labelSum_KDS = new Label();
            labelCount_KDS = new Label();
            openFileDialogOpen_KDS = new OpenFileDialog();
            saveFileDialog_KDS = new SaveFileDialog();
            menuStripItem_KDS.SuspendLayout();
            panelTools_KDS.SuspendLayout();
            groupBoxControl_KDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTo_KDS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFrom_KDS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_KDS).BeginInit();
            splitContainerMain_KDS.Panel1.SuspendLayout();
            splitContainerMain_KDS.Panel2.SuspendLayout();
            splitContainerMain_KDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_KDS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartBooks_KDS).BeginInit();
            groupBoxStat_KDS.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripItem_KDS
            // 
            menuStripItem_KDS.ImageScalingSize = new Size(20, 20);
            menuStripItem_KDS.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, данныеToolStripMenuItem, справкаToolStripMenuItem });
            menuStripItem_KDS.Location = new Point(0, 0);
            menuStripItem_KDS.Name = "menuStripItem_KDS";
            menuStripItem_KDS.Size = new Size(1246, 28);
            menuStripItem_KDS.TabIndex = 0;
            menuStripItem_KDS.Text = "menuStrip_KDS";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { открытьToolStripMenuItem, сохранитьКакToolStripMenuItem, toolStripSeparator1, выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // открытьToolStripMenuItem
            // 
            открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            открытьToolStripMenuItem.Size = new Size(192, 26);
            открытьToolStripMenuItem.Text = "Открыть";
            // 
            // сохранитьКакToolStripMenuItem
            // 
            сохранитьКакToolStripMenuItem.Name = "сохранитьКакToolStripMenuItem";
            сохранитьКакToolStripMenuItem.Size = new Size(192, 26);
            сохранитьКакToolStripMenuItem.Text = "Сохранить как";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(189, 6);
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(192, 26);
            выходToolStripMenuItem.Text = "Выход";
            // 
            // данныеToolStripMenuItem
            // 
            данныеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { строкаToolStripMenuItem, сортировкаToolStripMenuItem, фильтрToolStripMenuItem, статистикаToolStripMenuItem, графикToolStripMenuItem });
            данныеToolStripMenuItem.Name = "данныеToolStripMenuItem";
            данныеToolStripMenuItem.Size = new Size(78, 24);
            данныеToolStripMenuItem.Text = "Данные";
            // 
            // строкаToolStripMenuItem
            // 
            строкаToolStripMenuItem.Name = "строкаToolStripMenuItem";
            строкаToolStripMenuItem.Size = new Size(175, 26);
            строкаToolStripMenuItem.Text = "Поиск";
            // 
            // сортировкаToolStripMenuItem
            // 
            сортировкаToolStripMenuItem.Name = "сортировкаToolStripMenuItem";
            сортировкаToolStripMenuItem.Size = new Size(175, 26);
            сортировкаToolStripMenuItem.Text = "Сортировка";
            // 
            // фильтрToolStripMenuItem
            // 
            фильтрToolStripMenuItem.Name = "фильтрToolStripMenuItem";
            фильтрToolStripMenuItem.Size = new Size(175, 26);
            фильтрToolStripMenuItem.Text = "Фильтр";
            // 
            // статистикаToolStripMenuItem
            // 
            статистикаToolStripMenuItem.Name = "статистикаToolStripMenuItem";
            статистикаToolStripMenuItem.Size = new Size(175, 26);
            статистикаToolStripMenuItem.Text = "Статистика";
            // 
            // графикToolStripMenuItem
            // 
            графикToolStripMenuItem.Name = "графикToolStripMenuItem";
            графикToolStripMenuItem.Size = new Size(175, 26);
            графикToolStripMenuItem.Text = "График";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { руководствоПользователяToolStripMenuItem, оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(81, 24);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // руководствоПользователяToolStripMenuItem
            // 
            руководствоПользователяToolStripMenuItem.Name = "руководствоПользователяToolStripMenuItem";
            руководствоПользователяToolStripMenuItem.Size = new Size(278, 26);
            руководствоПользователяToolStripMenuItem.Text = "Руководство пользователя";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(278, 26);
            оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // buttonOpen_KDS
            // 
            buttonOpen_KDS.FlatStyle = FlatStyle.Flat;
            buttonOpen_KDS.Image = (Image)resources.GetObject("buttonOpen_KDS.Image");
            buttonOpen_KDS.Location = new Point(3, 2);
            buttonOpen_KDS.Name = "buttonOpen_KDS";
            buttonOpen_KDS.Size = new Size(80, 80);
            buttonOpen_KDS.TabIndex = 0;
            toolTipOpen_KDS.SetToolTip(buttonOpen_KDS, "Открыть файл Book.csv");
            buttonOpen_KDS.UseVisualStyleBackColor = true;
            buttonOpen_KDS.Click += buttonOpen_KDS_Click;
            // 
            // panelTools_KDS
            // 
            panelTools_KDS.BackColor = Color.White;
            panelTools_KDS.Controls.Add(buttonHelp_KDS);
            panelTools_KDS.Controls.Add(buttonChart_KDS);
            panelTools_KDS.Controls.Add(buttonStat_KDS);
            panelTools_KDS.Controls.Add(buttonSearch_KDS);
            panelTools_KDS.Controls.Add(buttonSave_KDS);
            panelTools_KDS.Controls.Add(buttonOpen_KDS);
            panelTools_KDS.Dock = DockStyle.Top;
            panelTools_KDS.Location = new Point(0, 28);
            panelTools_KDS.Name = "panelTools_KDS";
            panelTools_KDS.Size = new Size(1246, 82);
            panelTools_KDS.TabIndex = 1;
            // 
            // buttonHelp_KDS
            // 
            buttonHelp_KDS.BackgroundImageLayout = ImageLayout.Zoom;
            buttonHelp_KDS.FlatStyle = FlatStyle.Flat;
            buttonHelp_KDS.Image = (Image)resources.GetObject("buttonHelp_KDS.Image");
            buttonHelp_KDS.Location = new Point(1107, 0);
            buttonHelp_KDS.Name = "buttonHelp_KDS";
            buttonHelp_KDS.Size = new Size(80, 80);
            buttonHelp_KDS.TabIndex = 5;
            toolTipHelp_KDS.SetToolTip(buttonHelp_KDS, "Руководство пользователя");
            buttonHelp_KDS.UseVisualStyleBackColor = true;
            // 
            // buttonChart_KDS
            // 
            buttonChart_KDS.BackgroundImageLayout = ImageLayout.Zoom;
            buttonChart_KDS.FlatStyle = FlatStyle.Flat;
            buttonChart_KDS.Image = (Image)resources.GetObject("buttonChart_KDS.Image");
            buttonChart_KDS.Location = new Point(399, 0);
            buttonChart_KDS.Name = "buttonChart_KDS";
            buttonChart_KDS.Size = new Size(80, 80);
            buttonChart_KDS.TabIndex = 4;
            toolTipChart_KDS.SetToolTip(buttonChart_KDS, "График цен книг");
            buttonChart_KDS.UseVisualStyleBackColor = true;
            // 
            // buttonStat_KDS
            // 
            buttonStat_KDS.FlatStyle = FlatStyle.Flat;
            buttonStat_KDS.Image = (Image)resources.GetObject("buttonStat_KDS.Image");
            buttonStat_KDS.Location = new Point(300, 2);
            buttonStat_KDS.Name = "buttonStat_KDS";
            buttonStat_KDS.Size = new Size(80, 80);
            buttonStat_KDS.TabIndex = 3;
            toolTipStat_KDS.SetToolTip(buttonStat_KDS, "Статистика по ценам и экземплярам");
            buttonStat_KDS.UseVisualStyleBackColor = true;
            // 
            // buttonSearch_KDS
            // 
            buttonSearch_KDS.FlatStyle = FlatStyle.Flat;
            buttonSearch_KDS.Image = (Image)resources.GetObject("buttonSearch_KDS.Image");
            buttonSearch_KDS.Location = new Point(201, 2);
            buttonSearch_KDS.Name = "buttonSearch_KDS";
            buttonSearch_KDS.Size = new Size(80, 80);
            buttonSearch_KDS.TabIndex = 2;
            toolTipSearch_KDS.SetToolTip(buttonSearch_KDS, "Поиск по автору и названию");
            buttonSearch_KDS.UseVisualStyleBackColor = true;
            buttonSearch_KDS.Click += buttonSearch_KDS_Click;
            // 
            // buttonSave_KDS
            // 
            buttonSave_KDS.BackgroundImage = (Image)resources.GetObject("buttonSave_KDS.BackgroundImage");
            buttonSave_KDS.BackgroundImageLayout = ImageLayout.Center;
            buttonSave_KDS.FlatStyle = FlatStyle.Flat;
            buttonSave_KDS.Location = new Point(102, 2);
            buttonSave_KDS.Name = "buttonSave_KDS";
            buttonSave_KDS.Size = new Size(80, 80);
            buttonSave_KDS.TabIndex = 1;
            toolTipSave_KDS.SetToolTip(buttonSave_KDS, "Сохранить данные в файл");
            buttonSave_KDS.UseVisualStyleBackColor = true;
            buttonSave_KDS.Click += buttonSave_KDS_Click;
            // 
            // groupBoxControl_KDS
            // 
            groupBoxControl_KDS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxControl_KDS.Controls.Add(buttonDelete_KDS);
            groupBoxControl_KDS.Controls.Add(buttonEdit_KDS);
            groupBoxControl_KDS.Controls.Add(buttonAdd_KDS);
            groupBoxControl_KDS.Controls.Add(buttonReset_KDS);
            groupBoxControl_KDS.Controls.Add(buttonFilterYear_KDS);
            groupBoxControl_KDS.Controls.Add(numericUpDownTo_KDS);
            groupBoxControl_KDS.Controls.Add(labelTo_KDS);
            groupBoxControl_KDS.Controls.Add(numericUpDownFrom_KDS);
            groupBoxControl_KDS.Controls.Add(labelFrom_KDS);
            groupBoxControl_KDS.Controls.Add(checkBoxNew_KDS);
            groupBoxControl_KDS.Controls.Add(comboBoxSort_KDS);
            groupBoxControl_KDS.Controls.Add(labelSort_KDS);
            groupBoxControl_KDS.Controls.Add(buttonSearch2_KDS);
            groupBoxControl_KDS.Controls.Add(textBoxSearch_KDS);
            groupBoxControl_KDS.Controls.Add(labelSearch_KDS);
            groupBoxControl_KDS.Location = new Point(3, 114);
            groupBoxControl_KDS.Name = "groupBoxControl_KDS";
            groupBoxControl_KDS.Size = new Size(1243, 108);
            groupBoxControl_KDS.TabIndex = 2;
            groupBoxControl_KDS.TabStop = false;
            groupBoxControl_KDS.Text = "Управление данными";
            // 
            // buttonDelete_KDS
            // 
            buttonDelete_KDS.Location = new Point(1134, 23);
            buttonDelete_KDS.Name = "buttonDelete_KDS";
            buttonDelete_KDS.Size = new Size(100, 63);
            buttonDelete_KDS.TabIndex = 13;
            buttonDelete_KDS.Text = "Удалить";
            buttonDelete_KDS.UseVisualStyleBackColor = true;
            // 
            // buttonEdit_KDS
            // 
            buttonEdit_KDS.Location = new Point(1011, 23);
            buttonEdit_KDS.Name = "buttonEdit_KDS";
            buttonEdit_KDS.Size = new Size(100, 63);
            buttonEdit_KDS.TabIndex = 12;
            buttonEdit_KDS.Text = "Изменить";
            buttonEdit_KDS.UseVisualStyleBackColor = true;
            // 
            // buttonAdd_KDS
            // 
            buttonAdd_KDS.Location = new Point(892, 23);
            buttonAdd_KDS.Name = "buttonAdd_KDS";
            buttonAdd_KDS.Size = new Size(100, 63);
            buttonAdd_KDS.TabIndex = 11;
            buttonAdd_KDS.Text = "Добавить";
            buttonAdd_KDS.UseVisualStyleBackColor = true;
            // 
            // buttonReset_KDS
            // 
            buttonReset_KDS.BackColor = Color.PaleGreen;
            buttonReset_KDS.FlatStyle = FlatStyle.Flat;
            buttonReset_KDS.Location = new Point(758, 56);
            buttonReset_KDS.Name = "buttonReset_KDS";
            buttonReset_KDS.Size = new Size(94, 29);
            buttonReset_KDS.TabIndex = 10;
            buttonReset_KDS.Text = "Сброс";
            buttonReset_KDS.UseVisualStyleBackColor = false;
            buttonReset_KDS.Click += buttonReset_KDS_Click;
            // 
            // buttonFilterYear_KDS
            // 
            buttonFilterYear_KDS.BackColor = Color.GreenYellow;
            buttonFilterYear_KDS.FlatStyle = FlatStyle.Flat;
            buttonFilterYear_KDS.Location = new Point(618, 56);
            buttonFilterYear_KDS.Name = "buttonFilterYear_KDS";
            buttonFilterYear_KDS.Size = new Size(115, 29);
            buttonFilterYear_KDS.TabIndex = 9;
            buttonFilterYear_KDS.Text = "Применить";
            buttonFilterYear_KDS.UseVisualStyleBackColor = false;
            buttonFilterYear_KDS.Click += buttonFilterYear_KDS_Click;
            // 
            // numericUpDownTo_KDS
            // 
            numericUpDownTo_KDS.Location = new Point(448, 59);
            numericUpDownTo_KDS.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numericUpDownTo_KDS.Minimum = new decimal(new int[] { 1800, 0, 0, 0 });
            numericUpDownTo_KDS.Name = "numericUpDownTo_KDS";
            numericUpDownTo_KDS.Size = new Size(150, 27);
            numericUpDownTo_KDS.TabIndex = 8;
            numericUpDownTo_KDS.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // labelTo_KDS
            // 
            labelTo_KDS.AutoSize = true;
            labelTo_KDS.Location = new Point(411, 61);
            labelTo_KDS.Name = "labelTo_KDS";
            labelTo_KDS.Size = new Size(31, 20);
            labelTo_KDS.TabIndex = 3;
            labelTo_KDS.Text = "До:";
            // 
            // numericUpDownFrom_KDS
            // 
            numericUpDownFrom_KDS.Location = new Point(243, 60);
            numericUpDownFrom_KDS.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numericUpDownFrom_KDS.Minimum = new decimal(new int[] { 1800, 0, 0, 0 });
            numericUpDownFrom_KDS.Name = "numericUpDownFrom_KDS";
            numericUpDownFrom_KDS.Size = new Size(150, 27);
            numericUpDownFrom_KDS.TabIndex = 7;
            numericUpDownFrom_KDS.Value = new decimal(new int[] { 1800, 0, 0, 0 });
            // 
            // labelFrom_KDS
            // 
            labelFrom_KDS.AutoSize = true;
            labelFrom_KDS.Location = new Point(182, 60);
            labelFrom_KDS.Name = "labelFrom_KDS";
            labelFrom_KDS.Size = new Size(55, 20);
            labelFrom_KDS.TabIndex = 6;
            labelFrom_KDS.Text = "Год от:";
            // 
            // checkBoxNew_KDS
            // 
            checkBoxNew_KDS.AutoSize = true;
            checkBoxNew_KDS.Location = new Point(13, 60);
            checkBoxNew_KDS.Name = "checkBoxNew_KDS";
            checkBoxNew_KDS.Size = new Size(129, 24);
            checkBoxNew_KDS.TabIndex = 5;
            checkBoxNew_KDS.Text = "Только новые";
            checkBoxNew_KDS.UseVisualStyleBackColor = true;
            // 
            // comboBoxSort_KDS
            // 
            comboBoxSort_KDS.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_KDS.FormattingEnabled = true;
            comboBoxSort_KDS.Items.AddRange(new object[] { "Автор", "Название", "Год", "Цена", "Количество" });
            comboBoxSort_KDS.Location = new Point(458, 23);
            comboBoxSort_KDS.Name = "comboBoxSort_KDS";
            comboBoxSort_KDS.Size = new Size(151, 28);
            comboBoxSort_KDS.TabIndex = 4;
            // 
            // labelSort_KDS
            // 
            labelSort_KDS.AutoSize = true;
            labelSort_KDS.Location = new Point(360, 23);
            labelSort_KDS.Name = "labelSort_KDS";
            labelSort_KDS.Size = new Size(92, 20);
            labelSort_KDS.TabIndex = 3;
            labelSort_KDS.Text = "Сортировка";
            // 
            // buttonSearch2_KDS
            // 
            buttonSearch2_KDS.BackColor = Color.Lime;
            buttonSearch2_KDS.FlatStyle = FlatStyle.Flat;
            buttonSearch2_KDS.Location = new Point(243, 21);
            buttonSearch2_KDS.Name = "buttonSearch2_KDS";
            buttonSearch2_KDS.Size = new Size(94, 29);
            buttonSearch2_KDS.TabIndex = 2;
            buttonSearch2_KDS.Text = "Найти";
            buttonSearch2_KDS.UseVisualStyleBackColor = false;
            // 
            // textBoxSearch_KDS
            // 
            textBoxSearch_KDS.Location = new Point(64, 23);
            textBoxSearch_KDS.Name = "textBoxSearch_KDS";
            textBoxSearch_KDS.Size = new Size(173, 27);
            textBoxSearch_KDS.TabIndex = 1;
            // 
            // labelSearch_KDS
            // 
            labelSearch_KDS.AutoSize = true;
            labelSearch_KDS.Location = new Point(6, 23);
            labelSearch_KDS.Name = "labelSearch_KDS";
            labelSearch_KDS.Size = new Size(52, 20);
            labelSearch_KDS.TabIndex = 0;
            labelSearch_KDS.Text = "Поиск";
            // 
            // splitContainerMain_KDS
            // 
            splitContainerMain_KDS.Dock = DockStyle.Bottom;
            splitContainerMain_KDS.Location = new Point(0, 214);
            splitContainerMain_KDS.Name = "splitContainerMain_KDS";
            // 
            // splitContainerMain_KDS.Panel1
            // 
            splitContainerMain_KDS.Panel1.Controls.Add(dataGridViewBooks_KDS);
            // 
            // splitContainerMain_KDS.Panel2
            // 
            splitContainerMain_KDS.Panel2.Controls.Add(chartBooks_KDS);
            splitContainerMain_KDS.Panel2.Controls.Add(groupBoxStat_KDS);
            splitContainerMain_KDS.Size = new Size(1246, 367);
            splitContainerMain_KDS.SplitterDistance = 717;
            splitContainerMain_KDS.TabIndex = 3;
            // 
            // dataGridViewBooks_KDS
            // 
            dataGridViewBooks_KDS.AllowUserToAddRows = false;
            dataGridViewBooks_KDS.AllowUserToDeleteRows = false;
            dataGridViewBooks_KDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBooks_KDS.BackgroundColor = Color.White;
            dataGridViewBooks_KDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks_KDS.Columns.AddRange(new DataGridViewColumn[] { ColumnAuthor_KDS, ColumnTitle_KDS, ColumnYear_KDS, ColumnPrice_KDS, ColumnIsNew_KDS, ColumnCopies_KDS });
            dataGridViewBooks_KDS.Dock = DockStyle.Fill;
            dataGridViewBooks_KDS.Location = new Point(0, 0);
            dataGridViewBooks_KDS.MultiSelect = false;
            dataGridViewBooks_KDS.Name = "dataGridViewBooks_KDS";
            dataGridViewBooks_KDS.ReadOnly = true;
            dataGridViewBooks_KDS.RowHeadersVisible = false;
            dataGridViewBooks_KDS.RowHeadersWidth = 51;
            dataGridViewBooks_KDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBooks_KDS.Size = new Size(717, 367);
            dataGridViewBooks_KDS.TabIndex = 0;
            // 
            // ColumnAuthor_KDS
            // 
            ColumnAuthor_KDS.HeaderText = "Автор";
            ColumnAuthor_KDS.MinimumWidth = 6;
            ColumnAuthor_KDS.Name = "ColumnAuthor_KDS";
            ColumnAuthor_KDS.ReadOnly = true;
            // 
            // ColumnTitle_KDS
            // 
            ColumnTitle_KDS.HeaderText = "Название";
            ColumnTitle_KDS.MinimumWidth = 6;
            ColumnTitle_KDS.Name = "ColumnTitle_KDS";
            ColumnTitle_KDS.ReadOnly = true;
            // 
            // ColumnYear_KDS
            // 
            ColumnYear_KDS.HeaderText = "Год";
            ColumnYear_KDS.MinimumWidth = 6;
            ColumnYear_KDS.Name = "ColumnYear_KDS";
            ColumnYear_KDS.ReadOnly = true;
            // 
            // ColumnPrice_KDS
            // 
            ColumnPrice_KDS.HeaderText = "Цена";
            ColumnPrice_KDS.MinimumWidth = 6;
            ColumnPrice_KDS.Name = "ColumnPrice_KDS";
            ColumnPrice_KDS.ReadOnly = true;
            // 
            // ColumnIsNew_KDS
            // 
            ColumnIsNew_KDS.HeaderText = "Новое издание";
            ColumnIsNew_KDS.MinimumWidth = 6;
            ColumnIsNew_KDS.Name = "ColumnIsNew_KDS";
            ColumnIsNew_KDS.ReadOnly = true;
            // 
            // ColumnCopies_KDS
            // 
            ColumnCopies_KDS.HeaderText = "Количество";
            ColumnCopies_KDS.MinimumWidth = 6;
            ColumnCopies_KDS.Name = "ColumnCopies_KDS";
            ColumnCopies_KDS.ReadOnly = true;
            // 
            // chartBooks_KDS
            // 
            chartArea1.AxisX.Title = "Год издания";
            chartArea1.AxisY.Title = "Кол-во книг";
            chartArea1.Name = "ChartArea1";
            chartBooks_KDS.ChartAreas.Add(chartArea1);
            chartBooks_KDS.Dock = DockStyle.Fill;
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
            legend1.Name = "Legend1";
            chartBooks_KDS.Legends.Add(legend1);
            chartBooks_KDS.Location = new Point(0, 0);
            chartBooks_KDS.Name = "chartBooks_KDS";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Количество книг";
            chartBooks_KDS.Series.Add(series1);
            chartBooks_KDS.Size = new Size(525, 193);
            chartBooks_KDS.TabIndex = 1;
            chartBooks_KDS.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "Количество книг по годам";
            chartBooks_KDS.Titles.Add(title1);
            // 
            // groupBoxStat_KDS
            // 
            groupBoxStat_KDS.Controls.Add(labelMax_KDS);
            groupBoxStat_KDS.Controls.Add(labelMin_KDS);
            groupBoxStat_KDS.Controls.Add(labelAvg_KDS);
            groupBoxStat_KDS.Controls.Add(labelSum_KDS);
            groupBoxStat_KDS.Controls.Add(labelCount_KDS);
            groupBoxStat_KDS.Dock = DockStyle.Bottom;
            groupBoxStat_KDS.Location = new Point(0, 193);
            groupBoxStat_KDS.Name = "groupBoxStat_KDS";
            groupBoxStat_KDS.Size = new Size(525, 174);
            groupBoxStat_KDS.TabIndex = 0;
            groupBoxStat_KDS.TabStop = false;
            groupBoxStat_KDS.Text = "Статистика";
            // 
            // labelMax_KDS
            // 
            labelMax_KDS.AutoSize = true;
            labelMax_KDS.Location = new Point(0, 103);
            labelMax_KDS.Name = "labelMax_KDS";
            labelMax_KDS.Size = new Size(166, 20);
            labelMax_KDS.TabIndex = 4;
            labelMax_KDS.Text = "Максимальная цена: 0";
            // 
            // labelMin_KDS
            // 
            labelMin_KDS.AutoSize = true;
            labelMin_KDS.Location = new Point(0, 83);
            labelMin_KDS.Name = "labelMin_KDS";
            labelMin_KDS.Size = new Size(162, 20);
            labelMin_KDS.TabIndex = 3;
            labelMin_KDS.Text = "Минимальная цена: 0";
            // 
            // labelAvg_KDS
            // 
            labelAvg_KDS.AutoSize = true;
            labelAvg_KDS.Location = new Point(0, 63);
            labelAvg_KDS.Name = "labelAvg_KDS";
            labelAvg_KDS.Size = new Size(121, 20);
            labelAvg_KDS.TabIndex = 2;
            labelAvg_KDS.Text = "Средняя цена: 0";
            // 
            // labelSum_KDS
            // 
            labelSum_KDS.AutoSize = true;
            labelSum_KDS.Location = new Point(0, 43);
            labelSum_KDS.Name = "labelSum_KDS";
            labelSum_KDS.Size = new Size(100, 20);
            labelSum_KDS.TabIndex = 1;
            labelSum_KDS.Text = "Сумма цен: 0";
            // 
            // labelCount_KDS
            // 
            labelCount_KDS.AutoSize = true;
            labelCount_KDS.Location = new Point(0, 23);
            labelCount_KDS.Name = "labelCount_KDS";
            labelCount_KDS.Size = new Size(140, 20);
            labelCount_KDS.TabIndex = 0;
            labelCount_KDS.Text = "Количество книг: 0";
            // 
            // openFileDialogOpen_KDS
            // 
            openFileDialogOpen_KDS.FileName = "openFileDialog1";
            openFileDialogOpen_KDS.Filter = "CSV файлы (*.csv)|*.csv| Все файлы (*.*)|*.*";
            // 
            // saveFileDialog_KDS
            // 
            saveFileDialog_KDS.DefaultExt = "csv";
            saveFileDialog_KDS.Filter = "CSV файлы (*.csv)|*.csv| Все файлы (*.*)|*.*";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(1246, 581);
            Controls.Add(splitContainerMain_KDS);
            Controls.Add(groupBoxControl_KDS);
            Controls.Add(panelTools_KDS);
            Controls.Add(menuStripItem_KDS);
            MainMenuStrip = menuStripItem_KDS;
            Name = "FormMain";
            Text = "Спринт 7 | Проект | Вариант 4 | Кравченко Д.С";
            menuStripItem_KDS.ResumeLayout(false);
            menuStripItem_KDS.PerformLayout();
            panelTools_KDS.ResumeLayout(false);
            groupBoxControl_KDS.ResumeLayout(false);
            groupBoxControl_KDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTo_KDS).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFrom_KDS).EndInit();
            splitContainerMain_KDS.Panel1.ResumeLayout(false);
            splitContainerMain_KDS.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_KDS).EndInit();
            splitContainerMain_KDS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_KDS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartBooks_KDS).EndInit();
            groupBoxStat_KDS.ResumeLayout(false);
            groupBoxStat_KDS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripItem_KDS;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem открытьToolStripMenuItem;
        private ToolStripMenuItem сохранитьКакToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem данныеToolStripMenuItem;
        private ToolStripMenuItem строкаToolStripMenuItem;
        private ToolStripMenuItem сортировкаToolStripMenuItem;
        private ToolStripMenuItem фильтрToolStripMenuItem;
        private ToolStripMenuItem статистикаToolStripMenuItem;
        private ToolStripMenuItem графикToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem руководствоПользователяToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolTip toolTipOpen_KDS;
        private Panel panelTools_KDS;
        private Button buttonOpen_KDS;
        private ToolTip toolTipSave_KDS;
        private ToolTip toolTipSearch_KDS;
        private ToolTip toolTipStat_KDS;
        private ToolTip toolTipChart_KDS;
        private ToolTip toolTipHelp_KDS;
        private Button buttonSave_KDS;
        private Button buttonHelp_KDS;
        private Button buttonChart_KDS;
        private Button buttonStat_KDS;
        private Button buttonSearch_KDS;
        private GroupBox groupBoxControl_KDS;
        private Label labelSearch_KDS;
        private Button buttonSearch2_KDS;
        private TextBox textBoxSearch_KDS;
        private ComboBox comboBoxSort_KDS;
        private Label labelSort_KDS;
        private Label labelFrom_KDS;
        private CheckBox checkBoxNew_KDS;
        private NumericUpDown numericUpDownTo_KDS;
        private Label labelTo_KDS;
        private NumericUpDown numericUpDownFrom_KDS;
        private Button buttonReset_KDS;
        private Button buttonFilterYear_KDS;
        private SplitContainer splitContainerMain_KDS;
        private DataGridView dataGridViewBooks_KDS;
        private GroupBox groupBoxStat_KDS;
        private Label labelAvg_KDS;
        private Label labelSum_KDS;
        private Label labelCount_KDS;
        private Label labelMax_KDS;
        private Label labelMin_KDS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBooks_KDS;
        private DataGridViewTextBoxColumn ColumnAuthor_KDS;
        private DataGridViewTextBoxColumn ColumnTitle_KDS;
        private DataGridViewTextBoxColumn ColumnYear_KDS;
        private DataGridViewTextBoxColumn ColumnPrice_KDS;
        private DataGridViewCheckBoxColumn ColumnIsNew_KDS;
        private DataGridViewTextBoxColumn ColumnCopies_KDS;
        private Button buttonEdit_KDS;
        private Button buttonAdd_KDS;
        private Button buttonDelete_KDS;
        private OpenFileDialog openFileDialogOpen_KDS;
        private SaveFileDialog saveFileDialog_KDS;
    }
}
