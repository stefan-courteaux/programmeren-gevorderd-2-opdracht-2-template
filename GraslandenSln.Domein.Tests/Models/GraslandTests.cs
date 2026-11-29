using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Models.Locaties;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class GraslandTests
    {
        //Naam testen
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_Naam_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new Grasland(waarde, 50, Beheertypes.Extensief));
        }


        //Oppervlakte testen
        [Theory]
        [InlineData(-1)]
        [InlineData(-10)]
        public void Test_Oppervlakte_MagNietNegatiefZijn(double waarde)
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new Grasland("BIJL1", waarde, Beheertypes.Extensief));
        }


        //Beheertype testen
        [Fact]
        public void Test_Beheertype_MoetGeldigTypeZijn()
        {
            // Arrange
            var ongeldig = (Beheertypes)999;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Grasland("BIJL1", 50, ongeldig));
        }

        //[Fact]
        //public void Test_Beheertype_SetWijzigtBeheertype()
        //{
        //    var grasland = new Grasland("Testgrasland", 12.5, Beheertypes.Extensief);

        //    grasland.Beheertype = Beheertypes.Intensief;

        //    Assert.Equal(Beheertypes.Intensief, grasland.Beheertype);
        //}


        //Instantiatie testen
        [Fact]
        public void Test_GraslandConstructor()
        {
            var grasland = new Grasland("BIJL1", 50, Beheertypes.Extensief);

            Assert.Equal("BIJL1", grasland.Naam);
            Assert.Equal(50, grasland.Oppervlakte);
            Assert.Equal(Beheertypes.Extensief, grasland.Beheertype);
        }

    }
}
