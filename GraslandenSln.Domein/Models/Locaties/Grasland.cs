using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Enums;

namespace GraslandenSln.Domein.Models.Locaties
{
    internal class Grasland
    {
		private string _naam;

		public string Naam
		{
			get { return _naam; }
			set { _naam = value; }
		}

		private double _oppervlakte;

		public double Oppervlakte
		{
			get { return _oppervlakte; }
			set { _oppervlakte = value; }
		}

		public Beheertypes Beheertype { get; init; }

		public Grasland(string naam, double oppervlakte, Beheertypes beheertype)
		{
			Naam = naam;
			Oppervlakte = oppervlakte;
			Beheertype = beheertype;
		}
	}
}
