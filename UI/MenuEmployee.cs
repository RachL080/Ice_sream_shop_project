using BlApi;
using BO;
using System.Windows.Forms;

namespace UI
{
    public partial class MenuEmployee : Form
    {
        private readonly IBl _bl = Factory.Get();
        Order order;
        public MenuEmployee()
        {
            InitializeComponent();
            closeAllPanel();
            panelStartOrder.Visible = true;
        }
        public void closeAllPanel()
        {
            panelStartOrder.Visible = false;
            panelCategory.Visible = false;
            panelShowProduct.Visible = false;
            panelOrderFinish.Visible = false;
        }
        private void Extrasbtn_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelShowProduct.Visible = true;
            dataGridViewShowProduct.DataSource = _bl.Prodact.ReadAll(p => p.productCategory == category.תוספות);
        }
        private void drinkingbtn_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelShowProduct.Visible = true;
            dataGridViewShowProduct.DataSource = _bl.Prodact.ReadAll(p => p.productCategory == category.שתיה);
        }
        private void Icecreamsbtn_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelShowProduct.Visible = true;
            dataGridViewShowProduct.DataSource = _bl.Prodact.ReadAll(p => p.productCategory == category.גלידות);
        }
        private void Wafflesbtn_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelShowProduct.Visible = true;
            dataGridViewShowProduct.DataSource = _bl.Prodact.ReadAll(p => p.productCategory == category.וופלים);
        }
        private void Acesbtn_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelShowProduct.Visible = true;
            dataGridViewShowProduct.DataSource = _bl.Prodact.ReadAll(p => p.productCategory == category.אייסים);
        }
        private void buttonStartOrder_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelCategory.Visible = true;
            order = new Order();
            order.favorite = checkBoxClub.Checked;
        }
        private void buttonAddToOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewShowProduct.SelectedRows.Count == 1)
                {
                    DataGridViewRow selectedRow = dataGridViewShowProduct.SelectedRows[0];
                    int productId = Convert.ToInt32(selectedRow.Cells["IdProduct"].Value);
                    string productName = selectedRow.Cells["Name"].Value.ToString();
                    category category = (category)Enum.Parse(typeof(category), (selectedRow.Cells["Category"].Value.ToString()));
                    double productPrice = Convert.ToDouble(selectedRow.Cells["Price"].Value);
                    int amountInStock = Convert.ToInt32(selectedRow.Cells["AmountInStock"].Value);
                    Prodact selectedProduct = new Prodact(productId, productName, category, productPrice, amountInStock);
                    int amount = Convert.ToInt32(numericUpDownAmountProduct.Value);
                    List<SaleInProdact> sales = _bl.Order.AddPoductToOrder(selectedProduct.id, amount, order);
                    if (sales.Count > 0)
                    {
                        foreach (SaleInProdact sale in sales)
                        {
                            MessageBox.Show($"מבצע!! {sale.Amount} ב{sale.Price}");
                        }
                    }
                    MessageBox.Show("המוצר נוסף להזמנה");
                    closeAllPanel();
                    panelCategory.Visible = true;
                }
                else
                {
                    if (dataGridViewShowProduct.SelectedRows.Count < 0)
                        MessageBox.Show("מוצר לא נבחר");
                    else
                        MessageBox.Show("בחר מוצר אחד בלבד");
                }
            }
            catch
            {
                MessageBox.Show("הוספת המוצר נכשלה");
            }

        }
        private void buttonFinishOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewShowProduct.SelectedRows.Count == 1)
                {
                    DataGridViewRow selectedRow = dataGridViewShowProduct.SelectedRows[0];
                    int productId = Convert.ToInt32(selectedRow.Cells["IdProduct"].Value);
                    string productName = selectedRow.Cells["Name"].Value.ToString();
                    category category = (category)Enum.Parse(typeof(category), (selectedRow.Cells["Category"].Value.ToString()));
                    double productPrice = Convert.ToDouble(selectedRow.Cells["Price"].Value);
                    int amountInStock = Convert.ToInt32(selectedRow.Cells["AmountInStock"].Value);
                    Prodact selectedProduct = new Prodact(productId, productName, category, productPrice, amountInStock);
                    int amount = Convert.ToInt32(numericUpDownAmountProduct.Value);
                    List<SaleInProdact> sales = _bl.Order.AddPoductToOrder(selectedProduct.id, amount, order);
                    if (sales.Count > 0)
                    {
                        foreach (SaleInProdact sale in sales)
                        {
                            MessageBox.Show($"מבצע!! {sale.Amount} ב{sale.Price}");
                        }
                    }
                    MessageBox.Show("המוצר נוסף להזמנה");
                }
                else
                {
                    if (dataGridViewShowProduct.SelectedRows.Count < 0)
                        MessageBox.Show("מוצר לא נבחר");
                    else
                        MessageBox.Show("בחר מוצר אחד בלבד");
                }
            }
            catch
            {
                MessageBox.Show("הוספת המוצר נכשלה");
            }
            closeAllPanel();
            panelOrderFinish.Visible = true;
            _bl.Order.DoOrder(order);
            dataGridViewProductInOrder.DataSource = order.products;
            labelShowPrice.Text = order.finalPrice.ToString();
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            closeAllPanel();
            panelCategory.Visible = true;
        }
        private void buttonFinishOrderMenu_Click(object sender, EventArgs e)
        {
            try
            {
                closeAllPanel();
                panelOrderFinish.Visible = true;
                _bl.Order.DoOrder(order);
                dataGridViewProductInOrder.DataSource = order.products;
                labelShowPrice.Text = order.finalPrice.ToString();
            }
            catch
            {
                MessageBox.Show("הזמנה נכשלה");
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
