using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    public class ConsoleView
    {
        public void Draw(Board board)
        {
            Console.WriteLine(@"
+-----+-----+-----+
|  1  |  2  |  3  |
|     |     |     |
+-----+-----+-----+
|  4  |  5  |  6  |
|     |     |     |
+-----+-----+-----+
|  7  |  8  |  9  |
|     |     |     |
+-----+-----+-----+");
        }
    }
    }
}
