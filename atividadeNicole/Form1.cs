using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atividadeNicole
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void addItem(string item) //Classe nova criada. //Forma não aclopada.
        {
            string i = item.Trim().ToUpper();

            if (i != "")
            {
                listBox.Items.Add(i);
            }
        }

        private void addItem2()
        {
            string item = textBox.Text;

            string i = item.Trim();

            if (i != "")
            {
                listBox.Items.Add(i);
                textBox.Text = "";
                textBox.Focus();
            }
        }
        private void delButton_Click(object sender, EventArgs e)
        {
            if (listBox.SelectedItem != null)
            {
                listBox.Items.Remove(listBox.SelectedItem);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            string item = textBox.Text;

            addItem(item);

            textBox.Text = "";
            textBox.Focus();
        }
        private void clearTextBox()
        {
            textBox.Text = "";
            textBox.Focus();
        }

        private void textBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string item = textBox.Text;

                if (item != "")
                {
                    listBox.Items.Add(item);
                    textBox.Text = "";
                    textBox.Focus();

                }
            }
        }

         private void listBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (listBox.SelectedItem != null)
                {
                    listBox.Items.Remove(listBox.SelectedItem);
                }
            }
        }

    }
}
