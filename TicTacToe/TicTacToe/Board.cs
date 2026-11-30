using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    public class Board
    {
        private readonly Mark[] cells = new Mark[9]; 
        public Mark GetCell(int cell)
        {
            if (cell < 0 || cell > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(cell));
            }
            return cells[cell -1];
        }

        public bool TryPlaceMark(int cell, Mark mark)
        {
            // 1. Prüfung ob cell zwischen 1-9 wenn nein return false
            if (cell <= 0 || cell > 9) {
            return false;
            // 2. Prüfung ob mark X oder O wenn nein return false
            // 3. Prüfung ob cell Empty wenn nein return false
            // Andererfalls gewünschte Mar4k setzten und return

        }
    }
}
