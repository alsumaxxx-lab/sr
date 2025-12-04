using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ср2
{
    internal class Settlement
    {
        private Building[] buildings = new Building[5];
        private int budjet;

        public Settlement(int InitialBudjet)
        {
            budjet = InitialBudjet;
        }

        public void AddBuilding(Building building)
        {
            for (int i = 0; i < buildings.Length; i++)
            {
                if (buildings[i] == null)
                {
                    if (budjet >= building.BuildCost)
                    {
                        buildings[i] = building;
                        budjet -= building.BuildCost;
                        Console.WriteLine($"Постройка {building.Name} добавлена");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Недостаточно средств для постройки.");
                        return;
                    }
                }
            }
            Console.WriteLine("Нет свободных слотов для постройки.");
        }
        

        public int GetTotalProduction()
        {
            int totalProduction = 0;
            for (int i = 0;i < buildings.Length;i++)
            {
                if (buildings[i] != null)
                {
                    totalProduction += buildings[i].Production;
                }
            }
            return totalProduction; 
        }

        public void ShowBuildings()
        {
            Console.WriteLine("Список:");
            for (int i = 0;i<buildings.Length;i++)
            {
                if (buildings[i] != null)
                {
                    buildings[i].DisplayInfo();  
                }
            }
        }
    }
}
