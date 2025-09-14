using TilePuzzleBusinessLogic;

//TODO: Create namespace for this entry point.
namespace TilePuzzle
{
      public class Program 
    {
        public Program() 
        {
        }
        public static void Main(String [] args)
        {
            Solver solver = new Solver();
            //TODO: replace with something that allows for args to give different variations of class.
            solver.Solve();
        }
    }
}