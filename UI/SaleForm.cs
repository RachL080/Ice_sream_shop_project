

using BlApi;
using BO;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class SaleForm : Form
    {
        // הגדרת משתנה לקבלת שכבת הלוגיקה מהטופס הקודם
        private readonly IBl _bl;
        private int idSale;

        // עדכון הבנאי לקבלת ה-IBl - פותר את שגיאה CS1729
        public SaleForm(IBl bl)
        {
            InitializeComponent();
            _bl = bl; // שמירת המופע שהתקבל

            try
            {
                closeAllSalesPanel();
                panelSaleReadAll.Visible = true;
                // טעינת הנתונים הראשונית
                dataGridViewSRA.DataSource = _bl.Sale.ReadAll();
            }
            catch
            {
                MessageBox.Show("משהו השתבש בעת הצגת המבצעים");
            }
        }

        public void closeAllSalesPanel()
        {
            panelSaleCreate.Visible = false;
            panelSaleReadAll.Visible = false;
            panelSaleUpdate.Visible = false;
            panelSaleDelete.Visible = false;
            panelSaleRead.Visible = false;
        }

        // פונקציית הוספת מבצע חדש - פותרת את שגיאה CS7036
        private void buttonSaveSale_Click(object sender, EventArgs e)
        {
            try
            {
                // שליפת נתונים מהפקדים
                int idProduct = int.Parse(textBoxIdSC.Text);
                int count = int.Parse(textBoxCountSC.Text);
                double price = Convert.ToDouble(numericUpDownPriceSC.Value);
                bool club = checkBoxClubSC.Checked;
                DateTime start = dateTimePickerStart.Value;
                DateTime finish = dateTimePickerDateFinish.Value;

                // יצירת אובייקט באמצעות הבנאי עם הפרמטרים בסדר הנכון
                Sale newSale = new Sale(0, idProduct, count, price, club, start, finish);

                _bl.Sale.Create(newSale);

                MessageBox.Show("המבצע נוסף בהצלחה!");

                // רענון התצוגה וניקוי שדות
                buttonSaleReadAll_Click(sender, e);
                ClearCreateFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("משהו השתבש בעת הוספת המבצע: " + ex.Message);
            }
        }

        private void buttonIdSR_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(textBoxIdRP.Text, out int id))
                {
                    Sale sale = _bl.Sale.Read(id);

                    textBoxIdProductRP.Text = sale.ProductId.ToString();
                    textBoxCountRP.Text = sale.RequiredAmount.ToString();
                    numericUpDownPriceRP.Value = (decimal)sale.SalePrice;

                    // עדכון תאריך התחלה
                    dateTimePickerStartRP.Value = sale.BeginSale;

                    // טיפול ב-EndSale (Nullable DateTime)
                    if (sale.EndSale.HasValue)
                    {
                        dateTimePickerFinishRP.Value = sale.EndSale.Value;
                    }
                    else
                    {
                        // אם אין תאריך סיום, אפשר לקבוע תאריך ברירת מחדל כמו היום
                        dateTimePickerFinishRP.Value = DateTime.Now;
                    }

                    checkBoxClubRP.Checked = sale.OnlyClub;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("הצגת מבצע נכשלה: " + ex.Message);
            }
        }
        private void buttonSaleReadAll_Click(object sender, EventArgs e)
        {
            closeAllSalesPanel();
            panelSaleReadAll.Visible = true;
            dataGridViewSRA.DataSource = _bl.Sale.ReadAll();
        }

        private void ClearCreateFields()
        {
            textBoxIdSC.Text = "";
            textBoxCountSC.Text = "";
            numericUpDownPriceSC.Value = 0;
            checkBoxClubSC.Checked = false;
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerDateFinish.Value = DateTime.Now;
        }

        // --- שאר אירועי הכפתורים למעבר בין פאנלים ---
        private void buttonSaleCreate_Click(object sender, EventArgs e)
        {
            closeAllSalesPanel();
            panelSaleCreate.Visible = true;
        }

        private void buttonSaleUpdate_Click(object sender, EventArgs e)
        {
            closeAllSalesPanel();
            panelSaleUpdate.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            closeAllSalesPanel();
            panelSaleRead.Visible = true;
        }
    }
}