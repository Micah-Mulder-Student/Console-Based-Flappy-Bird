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
            if (birdPositionY < 1 || birdPositionY >= 10)
            {
                Console.WriteLine("\n\n\nYou Died\n\n\n");
                Environment.Exit(0);
            }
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
    int starterTimer = 3;
    int fallTimer = 0;
    while (isAlive)
    {
        //Starts the game
        while (starterTimer > 0)
        {
            Console.Clear();
            PrintScreen();
            Console.WriteLine($"{starterTimer}...");
            Thread.Sleep(1000);
            starterTimer--;
        }
        Console.Clear();
        fallTimer += 1;
        //Controls the bird
        while (Console.KeyAvailable == true)
        {
            if (Console.ReadKey(true).Key == ConsoleKey.Spacebar || Console.ReadKey(true).Key == ConsoleKey.UpArrow)
            {
                birdPositionY -= 2;
                fallTimer = 0;
            }
        }
        //Forces the bird to always be falling
        birdPositionY += 1 + (fallTimer / 3);
        PrintScreen();
        Thread.Sleep(300);
    }
}
RunGame();