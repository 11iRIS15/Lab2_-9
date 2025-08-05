using System;

class Program
{
    static void Main()
    {
        // Step 1: Initialize board
        char[] letters = { 'A', 'A', 'B', 'B', 'C', 'C', 'D', 'D',
                           'E', 'E', 'F', 'F', 'G', 'G', 'H', 'H' };

        Shuffle(letters); // Randomize letters

        char[,] board = new char[4, 4];
        bool[,] matched = new bool[4, 4];

        
        int index = 0;
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                board[i, j] = letters[index++];

        int totalMatches = 0;

        // Game loop
        while (totalMatches < 8)
        {
            DisplayBoard(board, matched);

            Console.Write("\nPick first position (row and column from 1 to 4, space-separated): ");
            int row1 = GetValidIndex();
            int col1 = GetValidIndex();

            if (matched[row1, col1])
            {
                Console.WriteLine("That card is already matched. Try again.");
                continue;
            }

            Console.Write("Pick second position (row and column from 1 to 4, space-separated): ");
            int row2 = GetValidIndex();
            int col2 = GetValidIndex();

            if (matched[row2, col2] || (row1 == row2 && col1 == col2))
            {
                Console.WriteLine("Invalid second pick. Either matched or same as first. Try again.");
                continue;
            }

            // Show picks
            Console.WriteLine("\nYou flipped:");
            Console.WriteLine($"[{row1 + 1},{col1 + 1}] = {board[row1, col1]}");
            Console.WriteLine($"[{row2 + 1},{col2 + 1}] = {board[row2, col2]}");

            // Check match
            if (board[row1, col1] == board[row2, col2])
            {
                Console.WriteLine("✅ Match found!");
                matched[row1, col1] = true;
                matched[row2, col2] = true;
                totalMatches++;
            }
            else
            {
                Console.WriteLine("❌ Not a match.");
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            Console.Clear();
        }

        // Game over
        DisplayBoard(board, matched);
        Console.WriteLine("\n🎉 Congratulations! You matched all pairs.");
    }

    // Shuffle letters using Fisher–Yates algorithm
    static void Shuffle(char[] array)
    {
        Random rand = new Random();
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = rand.Next(i + 1);
            char temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    
    static void DisplayBoard(char[,] board, bool[,] matched)
    {
        Console.WriteLine("Memory Board:");
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (matched[i, j])
                    Console.Write(" " + board[i, j] + " ");
                else
                    Console.Write(" * ");
            }
            Console.WriteLine();
        }
    }

    
    static int GetValidIndex()
    {
        int value;
        while (!int.TryParse(Console.ReadLine(), out value) || value < 1 || value > 4)
        {
            Console.Write("Invalid input. Enter a number between 1 and 4: ");
        }
        return value - 1;
    }
}
