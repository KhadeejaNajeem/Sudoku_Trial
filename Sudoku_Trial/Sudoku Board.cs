using System;
using System.Collections.Generic;
using System.Linq;

namespace Sudoku_Trial
{
    public class SudokuBoard
    {
        private int[,] solution = new int[9, 9];
        public int[,] Board = new int[9, 9];
        public bool[,] IsGiven = new bool[9, 9]; // tracks which cells are pre-filled (locked)

        private Random rng = new Random();

        // ─── PUBLIC METHODS ───────────────────────────────────────

        public void GenerateNewGame()
        {
            solution = new int[9, 9];
            Board = new int[9, 9];
            IsGiven = new bool[9, 9];

            FillBoard(solution);         // Step 1: generate full solution
            CopyBoard(solution, Board);  // Step 2: copy to playing board
            RemoveNumbers(Board);        // Step 3: remove ~45 numbers
            MarkGivens();                // Step 4: lock the pre-filled cells
        }

        public bool IsSolved()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (Board[r, c] == 0) return false;
            return true;
        }

        public bool IsValidPlacement(int[,] board, int row, int col, int num)
        {
            // Check row
            for (int c = 0; c < 9; c++)
                if (board[row, c] == num) return false;

            // Check column
            for (int r = 0; r < 9; r++)
                if (board[r, col] == num) return false;

            // Check 3x3 box
            int boxRow = (row / 3) * 3;
            int boxCol = (col / 3) * 3;
            for (int r = boxRow; r < boxRow + 3; r++)
                for (int c = boxCol; c < boxCol + 3; c++)
                    if (board[r, c] == num) return false;

            return true;
        }

        public void SolveForUI()
        {
            CopyBoard(solution, Board); // just reveal the solution
        }

        public (int row, int col, int value) GetHint()
        {
            // Find an empty cell and return its solution value
            var emptyCells = new List<(int, int)>();
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (Board[r, c] == 0)
                        emptyCells.Add((r, c));

            if (emptyCells.Count == 0) return (-1, -1, -1);

            var (row, col) = emptyCells[rng.Next(emptyCells.Count)];
            return (row, col, solution[row, col]);
        }

        // ─── PRIVATE HELPERS ──────────────────────────────────────

        private bool FillBoard(int[,] board)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r, c] == 0)
                    {
                        var numbers = Enumerable.Range(1, 9)
                                                .OrderBy(_ => rng.Next())
                                                .ToList();
                        foreach (int num in numbers)
                        {
                            if (IsValidPlacement(board, r, c, num))
                            {
                                board[r, c] = num;
                                if (FillBoard(board)) return true;
                                board[r, c] = 0;
                            }
                        }
                        return false; // backtrack
                    }
                }
            }
            return true; // board fully filled
        }

        private void RemoveNumbers(int[,] board)
        {
            int cellsToRemove = 45;
            var cells = Enumerable.Range(0, 81)
                                  .OrderBy(_ => rng.Next())
                                  .ToList();

            foreach (int cell in cells)
            {
                if (cellsToRemove == 0) break;

                int row = cell / 9;
                int col = cell % 9;
                int backup = board[row, col];

                board[row, col] = 0;

                // Check if still uniquely solvable
                int[,] temp = new int[9, 9];
                CopyBoard(board, temp);
                if (CountSolutions(temp) != 1)
                    board[row, col] = backup; // put it back
                else
                    cellsToRemove--;
            }
        }

        private int CountSolutions(int[,] board, int count = 0)
        {
            if (count > 1) return count; // stop early if more than 1 solution

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r, c] == 0)
                    {
                        for (int num = 1; num <= 9; num++)
                        {
                            if (IsValidPlacement(board, r, c, num))
                            {
                                board[r, c] = num;
                                count = CountSolutions(board, count);
                                board[r, c] = 0;
                            }
                        }
                        return count;
                    }
                }
            }
            return count + 1; // found a solution
        }

        private void MarkGivens()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    IsGiven[r, c] = Board[r, c] != 0;
        }

        private void CopyBoard(int[,] from, int[,] to)
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    to[r, c] = from[r, c];
        }
    }
}