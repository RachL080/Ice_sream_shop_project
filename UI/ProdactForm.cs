
using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class ProdactForm : Form
    {
        // שימוש ב-s_bl כדי להתאים לפורמט של Form1 ולמנוע שגיאות זיהוי
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private int _currentProductId;

        public ProdactForm()
        {
            InitializeComponent();
        }

        // --- 1. הוספה (Create) ---
        private void btnSaveNewProduct_Click(object sender, EventArgs e)
        {
            try
            {
                BO.Prodact newProd = new BO.Prodact(
                    int.Parse(textBoxCreateId.Text),      // id
                    textBoxCreateName.Text,             // productName
                    null,                               // productCategory (ניתן לשלוח null אם אין כרגע)
                    double.Parse(textBoxCreatePrice.Text), // price
                    0                                  
                );

                s_bl.Prodact.Create(newProd);
                MessageBox.Show("המוצר נוסף בהצלחה!");

                CloseAllPanels();
                buttonProductReadAll_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהוספה: " + ex.Message);
            }
        }

        // --- 2. עדכון (Update) ---
        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(textBoxUpdateId.Text);
                var product = s_bl.Prodact.Read(id);
                if (product != null)
                {
                    textBoxUpdateName.Text = product.productName;
                    textBoxUpdatePrice.Text = product.price.ToString();
                    _currentProductId = product.id;
                    MessageBox.Show("המוצר נמצא!");
                }
            }
            catch (Exception) { MessageBox.Show("מוצר לא נמצא"); }
        }

        private void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                BO.Prodact updatedProd = new BO.Prodact(
                    _currentProductId,                  // מזהה המוצר שנשמר בחיפוש
                    textBoxUpdateName.Text,             // שם מעודכן מהתיקסטבוקס
                    null,                               // קטגוריה (ניתן לשלוח null או את הערך הקודם)
                    double.Parse(textBoxUpdatePrice.Text), // מחיר מעודכן
                    0                              
                );

                s_bl.Prodact.Update(updatedProd); // קריאה לשכבת הלוגיקה לעדכון
                MessageBox.Show("המוצר עודכן בהצלחה!");

                CloseAllPanels(); // סגירת הפנאלים
                buttonProductReadAll_Click(sender, e); // רענון הטבלה
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעדכון: " + ex.Message);
            }
        }

        // --- 3. מחיקה (Delete) ---
        private void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(textBoxDeleteId.Text);
                var result = MessageBox.Show($"למחוק את מוצר {id}?", "אישור", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    s_bl.Prodact.Delete(id);
                    MessageBox.Show("נמחק בהצלחה");
                    buttonProductReadAll_Click(sender, e);
                }
            }
            catch (Exception ex) { MessageBox.Show("שגיאה במחיקה: " + ex.Message); }
        }

        // --- 4. הצגה (Read) ---
        private void btnReadSingleProduct_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(textBoxReadId.Text);
                var product = s_bl.Prodact.Read(id);
                if (product != null)
                {
                    labelReadName.Text = $"שם: {product.productName} | מחיר: {product.price}";
                }
            }
            catch (Exception) { MessageBox.Show("שגיאה בחיפוש"); }
        }

        // פונקציות עזר שנדרשות כדי שהקוד ירוץ
        private void CloseAllPanels()
        {
            // כאן את צריכה להוסיף את הלוגיקה שלך להסתרת הפנאלים (לדוגמה: panel1.Visible = false;)
        }

        // ודאי שקיימת פונקציה כזו המקושרת לכפתור הצגת כל המוצרים
        private void buttonProductReadAll_Click(object sender, EventArgs e)
        {
            // לוגיקה לרענון ה-DataGridView
        }

        // פונקציות ריקות כדי להשקיט את שגיאות ה-Designer
        private void textBoxCreatePrice_TextChanged(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void buttonProductCreate_Click(object sender, EventArgs e) { }
    }
}