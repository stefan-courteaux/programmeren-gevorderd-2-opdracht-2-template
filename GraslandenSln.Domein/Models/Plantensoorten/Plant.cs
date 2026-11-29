using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Models.Waarnemingen;

namespace GraslandenSln.Domein.Models.Planten
{
    internal class Plant
    {
		private string _naam;

		public string Naam
		{
			get { return _naam; }
			set { _naam = value; }
		}

		private string _latijnseNaam;

		public string LatijnseNaam
		{
			get { return _latijnseNaam; }
			set { _latijnseNaam = value; }
		}

		private int _ellenbergVocht;

		public int EllenbergVocht
		{
			get { return _ellenbergVocht; }
			set { _ellenbergVocht = value; }
		}

		private int _ellenbergZuur;

		public int EllenbergZuur
		{
			get { return _ellenbergZuur; }
			set { _ellenbergZuur = value; }
		}

		private int _ellenbergStikstof;

        public int EllenbergStikstof
		{
			get { return _ellenbergStikstof; }
			set { _ellenbergStikstof = value; }
		}

		public HashSet<Bedekkingsklasse> BedekkingsklasseSet { get; set; }

		public HashSet<Soortenbeoordeling> SoortenbeoordelingSet { get; set; }

        public Plant(string naam, string latijnseNaam, int ellenbergVocht, int ellenbergZuur, int ellenbergStikstof, HashSet<Bedekkingsklasse> bedekkingsklasseSet, HashSet<Soortenbeoordeling> beoordelingSet)
        {
            Naam = naam;
            LatijnseNaam = latijnseNaam;
            EllenbergVocht = ellenbergVocht;
            EllenbergZuur = ellenbergZuur;
            EllenbergStikstof = ellenbergStikstof;
            BedekkingsklasseSet = bedekkingsklasseSet;
            SoortenbeoordelingSet = beoordelingSet;
        }
    }
}
