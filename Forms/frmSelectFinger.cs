using System;
using System.Drawing;
using System.Windows.Forms;

namespace DF_Manager
{
    public partial class frmSelectFinger : Form
    {
        public int SelectedFingerIndex { get; private set; } = 1; // سبابة اليد اليمنى افتراضياً
        public string SelectedFingerName { get; private set; } = "سبابة اليد اليمنى";

        private ComboBox cmbFingers;
        private Label lblEmpInfo;
        private Button btnStart;
        private Button btnCancel;

        public frmSelectFinger(string enrollNumber, string empName)
        {
            InitializeComponentCustom(enrollNumber, empName);
        }

        private void InitializeComponentCustom(string enrollNumber, string empName)
        {
            this.Text = "تحديد إصبع البصمة للتسجيل";
            this.Size = new Size(460, 290);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Tahoma", 9.5F);

            // لوحة العنوان العلوية
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(24, 32, 47)
            };
            Label lblTitle = new Label
            {
                Text = "تسجيل بصمة إصبع جديدة على الجهاز",
                ForeColor = Color.White,
                Font = new Font("Tahoma", 10F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // بيانات الموظف
            lblEmpInfo = new Label
            {
                Text = $"الموظف المستهدف: [{enrollNumber}] - {empName}",
                Location = new Point(25, 75),
                Size = new Size(400, 22),
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(2, 132, 199)
            };
            this.Controls.Add(lblEmpInfo);

            // تسمية قائمة الأصابع
            Label lblFingerSelect = new Label
            {
                Text = "اختر الإصبع المراد تعريفه وبصمته:",
                Location = new Point(25, 105),
                Size = new Size(250, 20),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            this.Controls.Add(lblFingerSelect);

            // قائمة أصابع اليدين (وفق الترتيب والترميز القياسي لـ ZKTeco من 0 إلى 9)
            cmbFingers = new ComboBox
            {
                Location = new Point(25, 130),
                Size = new Size(395, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Tahoma", 10F)
            };

            cmbFingers.Items.Add(new FingerItem(1, "سبابة اليد اليمنى (Right Index) - الموصى بها"));
            cmbFingers.Items.Add(new FingerItem(0, "إبهام اليد اليمنى (Right Thumb)"));
            cmbFingers.Items.Add(new FingerItem(2, "وسطى اليد اليمنى (Right Middle)"));
            cmbFingers.Items.Add(new FingerItem(3, "بنصر اليد اليمنى (Right Ring)"));
            cmbFingers.Items.Add(new FingerItem(4, "خنصر اليد اليمنى (Right Little)"));
            cmbFingers.Items.Add(new FingerItem(6, "سبابة اليد اليسرى (Left Index) - الموصى بها"));
            cmbFingers.Items.Add(new FingerItem(5, "إبهام اليد اليسرى (Left Thumb)"));
            cmbFingers.Items.Add(new FingerItem(7, "وسطى اليد اليسرى (Left Middle)"));
            cmbFingers.Items.Add(new FingerItem(8, "بنصر اليد اليسرى (Left Ring)"));
            cmbFingers.Items.Add(new FingerItem(9, "خنصر اليد اليسرى (Left Little)"));

            cmbFingers.SelectedIndex = 0; // سبابة اليد اليمنى أولاً
            this.Controls.Add(cmbFingers);

            // زر بدء التسجيل
            btnStart = new Button
            {
                Text = "بدء التسجيل على جهاز البصمة",
                Location = new Point(160, 185),
                Size = new Size(260, 38),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += (s, e) =>
            {
                var selected = cmbFingers.SelectedItem as FingerItem;
                if (selected != null)
                {
                    SelectedFingerIndex = selected.Index;
                    SelectedFingerName = selected.Name;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
            this.Controls.Add(btnStart);

            // زر الإلغاء
            btnCancel = new Button
            {
                Text = "إلغاء",
                Location = new Point(25, 185),
                Size = new Size(125, 38),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
            this.Controls.Add(btnCancel);
        }

        private class FingerItem
        {
            public int Index { get; set; }
            public string Name { get; set; }

            public FingerItem(int index, string name)
            {
                Index = index;
                Name = name;
            }

            public override string ToString() => Name;
        }
    }
}