using System;
using System.Collections.Generic;

class Program
{
    
    static Dictionary<string, (int, int)> knightMoves = new Dictionary<string, (int, int)>
    {
        {"UL", (2, -1)},  
        {"UR", (2, 1)},   
        {"LU", (1, -2)},  
        {"LD", (-1, -2)}, 
        {"RU", (1, 2)},   
        {"RD", (-1, 2)},  
        {"DL", (-2, -1)}, 
        {"DR", (-2, 1)}  
    };

    static void Main()
    {
        
        Console.WriteLine("Enter fruit locations (example: C4+,C7*,E3-,E1=,H4*): ");
        string fruitsInput = Console.ReadLine();

        Console.WriteLine("Enter knight's starting position (example: B6): ");
        string knightStart = Console.ReadLine().ToUpper();

        Console.WriteLine("Enter knight moves separated by commas (example: DR,RD,RD,LD,RU,UR,UL): ");
        string[] moves = Console.ReadLine().Split(',');

      
        Dictionary<string, char> board = new Dictionary<string, char>();
        foreach (var item in fruitsInput.Split(','))
        {
            string pos = item.Substring(0, 2).ToUpper(); 
            char fruit = item[2];
            board[pos] = fruit;
        }

     
        int ColumnToIndex(char col) => col - 'A' + 1;
        char IndexToColumn(int col) => (char)('A' + col - 1);

      
        int knightCol = ColumnToIndex(knightStart[0]);
        int knightRow = int.Parse(knightStart.Substring(1));

        List<char> collectedFruits = new List<char>();

        foreach (var mov in moves)
        {
            var (deltaRow, deltaCol) = knightMoves[mov];

            knightRow += deltaRow;
            knightCol += deltaCol;

            
            if (knightRow < 1 || knightRow > 8 || knightCol < 1 || knightCol > 8)
                continue;

            string newPos = $"{IndexToColumn(knightCol)}{knightRow}";

            if (board.ContainsKey(newPos))
            {
                collectedFruits.Add(board[newPos]);
                board.Remove(newPos); 
            }
        }

       
        Console.WriteLine("The collected fruits are: " + string.Join("", collectedFruits));

        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
