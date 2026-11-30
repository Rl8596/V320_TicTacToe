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
    }
}
