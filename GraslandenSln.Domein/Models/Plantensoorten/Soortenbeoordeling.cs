using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Models.Planten
{
    public class Soortenbeoordeling
    {
        private string _code;

        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }

        private string _naam;

        public string Naam
        {
            get { return _naam; }
            set { _naam = value; }
        }


        private string _omschrijving;

        public string Omschrijving
        {
            get { return _omschrijving; }
            set { _omschrijving = value; }
        }

        public Soortenbeoordeling(string code, string naam, string omschrijving)
        {
            Code = code;
            Naam = naam;
            Omschrijving = omschrijving;
        }
    }
}
