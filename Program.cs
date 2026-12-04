//Creates the size of the grid
int width = 20;
int height = 10;
char[,] grid = new char[height, width];

//Player variables
bool isAlive = true;
const int birdPositionX = 3;
int birdPositionY = 5;
int score = 1;

//Pipes
int pipe1PositionX = 20;
int pipe2PositionX = 30;
int pipe3PositionX = 40;
int pipe1OpeningY = Random.Shared.Next(2, 8);
int pipe2OpeningY = Random.Shared.Next(2, 8);
int pipe3OpeningY = Random.Shared.Next(2, 8);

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
            //Pipe Generation
            if (c == pipe1PositionX)
            {
                if (r != pipe1OpeningY && r != pipe1OpeningY - 1)
                {
                    grid[r, c] = '#';
                }
                else
                {
                    grid[r, c] = '.';
                }
            }
            if (c == pipe2PositionX)
            {
                if (r != pipe2OpeningY && r != pipe2OpeningY - 1)
                {
                    grid[r, c] = '#';
                }
                else
                {
                    grid[r, c] = '.';
                }
            }
            if (c == pipe3PositionX)
            {
                if (r != pipe3OpeningY && r != pipe3OpeningY - 1)
                {
                    grid[r, c] = '#';
                }
                else
                {
                    grid[r, c] = '.';
                }
            }
            //Kills the player if they try to spawn on a #. Otherwise, creates the bird
            if (birdPositionY < 1 || birdPositionY >= 10)
            {
                Console.WriteLine("\n\n\nYou Died\n\n\n");
                Console.WriteLine("Score: " + (score - 1));
                Environment.Exit(0);
            }
            if (r == birdPositionY && c == birdPositionX)
            {
                if (grid[r, c].Equals('#'))
                {
                    Console.WriteLine("\n\n\nYou Died\n\n\n");
                    Console.WriteLine("Score: " + (score - 1));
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
    Console.WriteLine(score - 1);
}

//Runs the game.
void RunGame()
{
    int starterTimer = 3;
    int fallTimer = 0;
    while (isAlive)
    {
        //Add score when the bird passes the pipe!!!
        if (pipe1PositionX == birdPositionX || pipe2PositionX == birdPositionX || pipe3PositionX == birdPositionX)
        {
            score++;
        }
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
        //Moves the pipes
        pipe1PositionX -= 1;
        pipe2PositionX -= 1;
        pipe3PositionX -= 1;
        //Checks if the pipes are off the screen and resets them if they are
        if (pipe1PositionX < 0)
        {
            pipe1OpeningY = Random.Shared.Next(2, 8);
            pipe1PositionX = 30;
        }
        if (pipe2PositionX < 0)
        {
            pipe2OpeningY = Random.Shared.Next(2, 8);
            pipe2PositionX = 30;
        }
        if (pipe3PositionX < 0)
        {
            pipe3OpeningY = Random.Shared.Next(2, 8);
            pipe3PositionX = 30;
        }
    }
}
RunGame();

