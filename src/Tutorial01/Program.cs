using Google.OrTools.Sat;

namespace Tutorial01;

internal class Program
{

    static void Main(string[] args)
    {
        // Create the CP-SAT model.
        CpModel model = new CpModel();

        // Create the variables with a reasonable domain.
        IntVar x = model.NewIntVar(0, 100, "x");
        IntVar y = model.NewIntVar(0, 100, "y");

        // Add the constraints.
        model.Add(x + y == 10);
        model.Add(x - y == 2);

        // Create the solver and solve the model.
        CpSolver solver = new CpSolver();
        CpSolverStatus status = solver.Solve(model);

        // Check if a solution was found.
        if (status == CpSolverStatus.Optimal || status == CpSolverStatus.Feasible)
        {
            Console.WriteLine($"Solution found!");
            Console.WriteLine($"x = {solver.Value(x)}");
            Console.WriteLine($"y = {solver.Value(y)}");
        }
        else
        {
            Console.WriteLine("No solution found.");
        }
    }

}
