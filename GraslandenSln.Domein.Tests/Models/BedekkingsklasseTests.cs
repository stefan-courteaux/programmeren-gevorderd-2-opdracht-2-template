using GraslandenSln.Domein.Models;
using GraslandenSln.Domein.Models.Planten;
using GraslandenSln.Domein.Models.Waarnemingen;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class BedekkingsklasseTests
    {
        //String testen
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_Code_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            Assert.Throws<ArgumentException>(() =>
                new Bedekkingsklasse(waarde, "Naam", "Omschrijving"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_Naam_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            Assert.Throws<ArgumentException>(() =>
                new Bedekkingsklasse("Code", waarde, "Omschrijving"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_Omschrijving_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            Assert.Throws<ArgumentException>(() =>
                new Bedekkingsklasse("Code", "Naam", waarde));
        }

        //Instantiatie testen
        [Fact]
        public void Test_BedekkingsklasseConstructor()
        {
            // Act
            var bedekkingsklasse = new Bedekkingsklasse("Code", "Naam", "Omschrijving");

            // Assert
            Assert.Equal("Code", bedekkingsklasse.Code);
            Assert.Equal("Naam", bedekkingsklasse.Naam);
            Assert.Equal("Omschrijving", bedekkingsklasse.Omschrijving);
        }
    }
}
