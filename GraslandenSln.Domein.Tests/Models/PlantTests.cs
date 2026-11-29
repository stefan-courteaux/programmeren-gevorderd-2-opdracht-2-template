using GraslandenSln.Domein.Models.Planten;
using GraslandenSln.Domein.Models.Waarnemingen;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class PlantTests
    {
        //String testen
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_Naam_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Plant(waarde, "Latijnse naam", 5, 5, 5,
                          new HashSet<Bedekkingsklasse>(), new HashSet<Soortenbeoordeling>()));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_LatijnseNaam_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Plant("Nederlandse naam", waarde, 5, 5, 5,
                          new HashSet<Bedekkingsklasse>(), new HashSet<Soortenbeoordeling>()));
        }

        //Numerieke waarden testen
        [Theory]
        [InlineData(-1)]
        [InlineData(-5)]
        public void Test_EllenbergVocht_MagNietNegatiefZijn(int waarde)
        {
            Assert.Throws<ArgumentException>(() =>
                new Plant("Nederlandse naam", "Latijnse naam", waarde, 5, 5,
                          new HashSet<Bedekkingsklasse>(), new HashSet<Soortenbeoordeling>()));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-10)]
        public void Test_EllenbergZuur_MagNietNegatiefZijn(int waarde)
        {
            Assert.Throws<ArgumentException>(() =>
                new Plant("Nederlandse naam", "Latijnse naam", 5, waarde, 5,
                          new HashSet<Bedekkingsklasse>(), new HashSet<Soortenbeoordeling>()));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-3)]
        public void Test_EllenbergStikstof_MagNietNegatiefZijn(int waarde)
        {
            Assert.Throws<ArgumentException>(() =>
                new Plant("Nederlandse naam", "Latijnse naam", 5, 5, waarde,
                          new HashSet<Bedekkingsklasse>(), new HashSet<Soortenbeoordeling>()));
        }


        //Instantiatie testen
        [Fact]
        public void Test_PlantConstructor()
        {
            // Arrange
            var bedekkingsSet = new HashSet<Bedekkingsklasse>();
            var beoordelingSet = new HashSet<Soortenbeoordeling>();

            // Act
            var plant = new Plant(
                "Nederlandse naam",
                "Latijnse naam",
                5,
                5,
                5,
                bedekkingsSet,
                beoordelingSet
            );

            // Assert
            Assert.Equal("Paardenbloem", plant.Naam);
            Assert.Equal("Taraxacum officinale", plant.LatijnseNaam);
            Assert.Equal(5, plant.EllenbergVocht);
            Assert.Equal(6, plant.EllenbergZuur);
            Assert.Equal(3, plant.EllenbergStikstof);
            Assert.Same(bedekkingsSet, plant.BedekkingsklasseSet);
            Assert.Same(beoordelingSet, plant.SoortenbeoordelingSet);
        }
    }
}
