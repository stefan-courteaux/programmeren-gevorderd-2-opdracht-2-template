using GraslandenSln.Domein.Models.Planten;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Models.Waarnemingen
{
    internal class PlantWaarneming
    {
		private int _aantalHaarden;

		public int AantalHaarden
		{
			get { return _aantalHaarden; }
			set { _aantalHaarden = value; }
		}

		private string _waarnemingsnaam;

		public string Waarnemingsnaam
		{
			get { return _waarnemingsnaam; }
			set { _waarnemingsnaam = value; }
        }

        private string _opmerking;

        public string Opmerking
        {
            get { return _opmerking; }
            set { _opmerking = value; }
        }

        private Bedekkingsklasse _bedekkingsklasse;

		public Bedekkingsklasse Bedekkingsklasse
		{
			get { return _bedekkingsklasse; }
			set { _bedekkingsklasse = value; }
		}

		private Plant _plant;

		public	Plant Plant
		{
			get { return _plant; }
			set { _plant = value; }
		}


		public PlantWaarneming(Plant plant, Bedekkingsklasse bedekkingsklasse, string waarnemingsnaam, string opmerking, int aantalHaarden = -1)
		{
			Plant = plant;
			AantalHaarden = aantalHaarden;
			Waarnemingsnaam = waarnemingsnaam;
			Opmerking = opmerking;
			Bedekkingsklasse = bedekkingsklasse;
        }
    }
}
