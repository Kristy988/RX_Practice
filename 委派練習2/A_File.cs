using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 委派練習2
{
    internal class A_File
    {
        public IEnumerable<Button> CreateLabels()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            IEnumerable<Button> pages = numbers.Select(x => new Button() { Text = x.ToString() });

            foreach (Button label in pages)
            {
                label.Click += PageNumber_Click;
            }

            return pages;
        }

        private void PageNumber_Click(object sender, EventArgs e)
        {
            MessageBox.Show("A");
        }
    }
}
