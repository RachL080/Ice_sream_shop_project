namespace UI
{
    partial class MenuEmployee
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
            drinkingbtn = new Button();
            Extrasbtn = new Button();
            Acesbtn = new Button();
            Wafflesbtn = new Button();
            Icecreamsbtn = new Button();
            buttonFinishOrderMenu = new Button();
            panelStartOrder = new Panel();
            checkBoxClub = new CheckBox();
            buttonStartOrder = new Button();
            panelCategory = new Panel();
            panelShowProduct = new Panel();
            dataGridViewShowProduct = new DataGridView();
            numericUpDownAmountProduct = new NumericUpDown();
            buttonAddToOrder = new Button();
            buttonFinishOrder = new Button();
            panelOrderFinish = new Panel();
            dataGridViewProductInOrder = new DataGridView();
            labelShowPrice = new Label();
            buttonBack = new Button();
            panelStartOrder.SuspendLayout();
            panelShowProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewShowProduct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmountProduct).BeginInit();
            panelOrderFinish.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProductInOrder).BeginInit();
            SuspendLayout();
            // 
            // drinkingbtn
            // 
            drinkingbtn.Location = new Point(255, 106);
            drinkingbtn.Name = "drinkingbtn";
            drinkingbtn.Size = new Size(94, 29);
            drinkingbtn.TabIndex = 0;
            drinkingbtn.Text = "שתיה";
            drinkingbtn.UseVisualStyleBackColor = true;
            // 
            // Extrasbtn
            // 
            Extrasbtn.Location = new Point(255, 53);
            Extrasbtn.Name = "Extrasbtn";
            Extrasbtn.Size = new Size(94, 29);
            Extrasbtn.TabIndex = 1;
            Extrasbtn.Text = "תוספות";
            Extrasbtn.UseVisualStyleBackColor = true;
            // 
            // Acesbtn
            // 
            Acesbtn.Location = new Point(255, 267);
            Acesbtn.Name = "Acesbtn";
            Acesbtn.Size = new Size(94, 29);
            Acesbtn.TabIndex = 2;
            Acesbtn.Text = "אייסים";
            Acesbtn.UseVisualStyleBackColor = true;
            // 
            // Wafflesbtn
            // 
            Wafflesbtn.Location = new Point(255, 209);
            Wafflesbtn.Name = "Wafflesbtn";
            Wafflesbtn.Size = new Size(94, 29);
            Wafflesbtn.TabIndex = 3;
            Wafflesbtn.Text = "וופלים";
            Wafflesbtn.UseVisualStyleBackColor = true;
            // 
            // Icecreamsbtn
            // 
            Icecreamsbtn.Location = new Point(255, 156);
            Icecreamsbtn.Name = "Icecreamsbtn";
            Icecreamsbtn.Size = new Size(94, 29);
            Icecreamsbtn.TabIndex = 4;
            Icecreamsbtn.Text = "גלידות";
            Icecreamsbtn.UseVisualStyleBackColor = true;
            // 
            // buttonFinishOrderMenu
            // 
            buttonFinishOrderMenu.Location = new Point(238, 340);
            buttonFinishOrderMenu.Name = "buttonFinishOrderMenu";
            buttonFinishOrderMenu.Size = new Size(140, 29);
            buttonFinishOrderMenu.TabIndex = 5;
            buttonFinishOrderMenu.Text = "סיום ההזמנה";
            buttonFinishOrderMenu.UseVisualStyleBackColor = true;
            // 
            // panelStartOrder
            // 
            panelStartOrder.Controls.Add(buttonStartOrder);
            panelStartOrder.Controls.Add(checkBoxClub);
            panelStartOrder.Location = new Point(499, 242);
            panelStartOrder.Name = "panelStartOrder";
            panelStartOrder.Size = new Size(250, 125);
            panelStartOrder.TabIndex = 6;
            // 
            // checkBoxClub
            // 
            checkBoxClub.AutoSize = true;
            checkBoxClub.Location = new Point(96, 51);
            checkBoxClub.Name = "checkBoxClub";
            checkBoxClub.Size = new Size(105, 24);
            checkBoxClub.TabIndex = 0;
            checkBoxClub.Text = "לקוח מועדון";
            checkBoxClub.UseVisualStyleBackColor = true;
            // 
            // buttonStartOrder
            // 
            buttonStartOrder.Location = new Point(32, 81);
            buttonStartOrder.Name = "buttonStartOrder";
            buttonStartOrder.Size = new Size(169, 29);
            buttonStartOrder.TabIndex = 1;
            buttonStartOrder.Text = "בחירת קטגוריות";
            buttonStartOrder.UseVisualStyleBackColor = true;
            // 
            // panelCategory
            // 
            panelCategory.Location = new Point(554, 10);
            panelCategory.Name = "panelCategory";
            panelCategory.Size = new Size(250, 125);
            panelCategory.TabIndex = 7;
            // 
            // panelShowProduct
            // 
            panelShowProduct.Controls.Add(buttonFinishOrder);
            panelShowProduct.Controls.Add(buttonAddToOrder);
            panelShowProduct.Controls.Add(numericUpDownAmountProduct);
            panelShowProduct.Controls.Add(dataGridViewShowProduct);
            panelShowProduct.Location = new Point(88, 93);
            panelShowProduct.Name = "panelShowProduct";
            panelShowProduct.Size = new Size(144, 311);
            panelShowProduct.TabIndex = 8;
            // 
            // dataGridViewShowProduct
            // 
            dataGridViewShowProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewShowProduct.Location = new Point(28, 178);
            dataGridViewShowProduct.Name = "dataGridViewShowProduct";
            dataGridViewShowProduct.RowHeadersWidth = 51;
            dataGridViewShowProduct.RowTemplate.Height = 29;
            dataGridViewShowProduct.Size = new Size(52, 46);
            dataGridViewShowProduct.TabIndex = 0;
            dataGridViewShowProduct.CellContentClick += dataGridView1_CellContentClick;
            // 
            // numericUpDownAmountProduct
            // 
            numericUpDownAmountProduct.Location = new Point(50, 15);
            numericUpDownAmountProduct.Name = "numericUpDownAmountProduct";
            numericUpDownAmountProduct.Size = new Size(67, 27);
            numericUpDownAmountProduct.TabIndex = 1;
            // 
            // buttonAddToOrder
            // 
            buttonAddToOrder.Location = new Point(28, 85);
            buttonAddToOrder.Name = "buttonAddToOrder";
            buttonAddToOrder.Size = new Size(89, 60);
            buttonAddToOrder.TabIndex = 2;
            buttonAddToOrder.Text = "הוספת מוצר";
            buttonAddToOrder.UseVisualStyleBackColor = true;
            // 
            // buttonFinishOrder
            // 
            buttonFinishOrder.Location = new Point(15, 238);
            buttonFinishOrder.Name = "buttonFinishOrder";
            buttonFinishOrder.Size = new Size(102, 58);
            buttonFinishOrder.TabIndex = 3;
            buttonFinishOrder.Text = "סיום הזמנה";
            buttonFinishOrder.UseVisualStyleBackColor = true;
            // 
            // panelOrderFinish
            // 
            panelOrderFinish.Controls.Add(buttonBack);
            panelOrderFinish.Controls.Add(labelShowPrice);
            panelOrderFinish.Controls.Add(dataGridViewProductInOrder);
            panelOrderFinish.Location = new Point(336, 124);
            panelOrderFinish.Name = "panelOrderFinish";
            panelOrderFinish.Size = new Size(250, 125);
            panelOrderFinish.TabIndex = 9;
            // 
            // dataGridViewProductInOrder
            // 
            dataGridViewProductInOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProductInOrder.Location = new Point(77, 24);
            dataGridViewProductInOrder.Name = "dataGridViewProductInOrder";
            dataGridViewProductInOrder.RowHeadersWidth = 51;
            dataGridViewProductInOrder.RowTemplate.Height = 29;
            dataGridViewProductInOrder.Size = new Size(131, 71);
            dataGridViewProductInOrder.TabIndex = 0;
            // 
            // labelShowPrice
            // 
            labelShowPrice.AutoSize = true;
            labelShowPrice.Location = new Point(27, 29);
            labelShowPrice.Name = "labelShowPrice";
            labelShowPrice.Size = new Size(50, 20);
            labelShowPrice.TabIndex = 1;
            labelShowPrice.Text = "label1";
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(32, 74);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(94, 29);
            buttonBack.TabIndex = 2;
            buttonBack.Text = "לחזרה";
            buttonBack.UseVisualStyleBackColor = true;
            // 
            // MenuEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelOrderFinish);
            Controls.Add(panelShowProduct);
            Controls.Add(panelCategory);
            Controls.Add(panelStartOrder);
            Controls.Add(buttonFinishOrderMenu);
            Controls.Add(Icecreamsbtn);
            Controls.Add(Wafflesbtn);
            Controls.Add(Acesbtn);
            Controls.Add(Extrasbtn);
            Controls.Add(drinkingbtn);
            Name = "MenuEmployee";
            Text = "MenuEmployee";
            panelStartOrder.ResumeLayout(false);
            panelStartOrder.PerformLayout();
            panelShowProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewShowProduct).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmountProduct).EndInit();
            panelOrderFinish.ResumeLayout(false);
            panelOrderFinish.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProductInOrder).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button drinkingbtn;
        private Button Extrasbtn;
        private Button Acesbtn;
        private Button Wafflesbtn;
        private Button Icecreamsbtn;
        private Button buttonFinishOrderMenu;
        private Panel panelStartOrder;
        private CheckBox checkBoxClub;
        private Button buttonStartOrder;
        private Panel panelCategory;
        private Panel panelShowProduct;
        private DataGridView dataGridViewShowProduct;
        private Button buttonFinishOrder;
        private Button buttonAddToOrder;
        private NumericUpDown numericUpDownAmountProduct;
        private Panel panelOrderFinish;
        private Button buttonBack;
        private Label labelShowPrice;
        private DataGridView dataGridViewProductInOrder;
    }
}