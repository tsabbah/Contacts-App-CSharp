using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ContactsDataLayer;

namespace ContactsBusinessLayer0
{
    public class clsContactsBus
    {

       public enum enMode { AddNew,Update };

        public enMode Mode=enMode.AddNew;

            public int ID { set; get; }
            public string FirstName { set; get; }
            public string LastName { set; get; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }

            public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }


        public clsContactsBus()
        {
            ID = -1;
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            Address = "";
            DateOfBirth = new DateTime();
            CountryID = -1;
            ImagePath = "";

            Mode = enMode.AddNew;

        }

        public clsContactsBus(int iD, string firstName, string lastName, string email, string phone, string address, DateTime dateOfBirth, int countryID, string imagePath)
        {
            ID = iD;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            DateOfBirth = dateOfBirth;
            CountryID = countryID;
            ImagePath = imagePath;

            Mode = enMode.Update;

        }


        public static clsContactsBus FindContact(int ID)
        {
            string FirstName="", LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth=DateTime.Now;
            int CountryID = -1;

            if (clsContactsData.FindContactByID(ID, ref FirstName, ref LastName, ref Email, ref Phone, ref Address, ref DateOfBirth,ref CountryID,ref ImagePath))
                return new clsContactsBus(ID, FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath);


            else
                return null;


        }


        private  bool _AddNew()
        {

            this.ID=clsContactsData.AddNew(this.FirstName,this.LastName,this.Email, this.Phone, this.Address, this.DateOfBirth,this.CountryID,this.ImagePath);

            return (this.ID > -1);
        }


        private bool _Update()
        {

            return clsContactsData.Update(this.ID,this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);


        }


        public bool Save()
        {

            switch (Mode)
            {

                case enMode.AddNew:

                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;


                case enMode.Update:

                    return _Update();

            }

            return false;
        }


        public static bool Delete(int ID)
        {
            return clsContactsData.DeleteContact(ID);
        }


        public static DataTable contactslist()
        {


           return clsContactsData.ContactsList();

        }


        public static bool ExitContact(int ID)
        {
           return clsContactsData.Exit(ID);
        }


        }
    }
