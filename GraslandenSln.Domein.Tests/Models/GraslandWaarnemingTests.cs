using GraslandenSln.Domein.Models.Waarnemingen;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class GraslandWaarnemingTests
    {
        //Plantwaarnemingen testen
        [Fact]
        public void Test_PlantWaarnemingen_MogenNietNullZijn()
        {
            var datum = new DateTime(2024, 5, 10);

            Assert.Throws<ArgumentNullException>(() =>
                new GraslandWaarneming(datum, null));
        }

        [Fact]
        public void Test_PlantWaarnemingen_SetWijzigtLijst()
        {
            var graslandWaarneming = new GraslandWaarneming(
                new DateTime(2024, 5, 10),
                new List<PlantWaarneming>()
            );

            var nieuweLijst = new List<PlantWaarneming>();

            graslandWaarneming.PlantWaarnemingen = nieuweLijst;

            Assert.Same(nieuweLijst, graslandWaarneming.PlantWaarnemingen);
        }


        //Datum testen
        [Fact]
        public void Test_Datum_MoetGeldigZijn()
        {
            var plantWaarnemingen = new List<PlantWaarneming>();

            Assert.Throws<ArgumentException>(() =>
                new GraslandWaarneming(default, plantWaarnemingen));
        }

        [Fact]
        public void Test_Datum_SetWijzigtDatum()
        {
            var graslandWaarneming = new GraslandWaarneming(
                new DateTime(2024, 5, 10),
                new List<PlantWaarneming>()
            );

            graslandWaarneming.Datum = new DateTime(2024, 6, 1);

            Assert.Equal(new DateTime(2024, 6, 1), graslandWaarneming.Datum);
        }

        //Instantiatie testen
        [Fact]
        public void Test_GraslandWaarnemingConstructor()
        {
            // Arrange
            var datum = new DateTime(2024, 5, 10);
            var plantWaarnemingen = new List<PlantWaarneming>();

            // Act
            var graslandWaarneming = new GraslandWaarneming(datum, plantWaarnemingen);

            // Assert
            Assert.Equal(datum, graslandWaarneming.Datum);
            Assert.Same(plantWaarnemingen, graslandWaarneming.PlantWaarnemingen);
        }

    }
}
