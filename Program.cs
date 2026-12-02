void DrawGrid()
{
int gridWidth = 20;
int gridHeight = 10;

char[,] grid = new char[gridWidth, gridHeight];
for (int i = 0; i < gridHeight; i++)
{
    for (int o = 0; o < gridWidth; o++)
    {
    Console.Write('#' + " ");
    }
    Console.WriteLine();
}
}

DrawGrid();