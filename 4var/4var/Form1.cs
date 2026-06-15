using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4var
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string s1 = txtS1.Text;
            string s2 = txtS2.Text;
            List<char> chars1 = s1.ToList();
            List<char> chars2 = s2.ToList();

            List<char> reversed = chars1.AsEnumerable().Reverse().ToList();
            bool isReverse = chars2.SequenceEqual(reversed);
            if (isReverse)
                lblResult.Text = "s2 является обратной s1";
            else
                lblResult.Text = "s2 не является обратной s1";
        }
    }
}
