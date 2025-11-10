using System;
using System.Collections.Generic;
using DemonKingSwarn.utils.fzf.Options;
using DemonKingSwarn.utils.fzf.process;

namespace FzfExample
{
    public class Program
    {
        public static void Main()
        {
            var games = new List<string>
            {
                "Hollow Knight",
                "Hades",
                "Stardew Valley",
                "Hades II",
                "Undertale",
                "SuperPacker",
            };

            var opts = FzfOptions.GetOpts(
                promptString: "Select a game: ",
                borderStyle: BorderStyle.Rounded,
                header: "Choose your favorite game",
                height: "40%",
                infoStyle: InfoStyle.Inline,
                ansi: true
            );

            try
            {
                using var fzf = new Fzf("fzf", opts);
                fzf.AddLines(games, flushLast: true);

                var output = fzf.GetOutput();

                if (string.IsNullOrEmpty(output))
                {
                    Console.WriteLine("No game selected.");
                    return;
                }

                Console.WriteLine($"\nYou selected: {output}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

