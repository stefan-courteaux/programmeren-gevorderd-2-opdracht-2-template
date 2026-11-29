using GraslandenSln.Domein.Models;
using GraslandenSln.Domein.Models.Planten;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class SoortenbeoordelingTests
    {
        [Fact]
        public void Test_CodeNaamEnOmschrijving_MogenNullZijn()
        {
            var soortenbeoordeling = new Soortenbeoordeling(null, null, null);

            Assert.Null(soortenbeoordeling.Code);
            Assert.Null(soortenbeoordeling.Naam);
            Assert.Null(soortenbeoordeling.Omschrijving);
        }


        //Instantiatie testen
        [Fact]
        public void Test_SoortenbeoordelingConstructor()
        {
            // Act
            var soortbeoordeling = new Soortenbeoordeling("+++", "sleutelsoort", "beschrijving van de soortenbeoordeling");

            // Assert
            Assert.Equal("+++", soortbeoordeling.Code);
            Assert.Equal("sleutelsoort", soortbeoordeling.Naam);
            Assert.Equal("beschrijving van de soortenbeoordeling", soortbeoordeling.Omschrijving);
        }
    }
}
