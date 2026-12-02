int width = 20;
int height = 10;
char[,] grid = new char[height, width];
for (int r = 0; r < height; r++)
{
    for (int c = 0; c < width; c++)
    {
        if (r == 0 || r == height - 1 || c == 0 || c == width - 1)
        {
            grid[r, c] = '#';
        }
        else
        {
            grid[r, c] = '.';
        }
    }
}
void PrintScreen()
{
    for (int r = 0; r < height; r++)
    {
        for (int c = 0; c < width; c++)
        {
            Console.Write(grid[r, c] + " ");
        }
        Console.WriteLine("");
    }
}
PrintScreen();