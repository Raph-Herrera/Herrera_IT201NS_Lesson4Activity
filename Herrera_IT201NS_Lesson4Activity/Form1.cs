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

namespace Herrera_IT201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Calc_but_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(BPNoOfHours_txt.Text) ||
                string.IsNullOrWhiteSpace(BPrate_txt.Text) ||
                string.IsNullOrWhiteSpace(CivStat_txt.Text) ||
                string.IsNullOrWhiteSpace(Dept_txt.Text) ||
                string.IsNullOrWhiteSpace(Designation_txt.Text) ||
                string.IsNullOrWhiteSpace(EmpNum_txt.Text) ||
                string.IsNullOrWhiteSpace(EmpStat_txt.Text) ||
                string.IsNullOrWhiteSpace(FacSavDep_txt.Text) ||
                string.IsNullOrWhiteSpace(FacSavLoan_txt.Text) ||
                string.IsNullOrWhiteSpace(FN_txt.Text) ||

                string.IsNullOrWhiteSpace(HRNoOfHours_txt.Text) ||
                string.IsNullOrWhiteSpace(HRrate_txt.Text) ||
                string.IsNullOrWhiteSpace(LN_txt.Text) ||
                string.IsNullOrWhiteSpace(MN_txt.Text) ||

                string.IsNullOrWhiteSpace(NumOfDep_txt.Text) ||
                string.IsNullOrWhiteSpace(OINoOfHours_txt.Text) ||
                string.IsNullOrWhiteSpace(OIrate_txt.Text) ||
                string.IsNullOrWhiteSpace(PagibigC_txt.Text) ||
                string.IsNullOrWhiteSpace(PagibigL_txt.Text) ||
                string.IsNullOrWhiteSpace(PhilHealth_txt.Text) ||
                string.IsNullOrWhiteSpace(SalLoan_txt.Text) ||
                string.IsNullOrWhiteSpace(SSSC_txt.Text) ||
                string.IsNullOrWhiteSpace(SSSL_txt.Text) ||
                string.IsNullOrWhiteSpace(Tax_txt.Text))


            {
                MessageBox.Show("Please fill in all required fields before calculating.",
                                "Missing Information");
            }

            try
            {
                double basicRate = Convert.ToDouble(BPrate_txt.Text);
                double basicRate2 = Convert.ToDouble(OIrate_txt.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid numeric value for Basic Pay Rate per Hour.",
                                "Input Error");


                BPrate_txt.Focus();
                BPrate_txt.Clear();
                OIrate_txt.Focus();
                OIrate_txt.Clear();
                return;
            }
        }
    }
}
