using LibraryCatalog.Models.LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> catalog;
        public Form1()
        {
            InitializeComponent();
            catalog = new List<Book>();
            catalog.Add(new Book());
            RefreshCatalog();
        }

        private void RefreshCatalog()
        {
            listBox1.Items.Clear();
            foreach (Book b in catalog)
            {
                listBox1.Items.Add($"{b.Title} — {b.ISBN}");
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || 
                string.IsNullOrWhiteSpace(textBox2.Text) || 
                string.IsNullOrWhiteSpace(textBox3.Text))   
            {
                MessageBox.Show("ISBN, Title, and Author are required.");
                return;
            }

            bool yearOk = int.TryParse(textBox4.Text, out int year);
            bool copiesOk = int.TryParse(textBox5.Text, out int copies);

            Book newBook;

            if (string.IsNullOrWhiteSpace(textBox4.Text) && string.IsNullOrWhiteSpace(textBox5.Text))
            {
                newBook = new Book(textBox1.Text, textBox2.Text, textBox3.Text);
            }
            else
            {
                if (!yearOk || !copiesOk)
                {
                    MessageBox.Show("Year and Copies must be valid integers.");
                    return;
                }
                newBook = new Book(textBox1.Text, textBox2.Text, textBox3.Text, year, copies);
            }
            catalog.Add(newBook);
            RefreshCatalog();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                Book selected = catalog[listBox1.SelectedIndex];
                textBox6.Text = selected.GetDetails(); 
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                Book selected = catalog[listBox1.SelectedIndex];
                if (!selected.BorrowCopy())
                {
                    MessageBox.Show("No copies available!");
                }
                textBox6.Text = selected.GetDetails();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                Book selected = catalog[listBox1.SelectedIndex];
                selected.ReturnCopy();
                textBox6.Text = selected.GetDetails();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                catalog.RemoveAt(listBox1.SelectedIndex);
                RefreshCatalog();
                textBox6.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        
    }
    }
}
