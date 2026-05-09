using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UI
{
    public partial class MenuManager : Form
    {
        private BlApi.IBl _bl;
        public MenuManager(BlApi.IBl bl)
        {
            InitializeComponent();
            _bl = bl;

        }

        private void buttonCustomer_Click(object sender, EventArgs e)
        {
            CastumerForm customer = new CastumerForm();
            this.Hide();
            customer.FormClosed += FormClosed;
            customer.Show();
        }


        private void FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Show();

        }

        private void buttonProduct_Click(object sender, EventArgs e)
        {
            ProdactForm prodact = new ProdactForm();
            this.Hide();
            prodact.FormClosed += FormClosed;
            prodact.Show();
        }

    
        private void buttonSale_Click(object sender, EventArgs e)
        {
            SaleForm saleWindow = new SaleForm(_bl);
            this.Hide();
            saleWindow.FormClosed += (s, args) => this.Show();
            saleWindow.Show();
        }
        private void SaleForm_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void buttonSD_Click(object sender, EventArgs e) { }
        private void buttonSaleDelete_Click(object sender, EventArgs e) { }
    }
}
