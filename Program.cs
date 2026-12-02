int width = 20;
int height = 10;
bool isAlive = true;
const int birdPositionX = 5;
int birdPositionY = 5;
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

//This still needs to be tested.
void MakeBird()
{
    while (isAlive)
    {
        while (Console.KeyAvailable == true)
        {
            if (Console.ReadKey(true).Key == ConsoleKey.Spacebar)
            {
                birdPositionY -= 1;
            }
            else
            {
                birdPositionY += 1;
            }
        }
    }
}
// int[,] BirdCoordinates = new int[birdPositionX, birdPositionY];