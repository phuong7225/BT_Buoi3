using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Week2_Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            var rs = MessageBox.Show("Bạn có muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.No)
            {
                e.Cancel = true; 
            }
            else
            {
                e.Cancel = false; 
            }
            

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtLast.Text);
            item.SubItems.Add(txtFirst.Text);
            item.SubItems.Add(txtPhone.Text);

            listView1.Items.Add(item);
        }

        private void hjdfhToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                var row = listView1.SelectedItems[0];
                txtLast.Text = row.SubItems[0].Text;
                txtFirst.Text = row.SubItems[1].Text;
                txtPhone.Text = row.SubItems[2].Text;
            }
        }
    }
}
