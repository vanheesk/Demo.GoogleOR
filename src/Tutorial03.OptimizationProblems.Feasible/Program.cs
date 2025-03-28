using Google.OrTools.Sat;

namespace Tutorial03.OptimizationProblems.Feasible;

internal class Program
{
    static void Main(string[] args)
    {
        // Create the CP-SAT model.
        CpModel model = new CpModel();

        // Create the variables with specified domains.
        IntVar a = model.NewIntVar(0, 15, "a"); // Units of product A
        IntVar b = model.NewIntVar(0, 10, "b");  // Units of product B

        // Add the constraints.
        model.Add(a + b <= 20); // Total production constraint
        model.Add(a >= 1 * b);  // Production ratio constraint

        // Define the objective: maximize the total profit.
        LinearExpr profit = 3 * a + 5 * b;
        model.Maximize(profit);

        // Create the solver.
        CpSolver solver = new CpSolver();
        solver.StringParameters = "enumerate_all_solutions:true";

        // Create a list to store all solutions.
        List<(int a, int b, long profit)> solutions = new List<(int a, int b, long profit)>();

        // Define a custom solution callback class.
        SolutionPrinter cb = new SolutionPrinter(a, b, profit, solutions);

        // Search for all solutions.
        solver.SolveWithSolutionCallback(model, cb);

        // Output all feasible solutions.
        Console.WriteLine("All feasible solutions:");
        foreach (var (aValue, bValue, profitValue) in solutions)
        {
            Console.WriteLine($"Produce {aValue} units of product A.");
            Console.WriteLine($"Produce {bValue} units of product B.");
            Console.WriteLine($"Total profit: {profitValue} euro");
            Console.WriteLine();
        }
    }
}

class SolutionPrinter : CpSolverSolutionCallback
{
    private readonly IntVar _a;
    private readonly IntVar _b;
    private readonly LinearExpr _profit;
    private readonly List<(int a, int b, long profit)> _solutions;

    public SolutionPrinter(IntVar a, IntVar b, LinearExpr profit, List<(int a, int b, long profit)> solutions)
    {
        _a = a;
        _b = b;
        _profit = profit;
        _solutions = solutions;
    }

    public override void OnSolutionCallback()
    {
        int aValue = (int)Value(_a);
        int bValue = (int)Value(_b);
        long profitValue = (long)Value(_profit);
        _solutions.Add((aValue, bValue, profitValue));
    }
}
