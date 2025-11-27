using System.Collections.Generic;
namespace BuildingLib
{
    public class BuildingFabric
    {
        private BuildingFabric() { }
        public static Dictionary<uint, Building> buildings = new Dictionary<uint, Building>();
        public static void Remove(uint num)
        {
            buildings.Remove(num);
        }
        public static void CreateBuilding()
        {
            Building building = new Building();
            buildings.Add(building.CurNum, building);
        }
        public static void CreateBuilding(float heigh)
        {
            Building building = new Building(heigh);
            buildings.Add(building.CurNum, building);
        }
        public static void CreateBuilding(uint floorsCount, uint apartmentsCount)
        {
            Building building = new Building(floorsCount, apartmentsCount);
            buildings.Add(building.CurNum, building);
        }
        public static void CreateBuilding(float heigh, uint floorsCount, uint apartmentsCount, uint entrancesCount)
        {
            Building building = new Building(heigh, floorsCount, apartmentsCount, entrancesCount);
            buildings.Add(building.CurNum, building);
        }
        public static void CreateBuilding(uint floorsCount)
        {
            Building building = new Building(floorsCount);
            buildings.Add(building.CurNum, building);
        }
        public static void Write()
        {
            foreach (var keyValue in buildings)
            {
                keyValue.Value.WriteValues();
            }
        }
    }
}