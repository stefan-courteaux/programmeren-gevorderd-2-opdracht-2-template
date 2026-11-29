using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Models.Waarnemingen
{
    internal class GraslandWaarneming
    {
		private DateTime _datum;

		public DateTime Datum
		{
			get { return _datum; }
			set { _datum = value; }
		}

		public List<PlantWaarneming> PlantWaarnemingen { get; set; }

        public GraslandWaarneming(DateTime datum, List<PlantWaarneming> plantWaarnemingen)
        {
            Datum = datum;
            PlantWaarnemingen = plantWaarnemingen;
        }
    }
}
