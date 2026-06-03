using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Sudoku_Trial
{
    public partial class MainWindow : Window
    {
        private SudokuBoard game = new SudokuBoard();
        private Button[,] cells = new Button[9, 9];
        private int selectedRow = -1;
        private int selectedCol = -1;

        public MainWindow()
        {
            InitializeComponent();
            BuildGrid();
            StartNewGame();
        }

        // ─── BUILD THE 9x9 GRID ───────────────────────────────────

        private void BuildGrid()
        {
            // Define 9 rows and 9 columns
            for (int i = 0; i < 9; i++)
            {
                SudokuGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
                SudokuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(45) });
            }

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var btn = new Button
                    {
                        FontSize = 18,
                        FontWeight = FontWeights.Bold,
                        Background = CellBackground(r, c),
                        Foreground = Brushes.White,
                        BorderBrush = new SolidColorBrush(Color.FromRgb(69, 71, 90)),
                        BorderThickness = new Thickness(
                            c % 3 == 0 ? 2 : 0.5,   // left
                            r % 3 == 0 ? 2 : 0.5,   // top
                            1, 1                      // right, bottom
                        ),
                        Cursor = Cursors.Hand
                    };

                    int row = r, col = c; // capture for lambda
                    btn.Click += (s, e) => CellClicked(row, col);

                    Grid.SetRow(btn, r);
                    Grid.SetColumn(btn, c);
                    SudokuGrid.Children.Add(btn);
                    cells[r, c] = btn;
                }
            }
        }

        private Brush CellBackground(int r, int c)
        {
            // Alternate box colors for visual grouping
            bool evenBox = ((r / 3) + (c / 3)) % 2 == 0;
            return evenBox
                ? new SolidColorBrush(Color.FromRgb(49, 50, 68))   // #313244
                : new SolidColorBrush(Color.FromRgb(30, 30, 46));  // #1e1e2e
        }

        // ─── GAME ACTIONS ─────────────────────────────────────────

        private void StartNewGame()
        {
            selectedRow = -1;
            selectedCol = -1;
            game.GenerateNewGame();
            RefreshBoard();
        }

        private void RefreshBoard()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int val = game.Board[r, c];
                    cells[r, c].Content = val == 0 ? "" : val.ToString();

                    if (game.IsGiven[r, c])
                    {
                        cells[r, c].Foreground = new SolidColorBrush(Color.FromRgb(137, 180, 250)); // blue = given
                        cells[r, c].IsEnabled = true; // still clickable to select, but we block input below
                    }
                    else
                    {
                        cells[r, c].Foreground = Brushes.White;
                    }

                    cells[r, c].Background = CellBackground(r, c);
                }
            }
        }

        // ─── CELL SELECTION ───────────────────────────────────────

        private void CellClicked(int row, int col)
        {
            selectedRow = row;
            selectedCol = col;
            HighlightSelection(row, col);
        }

        private void HighlightSelection(int row, int col)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (r == row && c == col)
                        cells[r, c].Background = new SolidColorBrush(Color.FromRgb(137, 180, 250)); // selected
                    else if (r == row || c == col)
                        cells[r, c].Background = new SolidColorBrush(Color.FromRgb(58, 60, 82));   // same row/col
                    else
                        cells[r, c].Background = CellBackground(r, c);
                }
            }
        }

        // ─── NUMPAD INPUT ─────────────────────────────────────────

        private void NumpadClicked(int number)
        {
            if (selectedRow == -1 || selectedCol == -1) return;
            if (game.IsGiven[selectedRow, selectedCol]) return; // can't edit given cells

            game.Board[selectedRow, selectedCol] = number;

            // Validate and color accordingly
            if (game.IsValidPlacement(game.Board, selectedRow, selectedCol, number) == false)
                cells[selectedRow, selectedCol].Foreground = new SolidColorBrush(Color.FromRgb(243, 139, 168)); // red = wrong
            else
                cells[selectedRow, selectedCol].Foreground = Brushes.White;

            cells[selectedRow, selectedCol].Content = number.ToString();
        }

        // ─── BUTTON CLICK HANDLERS ────────────────────────────────

        private void NewGame_Click(object sender, RoutedEventArgs e) => StartNewGame();

        private void Solve_Click(object sender, RoutedEventArgs e)
        {
            game.SolveForUI();
            RefreshBoard();
        }

        private void Hint_Click(object sender, RoutedEventArgs e)
        {
            var (row, col, value) = game.GetHint();
            if (row == -1) return;

            game.Board[row, col] = value;
            cells[row, col].Content = value.ToString();
            cells[row, col].Foreground = new SolidColorBrush(Color.FromRgb(166, 227, 161)); // green = hint
        }

        private void Erase_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRow == -1 || selectedCol == -1) return;
            if (game.IsGiven[selectedRow, selectedCol]) return;

            game.Board[selectedRow, selectedCol] = 0;
            cells[selectedRow, selectedCol].Content = "";
            cells[selectedRow, selectedCol].Foreground = Brushes.White;
            cells[selectedRow, selectedCol].Background = new SolidColorBrush(Color.FromRgb(137, 180, 250));
        }

        private void Num1_Click(object sender, RoutedEventArgs e) => NumpadClicked(1);
        private void Num2_Click(object sender, RoutedEventArgs e) => NumpadClicked(2);
        private void Num3_Click(object sender, RoutedEventArgs e) => NumpadClicked(3);
        private void Num4_Click(object sender, RoutedEventArgs e) => NumpadClicked(4);
        private void Num5_Click(object sender, RoutedEventArgs e) => NumpadClicked(5);
        private void Num6_Click(object sender, RoutedEventArgs e) => NumpadClicked(6);
        private void Num7_Click(object sender, RoutedEventArgs e) => NumpadClicked(7);
        private void Num8_Click(object sender, RoutedEventArgs e) => NumpadClicked(8);
        private void Num9_Click(object sender, RoutedEventArgs e) => NumpadClicked(9);
    }
}