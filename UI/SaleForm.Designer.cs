namespace UI
{
    partial class SaleForm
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
            Label label18;
            Label label19;
            Label label20;
            Label label21;
            Label label22;
            buttonSaleDelete = new Button();
            buttonSaleReadAll = new Button();
            Showsalebtn = new Button();
            buttonSaleCreate = new Button();
            buttonSaleUpdate = new Button();
            panelSaleCreate = new Panel();
            dateTimePickerDateFinish = new DateTimePicker();
            dateTimePickerStart = new DateTimePicker();
            checkBoxClubSC = new CheckBox();
            numericUpDownPriceSC = new NumericUpDown();
            textBoxCountSC = new TextBox();
            textBoxIdSC = new TextBox();
            textBoxIdPR = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panelSaleUpdate = new Panel();
            buttonSearch = new Button();
            checkBoxClubSU = new CheckBox();
            textBoxCountSU = new TextBox();
            dateTimePickerFinishSU = new DateTimePicker();
            dateTimePickerStartSU = new DateTimePicker();
            numericUpDownPriceSU = new NumericUpDown();
            buttonSU = new Button();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            textBoxIdProductSU = new ComboBox();
            textBoxIdSU = new TextBox();
            label8 = new Label();
            panelSaleDelete = new Panel();
            panelSaleRead = new Panel();
            textBoxIdRP = new TextBox();
            comboBoxFilterSRA = new ComboBox();
            checkBoxClubRP = new CheckBox();
            dateTimePickerFinishRP = new DateTimePicker();
            dateTimePickerStartRP = new DateTimePicker();
            numericUpDownPriceRP = new NumericUpDown();
            textBoxCountRP = new TextBox();
            textBoxIdProductRP = new TextBox();
            label17 = new Label();
            buttonSD = new Button();
            label16 = new Label();
            label15 = new Label();
            panelSaleReadAll = new Panel();
            dataGridViewSRA = new DataGridView();
            buttonSearchRead = new Button();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            label22 = new Label();
            panelSaleCreate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPriceSC).BeginInit();
            panelSaleUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPriceSU).BeginInit();
            panelSaleDelete.SuspendLayout();
            panelSaleRead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPriceRP).BeginInit();
            panelSaleReadAll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSRA).BeginInit();
            SuspendLayout();
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(259, 114);
            label18.Name = "label18";
            label18.Size = new Size(79, 20);
            label18.TabIndex = 3;
            label18.Text = "מזהה מוצר";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(259, 163);
            label19.Name = "label19";
            label19.Size = new Size(42, 20);
            label19.TabIndex = 4;
            label19.Text = "כמות";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(259, 211);
            label20.Name = "label20";
            label20.Size = new Size(41, 20);
            label20.TabIndex = 6;
            label20.Text = "מחיר";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(259, 299);
            label21.Name = "label21";
            label21.Size = new Size(82, 20);
            label21.TabIndex = 8;
            label21.Text = "תאריך סיום";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(260, 258);
            label22.Name = "label22";
            label22.Size = new Size(103, 20);
            label22.TabIndex = 9;
            label22.Text = "תאריך התחלה";
            // 
            // buttonSaleDelete
            // 
            buttonSaleDelete.Location = new Point(654, 180);
            buttonSaleDelete.Name = "buttonSaleDelete";
            buttonSaleDelete.Size = new Size(94, 29);
            buttonSaleDelete.TabIndex = 0;
            buttonSaleDelete.Text = "מחיקה";
            buttonSaleDelete.UseVisualStyleBackColor = true;
            //buttonSaleDelete.Click += buttonSaleDelete_Click;
            // 
            // buttonSaleReadAll
            // 
            buttonSaleReadAll.Location = new Point(654, 215);
            buttonSaleReadAll.Name = "buttonSaleReadAll";
            buttonSaleReadAll.Size = new Size(94, 29);
            buttonSaleReadAll.TabIndex = 1;
            buttonSaleReadAll.Text = "הצג הכל";
            buttonSaleReadAll.UseVisualStyleBackColor = true;
            buttonSaleReadAll.Click += buttonSaleReadAll_Click;
            // 
            // Showsalebtn
            // 
            Showsalebtn.Location = new Point(654, 250);
            Showsalebtn.Name = "Showsalebtn";
            Showsalebtn.Size = new Size(94, 29);
            Showsalebtn.TabIndex = 2;
            Showsalebtn.Text = "הצג מצבע";
            Showsalebtn.UseVisualStyleBackColor = true;
            // 
            // buttonSaleCreate
            // 
            buttonSaleCreate.Location = new Point(654, 108);
            buttonSaleCreate.Name = "buttonSaleCreate";
            buttonSaleCreate.Size = new Size(94, 29);
            buttonSaleCreate.TabIndex = 3;
            buttonSaleCreate.Text = "הוספה";
            buttonSaleCreate.UseVisualStyleBackColor = true;
            buttonSaleCreate.Click += buttonSaleCreate_Click;
            // 
            // buttonSaleUpdate
            // 
            buttonSaleUpdate.Location = new Point(654, 145);
            buttonSaleUpdate.Name = "buttonSaleUpdate";
            buttonSaleUpdate.Size = new Size(94, 29);
            buttonSaleUpdate.TabIndex = 4;
            buttonSaleUpdate.Text = "עדכון";
            buttonSaleUpdate.UseVisualStyleBackColor = true;
            buttonSaleUpdate.Click += buttonSaleUpdate_Click;
            // 
            // panelSaleCreate
            // 
            panelSaleCreate.Controls.Add(dateTimePickerDateFinish);
            panelSaleCreate.Controls.Add(dateTimePickerStart);
            panelSaleCreate.Controls.Add(checkBoxClubSC);
            panelSaleCreate.Controls.Add(numericUpDownPriceSC);
            panelSaleCreate.Controls.Add(textBoxCountSC);
            panelSaleCreate.Controls.Add(textBoxIdSC);
            panelSaleCreate.Controls.Add(textBoxIdPR);
            panelSaleCreate.Controls.Add(label6);
            panelSaleCreate.Controls.Add(label5);
            panelSaleCreate.Controls.Add(label4);
            panelSaleCreate.Controls.Add(label3);
            panelSaleCreate.Controls.Add(label2);
            panelSaleCreate.Controls.Add(label1);
            panelSaleCreate.Location = new Point(40, 12);
            panelSaleCreate.Name = "panelSaleCreate";
            panelSaleCreate.Size = new Size(373, 426);
            panelSaleCreate.TabIndex = 5;
            // 
            // dateTimePickerDateFinish
            // 
            dateTimePickerDateFinish.Location = new Point(2, 241);
            dateTimePickerDateFinish.Name = "dateTimePickerDateFinish";
            dateTimePickerDateFinish.Size = new Size(250, 27);
            dateTimePickerDateFinish.TabIndex = 16;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(2, 196);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(250, 27);
            dateTimePickerStart.TabIndex = 15;
            // 
            // checkBoxClubSC
            // 
            checkBoxClubSC.AutoSize = true;
            checkBoxClubSC.Location = new Point(172, 306);
            checkBoxClubSC.Name = "checkBoxClubSC";
            checkBoxClubSC.Size = new Size(69, 24);
            checkBoxClubSC.TabIndex = 14;
            checkBoxClubSC.Text = "מועדון";
            checkBoxClubSC.UseVisualStyleBackColor = true;
            // 
            // numericUpDownPriceSC
            // 
            numericUpDownPriceSC.Location = new Point(81, 147);
            numericUpDownPriceSC.Name = "numericUpDownPriceSC";
            numericUpDownPriceSC.Size = new Size(126, 27);
            numericUpDownPriceSC.TabIndex = 13;
            // 
            // textBoxCountSC
            // 
            textBoxCountSC.Location = new Point(81, 100);
            textBoxCountSC.Name = "textBoxCountSC";
            textBoxCountSC.Size = new Size(125, 27);
            textBoxCountSC.TabIndex = 9;
            // 
            // textBoxIdSC
            // 
            textBoxIdSC.Location = new Point(81, 56);
            textBoxIdSC.Name = "textBoxIdSC";
            textBoxIdSC.Size = new Size(125, 27);
            textBoxIdSC.TabIndex = 8;
            // 
            // textBoxIdPR
            // 
            textBoxIdPR.Location = new Point(81, 16);
            textBoxIdPR.Name = "textBoxIdPR";
            textBoxIdPR.Size = new Size(125, 27);
            textBoxIdPR.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(258, 247);
            label6.Name = "label6";
            label6.Size = new Size(82, 20);
            label6.TabIndex = 5;
            label6.Text = "תאריך סיום";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(258, 201);
            label5.Name = "label5";
            label5.Size = new Size(103, 20);
            label5.TabIndex = 4;
            label5.Text = "תאריך התחלה";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(258, 152);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 3;
            label4.Text = "מחיר בהנחה";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(258, 105);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 2;
            label3.Text = "כמות נדרשת";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(258, 63);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 1;
            label2.Text = "מזהה מוצר";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(258, 21);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "מזהה מבצע";
            //label1.Click += label1_Click;
            // 
            // panelSaleUpdate
            // 
            panelSaleUpdate.Controls.Add(buttonSearch);
            panelSaleUpdate.Controls.Add(checkBoxClubSU);
            panelSaleUpdate.Controls.Add(textBoxCountSU);
            panelSaleUpdate.Controls.Add(dateTimePickerFinishSU);
            panelSaleUpdate.Controls.Add(dateTimePickerStartSU);
            panelSaleUpdate.Controls.Add(numericUpDownPriceSU);
            panelSaleUpdate.Controls.Add(buttonSU);
            panelSaleUpdate.Controls.Add(label14);
            panelSaleUpdate.Controls.Add(label13);
            panelSaleUpdate.Controls.Add(label12);
            panelSaleUpdate.Controls.Add(label11);
            panelSaleUpdate.Controls.Add(label10);
            panelSaleUpdate.Controls.Add(label9);
            panelSaleUpdate.Controls.Add(textBoxIdProductSU);
            panelSaleUpdate.Controls.Add(textBoxIdSU);
            panelSaleUpdate.Controls.Add(label8);
            panelSaleUpdate.Location = new Point(24, 12);
            panelSaleUpdate.Name = "panelSaleUpdate";
            panelSaleUpdate.Size = new Size(405, 423);
            panelSaleUpdate.TabIndex = 14;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(28, 43);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(58, 29);
            buttonSearch.TabIndex = 16;
            buttonSearch.Text = "חפש";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // checkBoxClubSU
            // 
            checkBoxClubSU.AutoSize = true;
            checkBoxClubSU.Location = new Point(124, 331);
            checkBoxClubSU.Name = "checkBoxClubSU";
            checkBoxClubSU.Size = new Size(69, 24);
            checkBoxClubSU.TabIndex = 15;
            checkBoxClubSU.Text = "מועדון";
            checkBoxClubSU.UseVisualStyleBackColor = true;
            // 
            // textBoxCountSU
            // 
            textBoxCountSU.Location = new Point(71, 147);
            textBoxCountSU.Name = "textBoxCountSU";
            textBoxCountSU.Size = new Size(125, 27);
            textBoxCountSU.TabIndex = 14;
            // 
            // dateTimePickerFinishSU
            // 
            dateTimePickerFinishSU.Location = new Point(13, 286);
            dateTimePickerFinishSU.Name = "dateTimePickerFinishSU";
            dateTimePickerFinishSU.Size = new Size(212, 27);
            dateTimePickerFinishSU.TabIndex = 13;
            // 
            // dateTimePickerStartSU
            // 
            dateTimePickerStartSU.Location = new Point(13, 234);
            dateTimePickerStartSU.Name = "dateTimePickerStartSU";
            dateTimePickerStartSU.Size = new Size(212, 27);
            dateTimePickerStartSU.TabIndex = 12;
            // 
            // numericUpDownPriceSU
            // 
            numericUpDownPriceSU.Location = new Point(55, 187);
            numericUpDownPriceSU.Name = "numericUpDownPriceSU";
            numericUpDownPriceSU.Size = new Size(131, 27);
            numericUpDownPriceSU.TabIndex = 11;
            // 
            // buttonSU
            // 
            buttonSU.Location = new Point(113, 374);
            buttonSU.Name = "buttonSU";
            buttonSU.Size = new Size(94, 29);
            buttonSU.TabIndex = 10;
            buttonSU.Text = "אישור";
            buttonSU.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(240, 331);
            label14.Name = "label14";
            label14.Size = new Size(0, 20);
            label14.TabIndex = 9;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(241, 284);
            label13.Name = "label13";
            label13.Size = new Size(82, 20);
            label13.TabIndex = 8;
            label13.Text = "תאריך סיום";
            //label13.Click += label13_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(226, 234);
            label12.Name = "label12";
            label12.Size = new Size(103, 20);
            label12.TabIndex = 7;
            label12.Text = "תאריך התחלה";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(226, 189);
            label11.Name = "label11";
            label11.Size = new Size(82, 20);
            label11.TabIndex = 6;
            label11.Text = "מחיר מבצע";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(230, 148);
            label10.Name = "label10";
            label10.Size = new Size(90, 20);
            label10.TabIndex = 5;
            label10.Text = "כמות נדרשת";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(230, 101);
            label9.Name = "label9";
            label9.Size = new Size(83, 20);
            label9.TabIndex = 4;
            label9.Text = "מצהה מוצר";
            // 
            // textBoxIdProductSU
            // 
            textBoxIdProductSU.FormattingEnabled = true;
            textBoxIdProductSU.Location = new Point(99, 97);
            textBoxIdProductSU.Name = "textBoxIdProductSU";
            textBoxIdProductSU.Size = new Size(125, 28);
            textBoxIdProductSU.TabIndex = 3;
            // 
            // textBoxIdSU
            // 
            textBoxIdSU.Location = new Point(99, 43);
            textBoxIdSU.Name = "textBoxIdSU";
            textBoxIdSU.Size = new Size(125, 27);
            textBoxIdSU.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(230, 43);
            label8.Name = "label8";
            label8.Size = new Size(85, 20);
            label8.TabIndex = 0;
            label8.Text = "מזהה מבצע";
            //label8.Click += label8_Click;
            // 
            // panelSaleDelete
            // 
            panelSaleDelete.Controls.Add(panelSaleRead);
            panelSaleDelete.Controls.Add(buttonSD);
            panelSaleDelete.Controls.Add(label16);
            panelSaleDelete.Controls.Add(label15);
            panelSaleDelete.Location = new Point(6, 3);
            panelSaleDelete.Name = "panelSaleDelete";
            panelSaleDelete.Size = new Size(399, 403);
            panelSaleDelete.TabIndex = 17;
            // 
            // panelSaleRead
            // 
            panelSaleRead.Controls.Add(buttonSearchRead);
            panelSaleRead.Controls.Add(textBoxIdRP);
            panelSaleRead.Controls.Add(comboBoxFilterSRA);
            panelSaleRead.Controls.Add(checkBoxClubRP);
            panelSaleRead.Controls.Add(dateTimePickerFinishRP);
            panelSaleRead.Controls.Add(dateTimePickerStartRP);
            panelSaleRead.Controls.Add(label22);
            panelSaleRead.Controls.Add(label21);
            panelSaleRead.Controls.Add(numericUpDownPriceRP);
            panelSaleRead.Controls.Add(label20);
            panelSaleRead.Controls.Add(textBoxCountRP);
            panelSaleRead.Controls.Add(label19);
            panelSaleRead.Controls.Add(label18);
            panelSaleRead.Controls.Add(textBoxIdProductRP);
            panelSaleRead.Controls.Add(label17);
            panelSaleRead.Location = new Point(8, 0);
            panelSaleRead.Name = "panelSaleRead";
            panelSaleRead.Size = new Size(378, 411);
            panelSaleRead.TabIndex = 1;
            // 
            // textBoxIdRP
            // 
            textBoxIdRP.Location = new Point(96, 60);
            textBoxIdRP.Name = "textBoxIdRP";
            textBoxIdRP.Size = new Size(125, 27);
            textBoxIdRP.TabIndex = 3;
            // 
            // comboBoxFilterSRA
            // 
            comboBoxFilterSRA.FormattingEnabled = true;
            comboBoxFilterSRA.Items.AddRange(new object[] { "מבצעים שפג תוקפם", "מבצעים פעילים", "מבצעים עתידיים" });
            comboBoxFilterSRA.Location = new Point(94, 13);
            comboBoxFilterSRA.Name = "comboBoxFilterSRA";
            comboBoxFilterSRA.Size = new Size(151, 28);
            comboBoxFilterSRA.TabIndex = 1;
            // 
            // checkBoxClubRP
            // 
            checkBoxClubRP.AutoSize = true;
            checkBoxClubRP.Location = new Point(160, 362);
            checkBoxClubRP.Name = "checkBoxClubRP";
            checkBoxClubRP.Size = new Size(69, 24);
            checkBoxClubRP.TabIndex = 12;
            checkBoxClubRP.Text = "מועדון";
            checkBoxClubRP.UseVisualStyleBackColor = true;
            // 
            // dateTimePickerFinishRP
            // 
            dateTimePickerFinishRP.Location = new Point(27, 301);
            dateTimePickerFinishRP.Name = "dateTimePickerFinishRP";
            dateTimePickerFinishRP.Size = new Size(229, 27);
            dateTimePickerFinishRP.TabIndex = 11;
            // 
            // dateTimePickerStartRP
            // 
            dateTimePickerStartRP.Location = new Point(24, 258);
            dateTimePickerStartRP.Name = "dateTimePickerStartRP";
            dateTimePickerStartRP.Size = new Size(229, 27);
            dateTimePickerStartRP.TabIndex = 10;
            // 
            // numericUpDownPriceRP
            // 
            numericUpDownPriceRP.Location = new Point(92, 209);
            numericUpDownPriceRP.Name = "numericUpDownPriceRP";
            numericUpDownPriceRP.ReadOnly = true;
            numericUpDownPriceRP.Size = new Size(129, 27);
            numericUpDownPriceRP.TabIndex = 7;
            // 
            // textBoxCountRP
            // 
            textBoxCountRP.Location = new Point(94, 163);
            textBoxCountRP.Name = "textBoxCountRP";
            textBoxCountRP.Size = new Size(125, 27);
            textBoxCountRP.TabIndex = 5;
            // 
            // textBoxIdProductRP
            // 
            textBoxIdProductRP.Location = new Point(92, 107);
            textBoxIdProductRP.Name = "textBoxIdProductRP";
            textBoxIdProductRP.Size = new Size(125, 27);
            textBoxIdProductRP.TabIndex = 2;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(259, 64);
            label17.Name = "label17";
            label17.Size = new Size(85, 20);
            label17.TabIndex = 1;
            label17.Text = "מזהה מבצע";
            // 
            // buttonSD
            // 
            buttonSD.Location = new Point(182, 146);
            buttonSD.Name = "buttonSD";
            buttonSD.Size = new Size(94, 29);
            buttonSD.TabIndex = 2;
            buttonSD.Text = "מחק";
            buttonSD.UseVisualStyleBackColor = true;
            //buttonSD.Click += buttonSD_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(240, 81);
            label16.Name = "label16";
            label16.Size = new Size(85, 20);
            label16.TabIndex = 1;
            label16.Text = "מזהה מבצע";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(154, 20);
            label15.Name = "label15";
            label15.Size = new Size(95, 20);
            label15.TabIndex = 0;
            label15.Text = "מחיקת מבצע";
            // 
            // panelSaleReadAll
            // 
            panelSaleReadAll.Controls.Add(panelSaleDelete);
            panelSaleReadAll.Controls.Add(dataGridViewSRA);
            panelSaleReadAll.Location = new Point(37, 12);
            panelSaleReadAll.Name = "panelSaleReadAll";
            panelSaleReadAll.Size = new Size(386, 417);
            panelSaleReadAll.TabIndex = 4;
            // 
            // dataGridViewSRA
            // 
            dataGridViewSRA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSRA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSRA.Location = new Point(16, 135);
            dataGridViewSRA.Name = "dataGridViewSRA";
            dataGridViewSRA.ReadOnly = true;
            dataGridViewSRA.RowHeadersWidth = 51;
            dataGridViewSRA.RowTemplate.Height = 29;
            dataGridViewSRA.Size = new Size(300, 187);
            dataGridViewSRA.TabIndex = 0;
            // 
            // buttonIdSR_Click
            // 
            buttonSearchRead.Location = new Point(259, 13);
            buttonSearchRead.Name = "buttonIdSR_Click";
            buttonSearchRead.Size = new Size(94, 29);
            buttonSearchRead.TabIndex = 13;
            buttonSearchRead.Text = "חיפוש";
            buttonSearchRead.UseVisualStyleBackColor = true;
            // 
            // SaleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(895, 455);
            Controls.Add(panelSaleReadAll);
            Controls.Add(panelSaleUpdate);
            Controls.Add(panelSaleCreate);
            Controls.Add(buttonSaleUpdate);
            Controls.Add(buttonSaleCreate);
            Controls.Add(Showsalebtn);
            Controls.Add(buttonSaleReadAll);
            Controls.Add(buttonSaleDelete);
            Name = "SaleForm";
            Text = "SaleForm";
            //Load += SaleForm_Load;
            panelSaleCreate.ResumeLayout(false);
            panelSaleCreate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPriceSC).EndInit();
            panelSaleUpdate.ResumeLayout(false);
            panelSaleUpdate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPriceSU).EndInit();
            panelSaleDelete.ResumeLayout(false);
            panelSaleDelete.PerformLayout();
            panelSaleRead.ResumeLayout(false);
            panelSaleRead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPriceRP).EndInit();
            panelSaleReadAll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSRA).EndInit();
            ResumeLayout(false);


        }
        private System.Windows.Forms.Button btnIdSR;

        #endregion

        private Button buttonSaleDelete;
        private Button buttonSaleReadAll;
        private Button Showsalebtn;
        private Button buttonSaleCreate;
        private Button buttonSaleUpdate;
        private Panel panelSaleCreate;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxCountSC;
        private TextBox textBoxIdSC;
        private TextBox textBoxIdPR;
        private NumericUpDown numericUpDownPriceSC;
        private Panel panelSaleUpdate;
        private TextBox textBoxIdSU;
        private Label label8;
        private ComboBox textBoxIdProductSU;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private NumericUpDown numericUpDownPriceSU;
        private Button buttonSU;
        private Label label14;
        private TextBox textBoxCountSU;
        private DateTimePicker dateTimePickerFinishSU;
        private DateTimePicker dateTimePickerStartSU;
        private CheckBox checkBoxClubSU;
        private Button buttonSearch;
        private Panel panelSaleDelete;
        private Label label15;
        private TextBox textBoxIdRP;
        private Button buttonSD;
        private Label label16;
        private Panel panelSaleReadAll;
        private DataGridView dataGridViewSRA;
        private Panel panelSaleRead;
        private Label label18;
        private TextBox textBoxIdProductRP;
        private Label label17;
        private NumericUpDown numericUpDownPriceRP;
        private TextBox textBoxCountRP;
        private CheckBox checkBoxClubRP;
        private DateTimePicker dateTimePickerFinishRP;
        private DateTimePicker dateTimePickerStartRP;
        private DateTimePicker dateTimePickerDateFinish;
        private DateTimePicker dateTimePickerStart;
        private CheckBox checkBoxClubSC;
        private ComboBox comboBoxFilterSRA;
        private Button buttonSearchRead;
    }
}