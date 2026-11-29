using GraslandenSln.Domein.Models.Locaties;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class CampusTests
    {
        //Naam testen
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Test_Naam_MagNietNullLeegOfWhitespaceZijn(string waarde)
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new Campus(waarde));
        }


        //Instantiatie testen
        [Fact]
        public void Test_CampusConstructor()
        {
            // Act
            var campus = new Campus("Gent");

            // Assert
            Assert.Equal("Gent", campus.Naam);
        }
    }
}
