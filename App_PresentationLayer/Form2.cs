using ContactsBusinessLayer0;
using System;
using System.Data;
using System.IO;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Windows.Forms;


namespace App_PresentationLayer
{
    public partial class Form2 : Form
    {


        enum enMode { AddNew,Update};
        enMode Mode = enMode.AddNew;

        int _ContactID;
        clsContactsBus _Contacts;


        public Form2(int ContactID)
        {
            InitializeComponent();

            _ContactID= ContactID;

            if (_ContactID == -1)
            {
                Mode=enMode.AddNew;
            }

            else
            {
                Mode = enMode.Update;
            }


        }


        private void _FillCBCountries()
        {

            DataTable dt=clsCountriesBus.ListCountries();
            foreach(DataRow dr in dt.Rows)
            {
                comboBox1.Items.Add(dr[1]);
            }
            comboBox1.SelectedIndex = 0;
        }


        private void _LoadData()
        {

            if (Mode == enMode.AddNew)
            {
                _Contacts = new clsContactsBus();
                linkLabel2.Visible = false;
                return;
            }

            _Contacts = clsContactsBus.FindContact(_ContactID);

            if (_Contacts == null)
            {
                MessageBox.Show(
                    "This Form Will be Closed because No Contact With ID = " + _ContactID,
                    "No Contact"
                );

                this.Close();
                return;
            }


            LabelTitle.Text = "Edit Contact ID = " + _Contacts.ID;
            labelID.Text=_Contacts.ID.ToString();


                textFirstName.Text = _Contacts.FirstName;
                textLastName.Text = _Contacts.LastName;
                textEmail.Text = _Contacts.Email;
                textPhone.Text = _Contacts.Phone;
                textAddress.Text = _Contacts.Address;

            dateTimePicker1.Value = _Contacts.DateOfBirth;

            clsCountriesBus Country = clsCountriesBus.FindCountry(_Contacts.CountryID);
            if (Country != null)
                comboBox1.SelectedIndex = comboBox1.FindString(Country.Name);

            if (!string.IsNullOrEmpty(_Contacts.ImagePath) && File.Exists(_Contacts.ImagePath))
            {
                pictureBox1.Load(_Contacts.ImagePath);
            }

            linkLabel2.Visible = !string.IsNullOrEmpty(_Contacts.ImagePath);
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            _FillCBCountries();

            _LoadData();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (!Validation())
            {
                MessageBox.Show("Please fix the highlighted fields first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int CountryID = clsCountriesBus.FindCountryByName(comboBox1.Text).ID;

            _Contacts.FirstName = textFirstName.Text;
            _Contacts.LastName = textLastName.Text;
            _Contacts.Email = textEmail.Text;
            _Contacts.Phone = textPhone.Text;
            _Contacts.Address = textAddress.Text;
            _Contacts.DateOfBirth = dateTimePicker1.Value;
            _Contacts.CountryID = CountryID;

            if (!string.IsNullOrEmpty(pictureBox1.ImageLocation))
                _Contacts.ImagePath = pictureBox1.ImageLocation;
            else
                _Contacts.ImagePath = "";

            if (_Contacts.Save())
            {
                Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully!", "Successfuly");
                LabelTitle.Text = "Edit Contact Id= " + _Contacts.ID;
                labelID.Text = _Contacts.ID.ToString();
            }
            else
                MessageBox.Show("Data is Not Saved!!", "Error");

        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Load(openFileDialog1.FileName);
                linkLabel2.Visible = true;
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            pictureBox1.Image = null;
            _Contacts.ImagePath = "";
            linkLabel2.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private bool Validation()
        {

            bool IsValid = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(textFirstName.Text))
            {
                errorProvider1.SetError(textFirstName, "الاسم الاول مطلوب!");
                IsValid = false;
            }

            if (string.IsNullOrWhiteSpace(textLastName.Text))
            {
                errorProvider1.SetError(textLastName, "الاسم الاخير مطلوب!");
                IsValid = false;
            }

            if (string.IsNullOrWhiteSpace(textPhone.Text))
            {
                errorProvider1.SetError(textPhone, "الرقم مطلوب!");
                    IsValid = false;
            }

            else if (!textPhone.Text.All(char.IsDigit))
            {
                errorProvider1.SetError(textPhone, "يجب أن يحتوي رقم الهاتف على أرقام فقط!");
                IsValid = false;
            }


            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!string.IsNullOrWhiteSpace(textEmail.Text) && !System.Text.RegularExpressions.Regex.IsMatch(textEmail.Text, emailPattern))
            {
                errorProvider1.SetError(textEmail, "صيغة البريد الإلكتروني غير صحيحة!");
                IsValid = false;
            }


            return IsValid;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textFirstName.Text = string.Empty;
            textLastName.Text = string.Empty;
            textPhone.Text = string.Empty;
            textEmail.Text = string.Empty;
            textAddress.Text = string.Empty;
            pictureBox1.ImageLocation = null;
            pictureBox1.Image = null;
            dateTimePicker1.Value = DateTime.Now;

        }


    }
}
