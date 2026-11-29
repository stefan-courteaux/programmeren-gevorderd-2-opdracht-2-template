using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Persistentie.Bestand.BestandIO;
using Raffinert.FuzzySharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.Bestand.Repositories
{
    public class DataImportService : IDataImportService
    {
        public List<PlantImportDto> PlantDtos { get; private set; }
        private InventarisatieImportResultDto _cache;

        public List<SoortenbeoordelingImportDto> SoortenbeoordelingDtos { get; }
        public List<BedekkingsklasseImportDto> BedekkingsklasseDtos { get; }

        public DataImportService()
        {
            SoortenbeoordelingDtos = new()
            {
                new("+++", "Sleutelsoort", "Een soort die typisch is voor één of enkele habitattypes en esthetisch ook past bij dat beheertype."),
                new("++", "Begeleidende/kenmerkende soort", "Een soort die overeenstemt met het beheertype maar tot meerdere gelijkende habitattypes behoort, past esthetisch wel binnen het beheertype."),
                new("+", "Algemene/indifferente soort", "Een soort die thuishoort in alle soorten grasland voorkomt en esthetisch past binnen het beheertype."),
                new("0", "Ruderale of ruigtesoort", "Een soort die esthetisch én ecologisch niet thuishoort in grasland maar voorkomt op verstoorde bodems of onbeheerde percelen."),
                new("-", "(Invasieve) exoot", "Een soort van buitenlandse origine en in geval van invasieve exoten een bedreiging vormt voor de inheemse flora.")
            };

            BedekkingsklasseDtos = new()
            {
                new("E", "Enkeling", "Een soort dat slechts 1x op het perceel te vinden is."),
                new("VZ", "Verspreid zeldzaam", "2-3 individuen staan verspreid."),
                new("VVZ", "Verspreid vrij zeldzaam", "4-5 individuen staan verspreid."),
                new("VVA", "Verspreid vrij algemeen", "6-15 individuen staan verspreid."),
                new("VA", "Verspreid algemeen", ">15 individuen staan verspreid."),
                new("#H", "Aantal haarden", "Groep individuen van een soort die geclusterd bijeen staan."),
                new("D", "Dominant", "Een soort die de vegetatie domineert.")
            };
        }

        public InventarisatieImportResultDto GetAllImportData()
        {
            // Alleen laden als het nog niet gebeurd is
            if (_cache == null)
            {
                _cache = LoadImportData();
            }

            return _cache;
        }

        private InventarisatieImportResultDto LoadImportData()
        {
            InventarisatieImportResultDto result = new InventarisatieImportResultDto();

            result.Planten = EllenbergBestandIO.LeesBestand();
            PlantDtos = result.Planten;

            Dictionary<string, string> vertalingen = VertaalBestandIO.LeesVertalingen();

            foreach (var plant in PlantDtos)
            {
                if (vertalingen.TryGetValue(plant.LatijnseNaam, out var nlNaam))
                {
                    plant.NederlandseNaam = nlNaam;
                    continue;
                }

                var bestMatchNaam = Process.ExtractOne(plant.LatijnseNaam, vertalingen.Keys);
                if (bestMatchNaam != null && bestMatchNaam.Score > 70)
                {
                    plant.NederlandseNaam = vertalingen[bestMatchNaam.Value];
                }
                else
                {
                    plant.NederlandseNaam = "N/A";
                    Console.WriteLine($"Geen goede match voor: {plant.LatijnseNaam}");
                }
            }

            result = InventarisatieBestandIO.LeesBestand(this);

            return result;
        }
    }
}
