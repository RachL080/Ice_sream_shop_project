
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BO;
//using BL;
using BlApi;

namespace UI
{
    public partial class CastumerForm : Form
    {
        // המשתנים האלו צריכים להופיע כאן פעם אחת בלבד!
        private IBl _bl;
        private int _currentCustomerId;

        public CastumerForm(IBl bl)
        {
            InitializeComponent();
            _bl = bl;
            RefreshDataGrid();

            // ודאי שקיים כפתור בשם buttonCU במעצב
            if (buttonCU != null) buttonCU.Visible = false;
        }

        private void RefreshDataGrid()
        {
            try
            {
                // ודאי שהשם dataGridViewCustomers תואם לשם במעצב (Design)
                dataGridViewCR.DataSource = _bl.Custumer.ReadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת נתונים: {ex.Message}");
            }
        }

        private void buttonRead_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(textBoxIdCU.Text, out int id))
                {
                    var customer = _bl.Custumer.Read(id);
                    if (customer != null)
                    {
                        _currentCustomerId = customer.id;
                        textBoxNameCU.Text = customer.name;
                        textBoxPhoneCU.Text = customer.phone.ToString();
                        textBoxAddressCU.Text = customer.adress;
                        buttonCU.Visible = true;
                    }
                    else
                    {
                        MessageBox.Show("לקוח לא נמצא");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // שאר הפונקציות...
    }
}