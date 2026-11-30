using fortumakov.SystemBuild.building;

namespace fortumakov.SystemBuild.creator
{
    public class Creator
    {
        public static Dictionary<int, Building> ArrayBuilding = new Dictionary<int, Building>();

        private Creator() { }

        public static int CreateBuild()
        {
            Building building = new Building();
            ArrayBuilding.Add(building.GetNumberBuilding(), building);

            Console.WriteLine($"Здание с номером {building.GetNumberBuilding()} добавлено");

            return building.GetNumberBuilding();
        }

        public static int CreateBuild(int height, int tegnost, int numberOfApartment, int numberOfEntrances)
        {
            Building building = new Building(height, tegnost, numberOfApartment, numberOfEntrances);
            ArrayBuilding.Add(building.GetNumberBuilding(), building);

            Console.WriteLine($"Здание с номером {building.GetNumberBuilding()} добавлено");

            return building.GetNumberBuilding();
        }

        public static bool RemoveBuild(int numberBuild)
        {
            if (ArrayBuilding.ContainsKey(numberBuild))
            {
                ArrayBuilding.Remove(numberBuild);

                Console.WriteLine($"Здание с номером {numberBuild} удалено");

                return true;
            }

            Console.WriteLine("Здания с данным номером нет");

            return false;
        }

        public Building GetBuild(int numberBuilding)
        {
            if (!ArrayBuilding.ContainsKey(numberBuilding))
            {
                return null;
            }
            return ArrayBuilding[numberBuilding];
        }
    }
}
