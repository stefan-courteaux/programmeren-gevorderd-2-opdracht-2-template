using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Managers;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Presentatie
{
    public class GraslandenInitialisatieApp(PlantManager plantManager, PlantWaarnemingManager plantWaarnemingManager, GraslandWaarnemingManager graslandWaarnemingManager, GraslandManager graslandManager)
    {
        private PlantManager _plantManager = plantManager;
        private PlantWaarnemingManager _plantWaarnemingManager = plantWaarnemingManager;
        private GraslandWaarnemingManager _graslandWaarnemingManager = graslandWaarnemingManager;
        private GraslandManager _graslandManager = graslandManager;

        public void Run()
        {
            List<PlantImportDto> plantDtos = _plantManager.GetAllPlanten();
            List<GraslandWaarnemingImportDto> graslandWaarnemingDtos = _graslandWaarnemingManager.GetAllGraslandWaarnemingen();
            List<GraslandImportDto> graslandDtos = _graslandManager.GetAllGraslanden();

            ////Test: Print alle planten met hun Ellenberg-waarden
            //ToonPlantGegevens(plantDtos);

            //Test: Print alle waarnemingen met de bijbehorende plant en bedekkingsklasse
            //ToonGraslandWaarnemingGegevens(graslandWaarnemingDtos);

            ////Test: Print alle graslanden met hun oppervlakte en beheertype
            //ToonGraslandGegevens(graslandDtos);

            ////Test: Voeg alle planten toe aan DB
            InsertAllPlantenInDB(plantDtos);

            ////Test: Voeg alle graslanden toe aan DB
            InsertAllGraslandenInDB(graslandDtos);

            ///Test: Voeg alle waarnemingen toe aan DB
            foreach (GraslandWaarnemingImportDto waarneming in graslandWaarnemingDtos)
            {
                graslandWaarnemingManager.InsertGraslandWaarneming(waarneming);
            }
        }


        private void InsertAllGraslandenInDB(List<GraslandImportDto> graslandDtos)
        {
            foreach (GraslandImportDto grasland in graslandDtos)
            {
                _graslandManager.InsertGrasland(grasland);
            }
        }

        private void InsertAllPlantenInDB(List<PlantImportDto> plantDtos)
        {
            foreach (PlantImportDto plant in plantDtos)
            {
                _plantManager.InsertPlant(plant);
            }
        }

        private static void ToonPlantGegevens(List<PlantImportDto> plantDtos)
        {
            foreach (PlantImportDto plant in plantDtos)
            {
                Console.WriteLine($"Nederlandse naam: {plant.NederlandseNaam}, Latijnse naam: {plant.LatijnseNaam}, Ellenberg vocht: {plant.EllenbergVocht}, Ellenberg zuur: {plant.EllenbergZuur}, Ellenberg stikstof: {plant.EllenbergStikstof}");
            }
        }

        private static void ToonPlantWaarnemingGegevens(List<PlantWaarnemingImportDto> plantWaarnemingDtos)
        {
            foreach (PlantWaarnemingImportDto waarneming in plantWaarnemingDtos)
            {
                Console.WriteLine($"{waarneming.PlantDto.LatijnseNaam} - {waarneming.PlantDto.Soortenbeoordeling?.Code} - {waarneming.BedekkingsklasseDto.Code} - {waarneming.AantalHaarden} - {waarneming.Waarnemingsnaam}");
            }
        }

        private void ToonGraslandWaarnemingGegevens(List<GraslandWaarnemingImportDto> graslandWaarnemingDtos)
        {
            foreach (GraslandWaarnemingImportDto waarneming in graslandWaarnemingDtos)
            {
                Console.WriteLine($"Waarneming van {waarneming.Datum}");
                foreach (PlantWaarnemingImportDto plantWaarneming in waarneming.PlantWaarnemingenDtos)
                {
                    Console.WriteLine($"\t{plantWaarneming.PlantDto.LatijnseNaam} - {plantWaarneming.PlantDto.Soortenbeoordeling?.Code} - {plantWaarneming.BedekkingsklasseDto.Code} - {plantWaarneming.AantalHaarden}");
                }
            }
        }

        private static void ToonGraslandGegevens(List<GraslandImportDto> graslandDtos)
        {
            foreach (GraslandImportDto grasland in graslandDtos)
            {
                Console.WriteLine($"Grasland: {grasland.Naam}, Oppervlakte: {grasland.Oppervlakte}, Beheertype: {grasland.Beheertype}");
            }
        }
    }
}
