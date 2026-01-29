using System;

class Game
{
    private Board board;
    private int currentPlayer;

    
    public void Run()
    {
        bool playAgain = true;

        while (playAgain)
        {
            StartGame();

            Console.Write("Aya mikhahid dobare bazi konid? (y/n): ");
            string input = Console.ReadLine();
            playAgain = (input.ToLower() == "y");
        }
    }

    
    private void StartGame()
    {
        board = new Board();
        currentPlayer = 1;
        int status = 0;

        while (status == 0)
        {
            Console.Clear();
            board.Draw();

            char symbol = currentPlayer == 1 ? 'X' : 'O';

            Console.WriteLine($"Bazikon {currentPlayer} nobate shomast ({symbol})");
            Console.Write("Shomare khane ra vared konid: ");

            bool ok = int.TryParse(Console.ReadLine(), out int choice);

            if (!ok || !board.PlaceSymbol(choice, symbol))
            {
                Console.WriteLine("Voroodi ghalat ya khane por ast! Enter bezan...");
                Console.ReadLine();
                continue;
            }

            status = board.CheckWin();
            currentPlayer = currentPlayer == 1 ? 2 : 1;
        }

        Console.Clear();
        board.Draw();

        if (status == 1)
        {
            int winner = currentPlayer == 1 ? 2 : 1;
            Console.WriteLine($"Bazikon {winner} barande shod!");
        }
        else
        {
            Console.WriteLine("Bazi mosavi shod!");
        }

        Console.WriteLine("Enter bezan baraye edame...");
        Console.ReadLine();
    }
}
