using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ср2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Building[] buildings = new Building[2];
            buildings[0] = new Building("Ферма", 100, 20);
            buildings[1] = new Building("Лесопилка",100,40);

            for (int i=0;  i<buildings.Length; i++)
            {
                buildings[i].DisplayInfo();
            }

            Settlement settlement = new Settlement(300);

            for (int i = 0; i < buildings.Length; i++)
            {
                settlement.AddBuilding(buildings[i]);
            }

            settlement.ShowBuildings();
            Console.WriteLine($"Общее производство: {settlement.GetTotalProduction()} ресурсов в минуту");

            GameManager gameManager = new GameManager(settlement, 10);
            gameManager.SimulateProduction();
        }


    }
}
