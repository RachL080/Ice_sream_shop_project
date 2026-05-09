

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BO;    // גישה לאובייקטים של שכבת ה-Business
using BlApi; // גישה לממשק ה-Logic

namespace UI
{
    public partial class CastumerForm : Form
    {
        // שימוש בשם הממשק הנכון IBl (עם L קטנה)
        private readonly BlApi.IBl _blC = BlApi.Factory.Get();
        private int idCusomer;

        public CastumerForm()
        {
            InitializeComponent();
            try
            {
                closeAllCustomersPanel();
                if (panelCustomerReadAll != null)
                {
                    panelCustomerReadAll.Visible = true;
                    dataGridViewCR.DataSource = _bl.Custumer.ReadAll();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("משהו השתבש בעת טעינת הנתונים");
            }
        }

        // פונקציה לניהול הפנאלים - מוודאת שרק אחד מוצג בכל פעם
        public void closeAllCustomersPanel()
        {
            panelCustomerCreate.Visible = false;
            panelCustomerReadAll.Visible = false;
            panelCustomerUpdate.Visible = false;
            panelCustomerDelete.Visible = false;
            panelCustomerRead.Visible = false;
        }

        // --- ניווט בין פנאלים ---
        private void buttonCustomerCreate_Click(object sender, EventArgs e)
        {
            closeAllCustomersPanel();
            panelCustomerCreate.Visible = true;
        }

        private void buttonCustomerUpdate_Click(object sender, EventArgs e)
        {
            closeAllCustomersPanel();
            panelCustomerUpdate.Visible = true;
        }

        private void buttonCustomerDelete_Click(object sender, EventArgs e)
        {
            closeAllCustomersPanel();
            panelCustomerDelete.Visible = true;
        }

        private void buttonCustomerReadAll_Click(object sender, EventArgs e)
        {
            try
            {
                closeAllCustomersPanel();
                panelCustomerReadAll.Visible = true;
                dataGridViewCR.DataSource = _bl.Custumer.ReadAll();
            }
            catch (Exception) { MessageBox.Show("שגיאה בהצגת הלקוחות"); }
        }

        // --- פעולות CRUD ---

        // חיפוש לקוח לפני עדכון
        private void buttonIdCU_Click(object sender, EventArgs e)
        {
            try
            {
                // שימוש בשם המחלקה הנכון Customer מתוך BO
                var customer = _bl.Custumer.Read(int.Parse(textBoxIdCU.Text));
                if (customer != null)
                {
                    idCusomer = customer.id; // ודאי שזה Id או id לפי ה-BO שלך
                    textBoxNameCU.Text = customer.name;
                    textBoxPhoneCU.Text = customer.phone.ToString();
                    textBoxAddressCU.Text = customer.adress;
                }
            }
            catch (Exception) { MessageBox.Show("לקוח לא נמצא"); }
        }

        // ביצוע עדכון
        private void buttonCU_Click(object sender, EventArgs e)
        {
            try
            {
                // יצירת אובייקט חדש עם המרה מתאימה של סוגי הנתונים
                // אנו מעבירים את הפרמטרים ישירות לבנאי לפי הסדר הנדרש
                BO.Castumer customer = new BO.Castumer(
                    idCusomer,                               // מזהה הלקוח (int)
                    textBoxNameCU.Text,                      // שם הלקוח (string)
                    textBoxAddressCU.Text,                   // כתובת הלקוח (string)
                    int.Parse(textBoxPhoneCU.Text)           // המרת טקסט הטלפון למספר (int)
                );

                // שליחה לעדכון ב-BL
                _bl.Custumer.Update(customer);

                MessageBox.Show("העדכון בוצע בהצלחה!");

                // רענון הטבלה לאחר העדכון
                RefreshDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("העדכון נכשל: " + ex.Message);
            }
        }

        // מחיקת לקוח
        private void buttonCD_Click(object sender, EventArgs e)
        {
            try
            {
                _bl.Custumer.Delete(int.Parse(textBoxIdCD.Text));
                MessageBox.Show("הלקוח נמחק");
                buttonCustomerReadAll_Click(sender, e);
            }
            catch (Exception) { MessageBox.Show("מחיקה נכשלה"); }
        }

        // הוספת לקוח חדש
        private void buttonSaveCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                // יצירת אובייקט חדש באמצעות הבנאי עם הפרמטרים המתאימים
                // השגיאה CS7036 נגרמה כי הבנאי מצפה לקבל ערכים בתוך הסוגריים העגולים
                BO.Castumer newCustomer = new BO.Castumer(
                    int.Parse(textBoxIdCC.Text),    // המרת טקסט המזהה למספר (int)
                    textBoxNameCC.Text,             // שם הלקוח (string)
                    textBoxAddressCC.Text,          // כתובת הלקוח (string)
                    int.Parse(textBoxPhoneCC.Text)  // המרת טקסט הטלפון למספר (int)
                );

                // קריאה לשכבת ה-BL ליצירת הלקוח
                _bl.Custumer.Create(newCustomer);

                MessageBox.Show("הלקוח נוסף בהצלחה!");

                // רענון התצוגה (אם קיים כפתור כזה)
                buttonCustomerReadAll_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ההוספה נכשלה: " + ex.Message);
            }
        }

        // סינון
        private void buttonFilterCRA_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewCR.DataSource = _bl.Custumer.ReadAll(c => c.name.StartsWith(textBoxFilterCRA.Text));
            }
            catch (Exception) { MessageBox.Show("סינון נכשל"); }
        }

        private Panel panelCustomerCreate;
        private TextBox textBoxAddressCC;
        private TextBox textBoxPhoneCC;
        private TextBox textBoxNameCC;
        private Label Lable1;
        private Label label1;
        private TextBox textBoxIdCC;
        private Panel panelCustomerUpdate;
        private Panel panelCustomerDelete;
        private Panel panelCustomerReadAll;
        private Panel panelCustomerRead;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelCustomerCreate = new Panel();
            panelCustomerUpdate = new Panel();
            panelCustomerDelete = new Panel();
            panelCustomerReadAll = new Panel();
            panelCustomerRead = new Panel();
            textBoxIdCC = new TextBox();
            label1 = new Label();
            Lable1 = new Label();
            textBoxNameCC = new TextBox();
            textBoxPhoneCC = new TextBox();
            textBoxAddressCC = new TextBox();
            label2 = new Label();
            label3 = new Label();
            buttonSaveCustomer = new Button();
            textBoxIdCU = new TextBox();
            label4 = new Label();
            buttonIdCU = new Button();
            textBoxNameCU = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBoxPhoneCU = new TextBox();
            textBoxAddressCU = new TextBox();
            label7 = new Label();
            buttonCU = new Button();
            errorProvider1 = new ErrorProvider(components);
            dataGridViewCR = new DataGridView();
            textBoxFilterCRA = new TextBox();
            label8 = new Label();
            buttonFilterCRA = new Button();
            textBoxIdCD = new TextBox();
            label9 = new Label();
            buttonCD = new Button();
            textBoxIdCR = new TextBox();
            label10 = new Label();
            buttonCR = new Button();
            panelCustomerCreate.SuspendLayout();
            panelCustomerUpdate.SuspendLayout();
            panelCustomerDelete.SuspendLayout();
            panelCustomerReadAll.SuspendLayout();
            panelCustomerRead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCR).BeginInit();
            SuspendLayout();
            // 
            // panelCustomerCreate
            // 
            panelCustomerCreate.Controls.Add(buttonSaveCustomer);
            panelCustomerCreate.Controls.Add(label3);
            panelCustomerCreate.Controls.Add(label2);
            panelCustomerCreate.Controls.Add(textBoxAddressCC);
            panelCustomerCreate.Controls.Add(textBoxPhoneCC);
            panelCustomerCreate.Controls.Add(textBoxNameCC);
            panelCustomerCreate.Controls.Add(Lable1);
            panelCustomerCreate.Controls.Add(label1);
            panelCustomerCreate.Controls.Add(textBoxIdCC);
            panelCustomerCreate.Location = new Point(12, 12);
            panelCustomerCreate.Name = "panelCustomerCreate";
            panelCustomerCreate.Size = new Size(315, 190);
            panelCustomerCreate.TabIndex = 0;
            // 
            // panelCustomerUpdate
            // 
            panelCustomerUpdate.Controls.Add(buttonCU);
            panelCustomerUpdate.Controls.Add(label7);
            panelCustomerUpdate.Controls.Add(textBoxAddressCU);
            panelCustomerUpdate.Controls.Add(textBoxPhoneCU);
            panelCustomerUpdate.Controls.Add(label6);
            panelCustomerUpdate.Controls.Add(label5);
            panelCustomerUpdate.Controls.Add(textBoxNameCU);
            panelCustomerUpdate.Controls.Add(buttonIdCU);
            panelCustomerUpdate.Controls.Add(label4);
            panelCustomerUpdate.Controls.Add(textBoxIdCU);
            panelCustomerUpdate.Location = new Point(12, 196);
            panelCustomerUpdate.Name = "panelCustomerUpdate";
            panelCustomerUpdate.Size = new Size(349, 247);
            panelCustomerUpdate.TabIndex = 1;
            // 
            // panelCustomerDelete
            // 
            panelCustomerDelete.Controls.Add(buttonCD);
            panelCustomerDelete.Controls.Add(label9);
            panelCustomerDelete.Controls.Add(textBoxIdCD);
            panelCustomerDelete.Location = new Point(836, 29);
            panelCustomerDelete.Name = "panelCustomerDelete";
            panelCustomerDelete.Size = new Size(339, 201);
            panelCustomerDelete.TabIndex = 2;
            // 
            // panelCustomerReadAll
            // 
            panelCustomerReadAll.Controls.Add(buttonFilterCRA);
            panelCustomerReadAll.Controls.Add(label8);
            panelCustomerReadAll.Controls.Add(textBoxFilterCRA);
            panelCustomerReadAll.Controls.Add(dataGridViewCR);
            panelCustomerReadAll.Location = new Point(440, 12);
            panelCustomerReadAll.Name = "panelCustomerReadAll";
            panelCustomerReadAll.Size = new Size(346, 252);
            panelCustomerReadAll.TabIndex = 3;
            // 
            // panelCustomerRead
            // 
            panelCustomerRead.Controls.Add(buttonCR);
            panelCustomerRead.Controls.Add(label10);
            panelCustomerRead.Controls.Add(textBoxIdCR);
            panelCustomerRead.Location = new Point(458, 270);
            panelCustomerRead.Name = "panelCustomerRead";
            panelCustomerRead.Size = new Size(442, 167);
            panelCustomerRead.TabIndex = 4;
            // 
            // textBoxIdCC
            // 
            textBoxIdCC.Location = new Point(45, 41);
            textBoxIdCC.Name = "textBoxIdCC";
            textBoxIdCC.Size = new Size(125, 27);
            textBoxIdCC.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 6);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 1;
            label1.Text = "תעודת זהות";
            // 
            // Lable1
            // 
            Lable1.AutoSize = true;
            Lable1.Location = new Point(119, 71);
            Lable1.Name = "Lable1";
            Lable1.Size = new Size(31, 20);
            Lable1.TabIndex = 2;
            Lable1.Text = "שם";
            // 
            // textBoxNameCC
            // 
            textBoxNameCC.Location = new Point(45, 94);
            textBoxNameCC.Name = "textBoxNameCC";
            textBoxNameCC.Size = new Size(125, 27);
            textBoxNameCC.TabIndex = 3;
            // 
            // textBoxPhoneCC
            // 
            textBoxPhoneCC.Location = new Point(45, 136);
            textBoxPhoneCC.Name = "textBoxPhoneCC";
            textBoxPhoneCC.Size = new Size(125, 27);
            textBoxPhoneCC.TabIndex = 4;
            // 
            // textBoxAddressCC
            // 
            textBoxAddressCC.Location = new Point(45, 178);
            textBoxAddressCC.Name = "textBoxAddressCC";
            textBoxAddressCC.Size = new Size(125, 27);
            textBoxAddressCC.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(125, 119);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 6;
            label2.Text = "טלפון";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(134, 161);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 7;
            label3.Text = "כתובת";
            // 
            // buttonSaveCustomer
            // 
            buttonSaveCustomer.Location = new Point(221, 176);
            buttonSaveCustomer.Name = "buttonSaveCustomer";
            buttonSaveCustomer.Size = new Size(94, 29);
            buttonSaveCustomer.TabIndex = 8;
            buttonSaveCustomer.Text = "שמירה";
            buttonSaveCustomer.UseVisualStyleBackColor = true;
            buttonSaveCustomer.Click += buttonSaveCustomer_Click;
            // 
            // textBoxIdCU
            // 
            textBoxIdCU.Location = new Point(108, 41);
            textBoxIdCU.Name = "textBoxIdCU";
            textBoxIdCU.Size = new Size(125, 27);
            textBoxIdCU.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(148, 18);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 1;
            label4.Text = "מספר מזהה";
            // 
            // buttonIdCU
            // 
            buttonIdCU.Location = new Point(240, 178);
            buttonIdCU.Name = "buttonIdCU";
            buttonIdCU.Size = new Size(94, 29);
            buttonIdCU.TabIndex = 2;
            buttonIdCU.Text = "חיפוש";
            buttonIdCU.UseVisualStyleBackColor = true;
            buttonIdCU.Click += buttonIdCU_Click;
            // 
            // textBoxNameCU
            // 
            textBoxNameCU.Location = new Point(108, 75);
            textBoxNameCU.Name = "textBoxNameCU";
            textBoxNameCU.Size = new Size(125, 27);
            textBoxNameCU.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(241, 76);
            label5.Name = "label5";
            label5.Size = new Size(31, 20);
            label5.TabIndex = 4;
            label5.Text = "שם";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(241, 114);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 5;
            label6.Text = "טלפון";
            // 
            // textBoxPhoneCU
            // 
            textBoxPhoneCU.Location = new Point(110, 112);
            textBoxPhoneCU.Name = "textBoxPhoneCU";
            textBoxPhoneCU.Size = new Size(125, 27);
            textBoxPhoneCU.TabIndex = 6;
            // 
            // textBoxAddressCU
            // 
            textBoxAddressCU.Location = new Point(110, 154);
            textBoxAddressCU.Name = "textBoxAddressCU";
            textBoxAddressCU.Size = new Size(125, 27);
            textBoxAddressCU.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(265, 155);
            label7.Name = "label7";
            label7.Size = new Size(52, 20);
            label7.TabIndex = 8;
            label7.Text = "כתובת";
            // 
            // buttonCU
            // 
            buttonCU.Location = new Point(97, 194);
            buttonCU.Name = "buttonCU";
            buttonCU.Size = new Size(94, 29);
            buttonCU.TabIndex = 9;
            buttonCU.Text = "אישור";
            buttonCU.UseVisualStyleBackColor = true;
            buttonCU.Visible = false;
            buttonCU.Click += buttonCU_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dataGridViewCR
            // 
            dataGridViewCR.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCR.Location = new Point(74, 15);
            dataGridViewCR.Name = "dataGridViewCR";
            dataGridViewCR.RowHeadersWidth = 51;
            dataGridViewCR.RowTemplate.Height = 29;
            dataGridViewCR.Size = new Size(128, 67);
            dataGridViewCR.TabIndex = 0;
            // 
            // textBoxFilterCRA
            // 
            textBoxFilterCRA.Location = new Point(77, 116);
            textBoxFilterCRA.Name = "textBoxFilterCRA";
            textBoxFilterCRA.Size = new Size(125, 27);
            textBoxFilterCRA.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(225, 119);
            label8.Name = "label8";
            label8.Size = new Size(45, 20);
            label8.TabIndex = 2;
            label8.Text = "לסינון";
            // 
            // buttonFilterCRA
            // 
            buttonFilterCRA.Location = new Point(77, 172);
            buttonFilterCRA.Name = "buttonFilterCRA";
            buttonFilterCRA.Size = new Size(179, 29);
            buttonFilterCRA.TabIndex = 3;
            buttonFilterCRA.Text = "כפתור הסינון";
            buttonFilterCRA.UseVisualStyleBackColor = true;
            buttonFilterCRA.Click += buttonFilterCRA_Click;
            // 
            // textBoxIdCD
            // 
            textBoxIdCD.Location = new Point(65, 38);
            textBoxIdCD.Name = "textBoxIdCD";
            textBoxIdCD.Size = new Size(125, 27);
            textBoxIdCD.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(130, 4);
            label9.Name = "label9";
            label9.Size = new Size(92, 20);
            label9.TabIndex = 1;
            label9.Text = "מזהה מחיקה";
            // 
            // buttonCD
            // 
            buttonCD.Location = new Point(93, 93);
            buttonCD.Name = "buttonCD";
            buttonCD.Size = new Size(94, 29);
            buttonCD.TabIndex = 2;
            buttonCD.Text = "למחיקה";
            buttonCD.UseVisualStyleBackColor = true;
            buttonCD.Click += buttonCD_Click;
            // 
            // textBoxIdCR
            // 
            textBoxIdCR.Location = new Point(3, 26);
            textBoxIdCR.Name = "textBoxIdCR";
            textBoxIdCR.Size = new Size(125, 27);
            textBoxIdCR.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(146, 33);
            label10.Name = "label10";
            label10.Size = new Size(127, 20);
            label10.TabIndex = 1;
            label10.Text = "הקשת מזהה לקוח";
            // 
            // buttonCR
            // 
            buttonCR.Location = new Point(69, 70);
            buttonCR.Name = "buttonCR";
            buttonCR.Size = new Size(234, 29);
            buttonCR.TabIndex = 2;
            buttonCR.Text = "להצגת הנתונים";
            buttonCR.UseVisualStyleBackColor = true;
            // 
            // CastumerForm
            // 
            ClientSize = new Size(1187, 455);
            Controls.Add(panelCustomerRead);
            Controls.Add(panelCustomerReadAll);
            Controls.Add(panelCustomerDelete);
            Controls.Add(panelCustomerUpdate);
            Controls.Add(panelCustomerCreate);
            Name = "CastumerForm";
            panelCustomerCreate.ResumeLayout(false);
            panelCustomerCreate.PerformLayout();
            panelCustomerUpdate.ResumeLayout(false);
            panelCustomerUpdate.PerformLayout();
            panelCustomerDelete.ResumeLayout(false);
            panelCustomerDelete.PerformLayout();
            panelCustomerReadAll.ResumeLayout(false);
            panelCustomerReadAll.PerformLayout();
            panelCustomerRead.ResumeLayout(false);
            panelCustomerRead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCR).EndInit();
            ResumeLayout(false);
        }

        private Button buttonSaveCustomer;
        private Label label3;
        private Label label2;
        private Button buttonCU;
        private Label label7;
        private TextBox textBoxAddressCU;
        private TextBox textBoxPhoneCU;
        private Label label6;
        private Label label5;
        private TextBox textBoxNameCU;
        private Button buttonIdCU;
        private Label label4;
        private TextBox textBoxIdCU;
        private Button buttonCD;
        private Label label9;
        private TextBox textBoxIdCD;
        private Button buttonFilterCRA;
        private Label label8;
        private TextBox textBoxFilterCRA;
        private DataGridView dataGridViewCR;
        private ErrorProvider errorProvider1;
        private System.ComponentModel.IContainer components;
        private Button buttonCR;
        private Label label10;
        private TextBox textBoxIdCR;
    }
}
