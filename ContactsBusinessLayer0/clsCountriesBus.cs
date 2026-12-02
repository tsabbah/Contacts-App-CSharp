using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ContactsDataLayer;

namespace ContactsBusinessLayer0
{
    public class clsCountriesBus
    {

       public enum enMode { AddNew,Update};
        public enMode Mode=enMode.AddNew;

        public int ID { set; get; }
       public string Name { set; get; }

        public clsCountriesBus()
        {
            this.ID = -1;
            this.Name = "";
            Mode = enMode.AddNew;
        }

        public clsCountriesBus(int ID,string Name)
        {
            this.ID =ID;
            this.Name = Name;
            Mode = enMode.Update;
        }


        public static clsCountriesBus FindCountry(int ID)
        {

            string Name = "";

            if (clsCountriesData.FindCountries(ref ID, ref Name))
                return new clsCountriesBus(ID, Name);

            else return null;

        }


        public static clsCountriesBus FindCountryByName(string CountryName)
        {

            int ID = -1; string Name = "";

            if (clsCountriesData.FindCountriesByName(ref ID, ref Name, CountryName))
                return new clsCountriesBus(ID, Name);

            else return null;

        }


        private bool _AddNew()
        {

            this.ID= clsCountriesData.AddNew(this.Name);

            return (ID > -1);
        }


        private bool _UpdateCountry()
        {

            return clsCountriesData.UpdateCountry(this.ID,this.Name);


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
                    return _UpdateCountry();

            }
            return false;

        }


        public static bool DeleteCountry(int ID)
        {

            return clsCountriesData.Delete(ID);

        }


        public static DataTable ListCountries()
        {

            return clsCountriesData.List();

        }


        public static bool CountryExit(int ID)
        {

            return clsCountriesData.CountryExit(ID);

        }


    }
}
