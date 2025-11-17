using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 委派練習2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //A_File file = new A_File();

            IEnumerable<Button> pages = CreateLabels();

            foreach (Button page in pages)
            {
                flowLayoutPanel1.Controls.Add(page);
            }
        }

        public IEnumerable<Button> CreateLabels()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            List<Button> pages = numbers.Select(x => new Button() { Text = x.ToString() }).ToList();

            foreach (Button label in pages)
            {
                label.Click += PageNumber_Click;
            }

            return pages;
        }

        private void PageNumber_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            MessageBox.Show("A");
        }


    }
}
