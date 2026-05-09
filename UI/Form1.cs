////namespace UI
////{
////    public partial class Form1 : Form
////    {
////        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
////        public Form1()
////        {
////            InitializeComponent();
////        }

////        private void Form1_Load(object sender, EventArgs e)
////        {
////            this.Show();
////        }

////        private void InitializeComponent()
////        {
////            managementbtn = new Button();
////            buybtn = new Button();
////            SuspendLayout();
////            // 
////            // managementbtn
////            // 
////            managementbtn.Location = new Point(93, 98);
////            managementbtn.Name = "managementbtn";
////            managementbtn.Size = new Size(94, 29);
////            managementbtn.TabIndex = 0;
////            managementbtn.Text = "ניהול מלאי";
////            managementbtn.UseVisualStyleBackColor = true;
////            // 
////            // buybtn
////            // 
////            buybtn.Location = new Point(93, 148);
////            buybtn.Name = "buybtn";
////            buybtn.Size = new Size(94, 29);
////            buybtn.TabIndex = 1;
////            buybtn.Text = "ביצוע קניה";
////            buybtn.UseVisualStyleBackColor = true;
////            // 
////            // Form1
////            // 
////            ClientSize = new Size(282, 253);
////            Controls.Add(buybtn);
////            Controls.Add(managementbtn);
////            Name = "Form1";
////            ResumeLayout(false);
////        }

////        //private void button1_Click(object sender, EventArgs e)
////        //{
////        //    // שימוש בשם המדויק שמופיע אצלך ב-Solution Explorer
////        //    var productList = new ProductListWindow();
////        //    productList.Show();
////        //}
////        private void button1_Click_Click(object sender, EventArgs e)
////        {
////            MenuEmployee menu = new MenuEmployee();
////            this.Hide();
////            menu.FormClosed += Form1_Load;
////            menu.Show();
////        }

////        private void button2_Click_Click(object sender, EventArgs e)
////        {
////            MenuManager menu = new MenuManager();
////            this.Hide();
////            menu.FormClosed += Form1_Load;
////            menu.Show();
////        }

////        private Button managementbtn;
////        private Button buybtn; Form1
////    }
////}
//namespace UI
//{
//    public partial class Form1 : Form
//    {
//        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

//        public Form1()
//        {
//            InitializeComponent(); // עכשיו זה יזוהה כי המתודה מוגדרת למטה
//        }

//        private void InitializeComponent()
//        {
//            this.managementbtn = new System.Windows.Forms.Button();
//            this.buybtn = new System.Windows.Forms.Button();
//            this.SuspendLayout();

//            // managementbtn
//            this.managementbtn.Location = new System.Drawing.Point(93, 98);
//            this.managementbtn.Name = "managementbtn";
//            this.managementbtn.Size = new System.Drawing.Size(94, 29);
//            this.managementbtn.Text = "ניהול מלאי";
//            this.managementbtn.Click += new System.EventHandler(this.button1_Click);

//            // buybtn
//            this.buybtn.Location = new System.Drawing.Point(93, 148);
//            this.buybtn.Name = "buybtn";
//            this.buybtn.Size = new System.Drawing.Size(94, 29);
//            this.buybtn.Text = "ביצוע קניה";

//            // Form1
//            this.ClientSize = new System.Drawing.Size(282, 253);
//            this.Controls.Add(this.buybtn);
//            this.Controls.Add(this.managementbtn);
//            this.Name = "Form1";
//            this.ResumeLayout(false);
//        }

//        private void button1_Click(object sender, EventArgs e)
//        {
//            // ודאי ששם המחלקה כאן תואם לשם הטופס של המוצרים שלך
//            var productList = new MenuManager();
//            productList.Show();
//        }

//        // הגדרת המשתנים צריכה להיות כאן, בסוף המחלקה
//        private System.Windows.Forms.Button managementbtn;
//        private System.Windows.Forms.Button buybtn;
//    } // כאן נסגר ה-class
//} // כאן נסגר ה-namespace

namespace UI
{
    public partial class Form1 : Form
    {

        // הגדרת ה-BL ברמת המחלקה
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.managementbtn = new System.Windows.Forms.Button();
            this.buybtn = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // הגדרות כפתור ניהול מלאי
            this.managementbtn.Location = new System.Drawing.Point(93, 98);
            this.managementbtn.Name = "managementbtn";
            this.managementbtn.Size = new System.Drawing.Size(110, 40);
            this.managementbtn.Text = "ניהול מלאי";
            this.managementbtn.Click += new System.EventHandler(this.buttonManagement_Click);

            // הגדרות כפתור ביצוע קניה
            this.buybtn.Location = new System.Drawing.Point(93, 150);
            this.buybtn.Name = "buybtn";
            this.buybtn.Size = new System.Drawing.Size(110, 40);
            this.buybtn.Text = "ביצוע קניה";
            // הוספת האירוע החסר להפעלת הכפתור
            this.buybtn.Click += new System.EventHandler(this.buttonBuy_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Controls.Add(this.buybtn);
            this.Controls.Add(this.managementbtn);
            this.Name = "Form1";
            this.Text = "מערכת ניהול";
            this.ResumeLayout(false);
        }

        // פונקציה לפתיחת תפריט הניהול
        private void buttonManagement_Click(object sender, EventArgs e)
        {
            MenuManager menu = new MenuManager(s_bl);
            OpenChildForm(menu);
        }

        // פונקציה חדשה להפעלת כפתור ביצוע קניה
        private void buttonBuy_Click(object sender, EventArgs e)
        {
            // כאן תצטרכי לשנות את SaleForm לשם המדויק של טופס המכירה שלך
            // ודאי שהטופס מקבל את s_bl בקונסטרוקטור
            MenuEmployee saleWindow = new MenuEmployee();
            OpenChildForm(saleWindow);
        }

        // פונקציית עזר לניהול פתיחת טפסים
        private void OpenChildForm(Form childForm)
        {
            this.Hide();
            childForm.FormClosed += (s, args) => this.Show();
            childForm.Show();
        }

        private System.Windows.Forms.Button managementbtn;
        private System.Windows.Forms.Button buybtn;
    }
}

