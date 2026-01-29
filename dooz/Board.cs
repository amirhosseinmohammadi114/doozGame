using System;

class Board
{
    private char[] cells = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };

    
    public void Draw()
    {
        Console.WriteLine("     |     |     ");
        Console.WriteLine($"  {cells[0]}  |  {cells[1]}  |  {cells[2]}  ");
        Console.WriteLine("_____|_____|_____");
        Console.WriteLine("     |     |     ");
        Console.WriteLine($"  {cells[3]}  |  {cells[4]}  |  {cells[5]}  ");
        Console.WriteLine("_____|_____|_____");
        Console.WriteLine("     |     |     ");
        Console.WriteLine($"  {cells[6]}  |  {cells[7]}  |  {cells[8]}  ");
        Console.WriteLine("     |     |     ");
    }

    
    public bool PlaceSymbol(int choice, char symbol)
    {
        if (choice < 1 || choice > 9)
            return false;

        if (cells[choice - 1] == 'X' || cells[choice - 1] == 'O')
            return false;

        cells[choice - 1] = symbol;
        return true;
    }

    
    public int CheckWin()
    {
        int[,] wins =
        {
            {0,1,2},{3,4,5},{6,7,8},
            {0,3,6},{1,4,7},{2,5,8},
            {0,4,8},{2,4,6}
        };

        for (int i = 0; i < 8; i++)
        {
            if (cells[wins[i, 0]] == cells[wins[i, 1]] &&
                cells[wins[i, 1]] == cells[wins[i, 2]])
                return 1;
        }

        foreach (char c in cells)
            if (c != 'X' && c != 'O')
                return 0;

        return -1;
    }
}
