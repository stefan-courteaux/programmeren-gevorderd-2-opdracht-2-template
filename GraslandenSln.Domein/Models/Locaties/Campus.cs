using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Models.Locaties
{
    internal class Campus
    {
		private string _naam;

		public string Naam
		{
			get { return _naam; }
			set { _naam = value; }
		}

        public Campus(string naam)
        {
            Naam = naam;
        }
    }
}
