using System.Drawing;
using System.Windows.Forms;

namespace TaskManagement
{
    public static class AppTheme
    {
        public static Color BackColor = Color.FromArgb(15, 17, 23);        
        public static Color PanelColor = Color.FromArgb(26, 29, 39);       
        public static Color BorderColor = Color.FromArgb(42, 45, 58);      

        public static Color AccentColor = Color.FromArgb(108, 92, 231);    
        public static Color AccentHoverColor = Color.FromArgb(129, 119, 234); 

        public static Color TextPrimary = Color.FromArgb(240, 240, 245);   
        public static Color TextSecondary = Color.FromArgb(148, 152, 168); 

        public static Font TitleFont = new Font("Tahoma", 14F, FontStyle.Bold);
        public static Font MainFont = new Font("Tahoma", 9.5F);
        public static Font BoldFont = new Font("Tahoma", 9.5F, FontStyle.Bold);

        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = BackColor;
            form.ForeColor = TextPrimary;
            form.Font = MainFont;
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;
        }

        public static void ApplyTheme(Control root)
        {
            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is Button btn)
                {
                    ApplyButtonTheme(btn);
                }
                else if (ctrl is TextBox txt)
                {
                    ApplyTextBoxTheme(txt);
                }
                else if (ctrl is Label lbl)
                {
                    ApplyLabelTheme(lbl);
                }
                else if (ctrl is ComboBox cmb)
                {
                    ApplyComboBoxTheme(cmb);
                }
                else if (ctrl is DataGridView dgv)
                {
                    ApplyDataGridViewTheme(dgv);
                }
                else
                {
                    ctrl.BackColor = BackColor;
                    ctrl.ForeColor = TextPrimary;
                    ctrl.Font = MainFont;
                }

                if (ctrl.HasChildren)
                {
                    ApplyTheme(ctrl);
                }
            }
        }

        private static void ApplyButtonTheme(Button btn)
        {
            btn.BackColor = AccentColor;
            btn.ForeColor = Color.White;
            btn.Font = BoldFont;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Height = 40;

            btn.MouseEnter += (s, e) => { btn.BackColor = AccentHoverColor; };
            btn.MouseLeave += (s, e) => { btn.BackColor = AccentColor; };
        }

        private static void ApplyTextBoxTheme(TextBox txt)
        {
            txt.BackColor = PanelColor;
            txt.ForeColor = TextPrimary;
            txt.Font = MainFont;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void ApplyLabelTheme(Label lbl)
        {
            lbl.ForeColor = TextSecondary;
            lbl.Font = MainFont;
            lbl.BackColor = Color.Transparent;
        }

        private static void ApplyComboBoxTheme(ComboBox cmb)
        {
            cmb.BackColor = PanelColor;
            cmb.ForeColor = TextPrimary;
            cmb.Font = MainFont;
            cmb.FlatStyle = FlatStyle.Flat;
        }

        private static void ApplyDataGridViewTheme(DataGridView dgv)
        {
            dgv.BackgroundColor = PanelColor;
            dgv.ForeColor = TextPrimary;
            dgv.GridColor = BorderColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.Font = MainFont;
            dgv.RowTemplate.Height = 32;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 22, 30);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextSecondary;
            dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.ColumnHeadersHeight = 38;

            dgv.DefaultCellStyle.BackColor = PanelColor;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = AccentColor;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.RowHeadersDefaultCellStyle.BackColor = PanelColor;
            dgv.RowHeadersDefaultCellStyle.ForeColor = TextPrimary;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 25, 34);
        }

        public static void ApplyTitle(Label lbl)
        {
            lbl.Font = TitleFont;
            lbl.ForeColor = TextPrimary;
        }

        public static void ApplyBackButton(Button btn)
        {
            btn.Text = "\u2192"; 
            btn.Font = new Font("Tahoma", 14F, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = PanelColor;
            btn.ForeColor = TextPrimary;
            btn.Size = new Size(42, 42);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, btn.Width, btn.Height);
            btn.Region = new Region(path);

            btn.MouseEnter += (s, e) => { btn.BackColor = AccentColor; };
            btn.MouseLeave += (s, e) => { btn.BackColor = PanelColor; };
        }
    }
}