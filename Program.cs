namespace basisprogrammering_AttackPlayerFunctions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int health = 100;
            int hits = 0;
            int misses =0;
            const float ACCURACY = 0.7f;

            Console.WriteLine("Spilleren starter med 100 health.");

            while (health > 0)
            {
                Console.Write("Indtast skade (positivt heltal): ");
                string input = Console.ReadLine();

                // Convert input to number. Check if valid.
                bool success = int.TryParse(input, out int damage);

                if (!success || damage <= 0)
                {
                    Console.WriteLine("Angreb fejlede: Ugyldigt input.");
                    //remember continue gåes to the next run of the while loop
                    continue;
                }

                // check if attack hits!
                if (IsAttackValid(health, ACCURACY))
                {
                    int oldHealth = health;
                    health = AttackPlayer(health, damage);
                    hits++;

                    Console.WriteLine($"Træffer! Gav {damage} skade. Health: {oldHealth} → {health}");
                }
                else
                {
                    misses++;
                    Console.WriteLine("Angreb missede (accuracy check).");
                }
            }

            Console.WriteLine($"\nSpilleren døde efter {hits} vellykkede angreb og {misses} missere");
        }

        // Funktion 1: Changes Player health (never less than 0)
        static int AttackPlayer(int health, int damage)
        {
            int newHealth = health - damage;
            if (newHealth < 0)
                newHealth = 0;

            return newHealth;
        }

        // Funktion 2: afgør om angrebet gik godt (true/false)
        static bool IsAttackValid(int health, float accuracy)
        {
            if (health <= 0) return false;
            Random rng = new Random();
            // 70% chance for at ramme
            return rng.NextDouble() < accuracy;
        }
    }
}

