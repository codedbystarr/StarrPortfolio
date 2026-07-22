using System;
using System.Reflection.Metadata.Ecma335;

namespace StarrPortfolio
{
    class Program
    {
        static int playerHP = 100;
        static int enemyHP = 90;
        static int playersHealsLeft = 3;
        static void Main(string[] args)
        {
            bool keepRunning = true;
            while (keepRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===================================================");
                Console.WriteLine("        CODEDBYSTARR - C# PORTFOLIO MASTER         ");
                Console.WriteLine("===================================================");
                Console.ResetColor();
                Console.WriteLine("1) Run Retro RPG Game");
                Console.WriteLine("2) Run Shift-Coder Energy Planner");
                Console.WriteLine("3) [COMING SOON] - Inventory Tracker");
                Console.WriteLine("4) View Developer Details & Links");
                Console.WriteLine("5) Exit Portfolio");
                Console.ResetColor();
                Console.WriteLine("===================================================");
                Console.Write("\nSelect an option (1-5): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunRetroRpgGame();
                        break;
                    case "2":
                        RunEnergyPlanner();
                        break;
                    case "3":
                        RunInventoryTracker();
                        break;
                    case "4":
                        DisplayDeveloperInfo();
                        break;
                    case "5":
                        keepRunning = false;
                        Console.WriteLine("\nThank you for viewing my portfolio!");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nInvalid choice. Press any key to try again...");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }


        // ==========================================================
        // Project 1: Retro RPG Game
        // ==========================================================
        static bool RunRetroRpgGame()
        {
            bool stayInGame = true;

            while (stayInGame)
            {
                playerHP = 100;
                enemyHP = 90;
                playersHealsLeft = 3;

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=== [LAUNCHING: RETRO RPG GAME] ===");
                Console.ResetColor();

                // // Visual Styling: Matrix Green & Cyberpunk Yellow
                Console.Title = "Retro RPG combat Simulator";
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("==================================================");
                Console.WriteLine("//      WELCOME TO THE RETRO RPG SIMULATOR      //");
                Console.WriteLine("==================================================");
                Console.ResetColor();
                Console.WriteLine("\n// A ferocious Orc blocks your path! Prepare to fight...\n");

                // // Core Game Loop
                while (playerHP > 0 && enemyHP > 0)
                {
                    DisplayStatus();
                    DisplayMenu();

                    string choice = Console.ReadLine();
                    Console.WriteLine(); // Blank line for spacing

                    switch (choice)
                    {
                        case "1":
                            ExecuteAttack();
                            break;
                        case "2":
                            ExecuteHeal();
                            break;
                        case "3":
                            ExecuteRun();
                            return true; // Ends the game immediately
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("// Invalid action! The Orc exploits your hesitation!");
                            Console.ResetColor();
                            EnemyTurn();
                            break;
                    }

                    Console.WriteLine("\n// Press [ENTER] to continue to the next round...");
                    Console.ReadLine();
                    Console.Clear();
                }

                // // End Game Check
                CheckMatchResult();

                static void DisplayStatus()
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[Hero HP: {playerHP}/100] (Heals left: {playersHealsLeft})");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"\t\t[Orc HP: {enemyHP}/90]");
                    Console.ResetColor();
                    Console.WriteLine("--------------------------------------------------");
                }

                static void DisplayMenu()
                {
                    Console.WriteLine("// Choose your tactical action:");
                    Console.WriteLine("1. Attack (Deals 10-25 DMG)");
                    Console.WriteLine("2. Cast Heal (Restores 20-35 HP)");
                    Console.WriteLine("3. Retreat");
                    Console.WriteLine("\n// Enter action (1-3): ");
                }

                static void ExecuteAttack()
                {
                    Random rand = new Random();
                    int damage = rand.Next(10, 26);
                    enemyHP -= damage;

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"// CRITICAL HIT! You strike the Orc for {damage} damage!");
                    Console.ResetColor();

                    if (enemyHP > 0)
                    {
                        EnemyTurn();
                    }
                }

                static void ExecuteHeal()
                {
                    if (playersHealsLeft > 0)
                    {
                        Random rand = new Random();
                        int heal = rand.Next(20, 36);
                        playerHP += heal;
                        if (playerHP > 100) playerHP = 100; // Cap at max health

                        playersHealsLeft--;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"// HOLY SPELL! You recovered {heal} HP!");
                        Console.ResetColor();

                        EnemyTurn();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("// Out of mana! Your heal fails, leaving you open!");
                        Console.ResetColor();
                        EnemyTurn();
                    }
                }
                static void EnemyTurn()
                {
                    Random rand = new Random();
                    int enemyDamage = rand.Next(12, 23); // Enemy hits harder
                    playerHP -= enemyDamage;

                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine($"// COUNTER-ATTACK! The Orc slashes you for {enemyDamage} damage!");
                    Console.ResetColor();
                }

                static void ExecuteRun()
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("// You threw down a smoke bomb and escaped safely. Game Over.");
                    Console.ResetColor();

                    Console.WriteLine("\nPress any key to return to the Main Menu...");
                    Console.ReadKey();
                }

                static void CheckMatchResult()
                {
                    if (playerHP <= 0 && enemyHP <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("// Mutually assured destruction! You both fell in battle.");
                        Console.ResetColor();
                    }
                    else if (enemyHP <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("// VICTORY! The Orc falls. Your name will be remembered!");
                        Console.ResetColor();
                    }
                    else if (playerHP <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("// DEFEAT! You were overtaken by the orc...");
                        Console.ResetColor();
                    }
                }
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Any Key] Play Another Match | [ESC] Return to Main Menu");
                Console.ResetColor();

                ConsoleKeyInfo keyPressed = Console.ReadKey(true);

                if (keyPressed.Key == ConsoleKey.Escape)
                {
                    stayInGame = false;
                }
            }
            return true;
        }
        // ==========================================================
        // Project 2: Energy Planner
        // ==========================================================
        static bool RunEnergyPlanner()
        {
            bool stayInPlanner = true;

            while (stayInPlanner)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=== [LAUNCHING: SHIFT-CODER PLANNER] ===");
                Console.ResetColor();

                Console.WriteLine("/\nThis tool calculates optimal coding blocks based on your sleep/shift schedules.");

                // Collect inputs from the user
                Console.Write("\nEnter your shift start time (e.g., 22:00): ");
                string? shiftStartInput = Console.ReadLine();
                Console.Write("Enter your wake up time (e.g., 07:00): ");
                string? sleepEndInput = Console.ReadLine();

                // Error Handling: Validates user input using TryParse to prevent application crashes
                if (!TimeSpan.TryParse(shiftStartInput, out TimeSpan shiftStart) ||
                    !TimeSpan.TryParse(sleepEndInput, out TimeSpan sleepEnd))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nError: Please use a valid 24-hour HH:MM format (like 22:00).");
                    Console.ResetColor();
                    Console.WriteLine("\nPress any key to restart...");
                    Console.ReadKey();
                    continue;
                }

                // Engineering Logic: Calculate low-fatigue energy windows
                // Window 1: Post-wakeup clarity block (1 hour after waking up)
                TimeSpan postWakeupBlock = sleepEnd.Add(TimeSpan.FromHours(1));

                // Window 2: Pre-shift focus block (2.5 hours before shift starts)
                TimeSpan preShiftBlock = shiftStart.Subtract(TimeSpan.FromHours(2.5));

                // Normalize times if they wrap past a 24-hour cycle
                if (postWakeupBlock.Days > 0) postWakeupBlock = postWakeupBlock.Subtract(TimeSpan.FromDays(1));
                if (preShiftBlock.Ticks < 0) preShiftBlock = preShiftBlock.Add(TimeSpan.FromDays(1));

                // Clean, professional data output
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n==================================================");
                Console.WriteLine("          Optimal Coding Windows Generated          ");
                Console.WriteLine("====================================================");
                Console.ResetColor();
                Console.WriteLine($"-> Post-Wakeup Energy Block: {postWakeupBlock:hh\\:mm}");
                Console.WriteLine($"-> Pre-Shift Focus Block: {preShiftBlock:hh\\:mm}");
                Console.WriteLine("-> Target Session Duration: 1 hour");
                Console.WriteLine("=====================================================");

                // Safety brake so they can read the calculation results
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Any key] Run Another Calculation | [ESC] Return to Main Menu");
                Console.ResetColor();

                ConsoleKeyInfo keyPressed = Console.ReadKey(true);
                if (keyPressed.Key == ConsoleKey.Escape)
                {
                    stayInPlanner = false;
                }
            }
            return true;
        }

        static void RunInventoryTracker()
        {
            // Temporary Placeholder
        }


        static void DisplayDeveloperInfo()
        {
            // Temporary Placeholder
        }
    }
}