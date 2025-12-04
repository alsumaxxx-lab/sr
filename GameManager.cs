using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ср2
{
    internal class GameManager
    {
        private Settlement settlement;
        private int gameTime;

        public GameManager(Settlement settlement, int gameTime)
        {
            this.settlement = settlement;
            this.gameTime = gameTime;
        }

        public void SimulateProduction()
        {
            int totalProduction = settlement.GetTotalProduction();
            int totalProduced = totalProduction = gameTime;
            Console.WriteLine($"Построено {totalProduced} за {gameTime} минут");
        }

    }
}
