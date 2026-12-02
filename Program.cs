//Creates the size of the grid
int width = 20;
int height = 10;
bool isAlive = true;
const int birdPositionX = 5;
int birdPositionY = 5;
char[,] grid = new char[height, width];

//Loops through the grid and decides whether a certain point is a wall (#) or empty air (.)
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
        //Kills the player if they try to spawn on a #. Otherwise, creates the bird
        if (r == birdPositionY && c == birdPositionX)
        {
            if (grid[r, c].Equals('#'))
            {
                Console.WriteLine("\n\n\nYou Died\n\n\n");
                Environment.Exit(0);
            }
            else
            {
                grid[r, c] = '@';
            }
        }
    }
}

//Method for printing the grid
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