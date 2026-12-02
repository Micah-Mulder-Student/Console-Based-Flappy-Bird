//Creates the size of the grid
int width = 20;
int height = 10;
bool isAlive = true;
const int birdPositionX = 3;
int birdPositionY = 5;
char[,] grid = new char[height, width];

//Method for printing the grid
void PrintScreen()
{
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
                if (grid[r, c].Equals('#') || birdPositionY < 1)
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
    for (int r = 0; r < height; r++)
    {
        for (int c = 0; c < width; c++)
        {
            Console.Write(grid[r, c] + " ");
        }
        Console.WriteLine("");
    }
}

//Runs the game.
void RunGame()
{
    while (isAlive)
    {
        Console.Clear();
        //Controls the bird
        while (Console.KeyAvailable == true)
        {
            if (Console.ReadKey(true).Key == ConsoleKey.Spacebar)
            {
                birdPositionY -= 2;
            }
        }
        //Forces the bird to always be falling
        birdPositionY += 1;
        PrintScreen();
        Thread.Sleep(500);
    }
}
RunGame();