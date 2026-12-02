using ContactsBusinessLayer0;
using System;
using System.Data;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Windows.Forms;


namespace App_PresentationLayer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                   dataGridView1.ClearSelection();
                    dataGridView1.Rows[e.RowIndex].Selected = true;

                    dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    contextMenuStrip1.Show(Cursor.Position);
                }
            }


        }

        private void _RefrechListContacts()
        {
            dataGridView1.DataSource = clsContactsBus.contactslist();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _RefrechListContacts();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2(-1);
            frm.ShowDialog();
            _RefrechListContacts();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm=new Form2((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefrechListContacts();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int _ContactID = (int)dataGridView1.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are You Sure want To Delete Data : " + _ContactID + " ?? ", "You Sure", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {


                if (clsContactsBus.Delete(_ContactID))
                {
                    MessageBox.Show("Data Deleted Successfully!");
                    _RefrechListContacts();
                }
                else
                {
                    MessageBox.Show("Data Not Deleted!");
                }

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {

            DataTable dt = (DataTable)dataGridView1.DataSource;

            if (dt != null)
            {
                string searchValue = textSearch.Text.Trim().Replace("'", "''");

                if (string.IsNullOrEmpty(textSearch.Text))
                {
                    dt.DefaultView.RowFilter = "";
                    return;
                }

                dt.DefaultView.RowFilter = string.Format(
             "CONVERT(ContactID, 'System.String') LIKE '%{0}%' OR " +
             "FirstName LIKE '%{0}%' OR " +
             "LastName LIKE '%{0}%' OR " +
             "Email LIKE '%{0}%' OR " +
             "Phone LIKE '%{0}%' OR " +
             "Address LIKE '%{0}%' OR " +
             "CONVERT(CountryID, 'System.String') LIKE '%{0}%'",
             searchValue);


            }
        }


    }
}
