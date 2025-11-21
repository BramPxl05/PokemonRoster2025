namespace PokemonRoster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Pokemon[] pokemons = new Pokemon[6];
                pokemons[0] = new Pokemon()
                {
                    Name = "Pickachu",
                    Level = 1,
                    Type = "Energy"
                };
                pokemons[1] = new Pokemon();
                pokemons[1].Name = "Bulbasaur";
                pokemons[1].Level = 2;
                pokemons[1].Type = "Water";

                pokemons[2] = new Pokemon() { Name = "Charmander", Level = 3, Type = "Fire" };

                pokemons[3] = new Pokemon()
                {
                    Name = "Squirtle",
                    Level = 4,
                    Type = "Water"
                };

                Pokemon firstpokemon = pokemons[0];
                Console.WriteLine(firstpokemon);

                Array.Clear(pokemons, 3,1);
                //pokemons[3] = null;

                PrintPokemonRoster(pokemons);

                Console.WriteLine("Is lengte 6? " + IsValidPokemonRosterSize(pokemons));

                Pokemon[] pokemons2 = new Pokemon[]
                { 
                    new Pokemon(){ Name = "vaporion", Level = 1, Type = "Water" },
                    new Pokemon() { Name = "Lopunny", Level = 2, Type = "Energy" },
                    new Pokemon() { Name = "Gardevoir", Level = 3, Type = "Fairy" },
                    new Pokemon() { Name = "Ditto", Level = 4, Type = "Fire" },
                    new Pokemon() { Name = "Pikatchu", Level = 5, Type = "Energy" },
                    new Pokemon() { Name = "Eevee", Level = 6, Type = "Water" }
                };

                PrintPokemonRoster(pokemons2);

                Trainer trainer1 = new Trainer()
                {
                    Name = "Gigi",
                    Pokemons = pokemons
                };
                Trainer trainer2 = new Trainer()
                {
                    Name = "Cece",
                    Pokemons = pokemons2
                };

                Pokemon temp = trainer1.Pokemons[0];
                trainer1.Pokemons[0] = trainer2.Pokemons[0];
                trainer2.Pokemons[0] = temp;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }





            static void PrintPokemonRoster(Pokemon[] pokemons)
            {
                foreach (Pokemon element in pokemons)
                {
                    Console.WriteLine(element);
                }
            }

            static bool IsValidPokemonRosterSize(Pokemon[] strings)
            {
                if (strings.Length == 6)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }



        //static void Main(string[] args)
        //{
        //    string[] pokemons = new string[6];
        //    pokemons[0] = "Pickachu";
        //    pokemons[1] = "Bulbasaur";
        //    pokemons[2] = "Charmander";
        //    pokemons[3] = "Squirtle";

        //    Console.WriteLine(pokemons[0]);

        //    Array.Clear(pokemons, 3, 1);

        //    PrintPokemonRoster(pokemons);

        //    bool IsValidSize = IsValidPokemonRosterSize(pokemons);

        //    string[] pokemons2 = new string[6] { "vaporion", "Lopunny", "Gardevoir", "Ditto", "Pikatchu", "Eevee" };
        //}

        //static void PrintPokemonRoster(string[] pokemons)
        //{
        //    for (int i = 0; i < pokemons.Length; i++)
        //    {
        //        Console.WriteLine(pokemons[i]);
        //    }
        //}

        //static bool IsValidPokemonRosterSize(string[] strings)
        //{
        //    if (strings.Length == 6)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
    }
}
