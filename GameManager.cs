using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    public class GameManager
    {
        public List<Player> Players { get; private set; }

        public delegate void EndGameBehaviour(Player player);

        public EndGameBehaviour EndGameEvent;

        private bool isRun;
        private int currentPlayerID;

        public GameManager()
        {
            Players = new List<Player>();
            currentPlayerID = 0;
            isRun = false;
        }
        public void AddPlayer(Player player) => Players.Add(player);

        public void StartGame()
        {
            isRun = true;

            foreach (Player player in Players)
                player.ArrangeShips();


            Thread th = new Thread(() =>
            {
                while (isRun)
                {
                    Players[currentPlayerID].MakeMove();

                    if (Players[currentPlayerID].EnemyField.IsAllShipsDestroyed())
                    {
                        EndGame();
                        break;
                    }
                    currentPlayerID = (currentPlayerID + 1) % Players.Count;
                }
            });

            th.IsBackground = true;
            th.Start();
        }
        public void EndGame()
        {
            EndGameEvent(Players[currentPlayerID]);
            isRun = false;
        }
    }
}
