using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    public class Game
    {
        private readonly Board board = new Board();
        private readonly ConsoleView view = new ConsoleView();
        public void Start() {
            // Board zeichnen
            view.Draw(board);
        }
    }
}
