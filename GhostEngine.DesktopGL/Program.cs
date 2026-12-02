using GhostEngine;
using GhostEngine.DesktopGL.Editor;
using GhostEngine.DesktopGL.GameEngine;


internal class Program
{
    /// <summary>
    /// The main entry point for the application. 
    /// This creates an instance of your game and calls the Run() method 
    /// </summary>
    /// <param name="args">Command-line arguments passed to the application.</param>
    private static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--play")
        {
            using var game = new GameRunner(args[1]);
            game.Run();
        }
        else
        {
            using var editor = new LevelEditor();
            editor.Run();
        }
    }
}