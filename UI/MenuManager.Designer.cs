namespace UI
{
    partial class MenuManager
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
            buttonProduct = new Button();
            labelSale = new Button();
            labelCustomer = new Button();
            SuspendLayout();
            // 
            // buttonProduct
            // 
            buttonProduct.Location = new Point(152, 93);
            buttonProduct.Name = "buttonProduct";
            buttonProduct.Size = new Size(94, 29);
            buttonProduct.TabIndex = 0;
            buttonProduct.Text = "מוצרים";
            buttonProduct.UseVisualStyleBackColor = true;
            buttonProduct.Click += buttonProduct_Click;
            // 
            // labelSale
            // 
            labelSale.Location = new Point(382, 105);
            labelSale.Name = "labelSale";
            labelSale.Size = new Size(94, 29);
            labelSale.TabIndex = 1;
            labelSale.Text = "מבצעים";
            labelSale.UseVisualStyleBackColor = true;
            labelSale.Click += buttonSale_Click;
            // 
            // labelCustomer
            // 
            labelCustomer.Location = new Point(295, 228);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(94, 29);
            labelCustomer.TabIndex = 2;
            labelCustomer.Text = "לקוחות";
            labelCustomer.UseVisualStyleBackColor = true;
            labelCustomer.Click += buttonCustomer_Click;
            // 
            // MenuManager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelCustomer);
            Controls.Add(labelSale);
            Controls.Add(buttonProduct);
            Name = "MenuManager";
            Text = "MenuManager";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonProduct;
        private Button labelSale;
        private Button labelCustomer;
    }
}