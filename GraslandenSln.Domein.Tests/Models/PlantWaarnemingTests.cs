using GraslandenSln.Domein.Models;
using GraslandenSln.Domein.Models.Planten;
using GraslandenSln.Domein.Models.Waarnemingen;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Tests.Models
{
    public class PlantWaarnemingTests
    {
        //Testwaarden instellen
        private Plant DummyPlant => new Plant(
            "Nederlandse naam",
            "Latijnse naam",
            5, 5, 5,
            new HashSet<Bedekkingsklasse>(),
            new HashSet<Soortenbeoordeling>()
        );

        private Bedekkingsklasse HaardKlasse => new Bedekkingsklasse("H", "Haard", "Omschrijving");
        private Bedekkingsklasse NietHaardKlasse => new Bedekkingsklasse("Code", "Naam", "Omschrijving");


        //Bedekkingsklasse testen
        [Fact]
        public void Test_Bedekkingsklasse_MagNietNullZijn()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new PlantWaarneming(
                    DummyPlant,
                    null,
                    "Waarneming",
                    "Opmerking"
                ));
        }

        //Opmerking testen
        [Fact]
        public void Test_Opmerking_MagNullZijn()
        {
            var pw = new PlantWaarneming(
                DummyPlant,
                HaardKlasse,
                "Waarneming",
                null
            );

            Assert.Null(pw.Opmerking);
        }

        //AantalHaarden testen
        [Fact]
        public void Test_AantalHaarden_AccepteertAantalHaardenAlleenWanneerKlasseHaardIs()
        {
            // Haardklasse → aantal mag ingevuld worden
            var plantWaarneming1 = new PlantWaarneming(
                DummyPlant,
                HaardKlasse,
                "Waarneming",
                "",
                5
            );
            Assert.Equal(5, plantWaarneming1.AantalHaarden);

            // Niet-haardklasse → aantal moet -1 zijn
            var plantWaarneming2 = new PlantWaarneming(
                DummyPlant,
                NietHaardKlasse,
                "Waarneming",
                "",
                -1
            );
            Assert.Equal(-1, plantWaarneming2.AantalHaarden);
        }

        [Fact]
        public void Test_AantalHaarden_GooitExceptionWanneerAantalHaardenWordtIngevuldMaarKlasseGeenHaardIs()
        {
            Assert.Throws<ArgumentException>(() =>
                new PlantWaarneming(
                    DummyPlant,
                    NietHaardKlasse,
                    "Waarneming",
                    "",
                    3 // ongeldig want geen haardklasse
                ));
        }




        //PlantWaarneming moet aangepast kunnen worden
        [Fact]
        public void Test_Plant_SetWijzigtPlant()
        {
            var plantWaarneming = new PlantWaarneming(DummyPlant, HaardKlasse, "Naam", "Opmerking");

            var nieuwePlant = new Plant(
                "Nieuwe plant",
                "Latijn",
                2, 2, 2,
                new HashSet<Bedekkingsklasse>(),
                new HashSet<Soortenbeoordeling>()
            );

            plantWaarneming.Plant = nieuwePlant;

            Assert.Equal(nieuwePlant, plantWaarneming.Plant);
        }


        [Fact]
        public void Bedekkingsklasse_SetWijzigtBedekkingsklasse()
        {
            var plantWaarneming = new PlantWaarneming(DummyPlant, HaardKlasse, "Naam", "Opmerking");

            var nieuweKlasse = new Bedekkingsklasse("BK2", "Nieuw", "Omschrijving");

            plantWaarneming.Bedekkingsklasse = nieuweKlasse;

            Assert.Equal(nieuweKlasse, plantWaarneming.Bedekkingsklasse);
        }


        [Fact]
        public void Test_Opmerking_SetWijzigtOpmerking()
        {
            var plantWaarneming = new PlantWaarneming(DummyPlant, HaardKlasse, "Naam", "Oud");

            plantWaarneming.Opmerking = "Nieuw";

            Assert.Equal("Nieuw", plantWaarneming.Opmerking);
        }

        [Fact]
        public void Test_AantalHaarden_SetWijzigtAantalHaarden()
        {
            var plantWaarneming = new PlantWaarneming(DummyPlant, HaardKlasse, "Naam", "Opmerking", 1);

            plantWaarneming.AantalHaarden = 5;

            Assert.Equal(5, plantWaarneming.AantalHaarden);
        }





        //Instantiatie testen
        [Fact]
        public void Test_PlantWaarnemingConstructor()
        {
            var plantWaarneming = new PlantWaarneming(
                DummyPlant,
                HaardKlasse,
                "Waarneming 1",
                "Opmerking",
                3
            );

            Assert.Equal(DummyPlant, plantWaarneming.Plant);
            Assert.Equal(HaardKlasse, plantWaarneming.Bedekkingsklasse);
            Assert.Equal("Waarneming 1", plantWaarneming.Waarnemingsnaam);
            Assert.Equal("Opmerking", plantWaarneming.Opmerking);
            Assert.Equal(3, plantWaarneming.AantalHaarden);
        }
    }
}
