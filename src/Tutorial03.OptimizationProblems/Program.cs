using Google.OrTools.Sat;

namespace Tutorial03.OptimizationProblems;

internal class Program
{

    /// <summary>
    /// Key Concepts
    /// =================
    /// Objective Function:  A function that you want to maximize or minimize, subject to certain constraints.
    /// Feasible Solutions:  Solutions that satisfy all the constraints.
    /// Optimal Solution:    The best feasible solution that maximizes or minimizes the objective function.
    /// 
    /// Example Problem
    /// =================
    /// Let's consider a simple optimization problem:
    ///   You have two products, A and B.
    ///   You want to maximize the total profit.
    ///   The profit for product A is €3 per unit, and for product B, it is €5 per unit.
    ///   You have the following constraints:
    ///   You can produce at most 10 units of product A and 8 units of product B.
    ///   The total production of A and B should not exceed 15 units.
    ///   The production of A should be at least twice the production of B.
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        // Create the CP-SAT model.
        CpModel model = new CpModel();

        // Create the variables with specified domains.
        IntVar a = model.NewIntVar(0, 10, "a"); // Units of product A
        IntVar b = model.NewIntVar(0, 8, "b");  // Units of product B

        // Add the constraints.
        model.Add(a + b <= 15); // Total production constraint
        model.Add(a >= 2 * b);  // Production ratio constraint

        // Define the objective: maximize the total profit.
        LinearExpr profit = 3 * a + 5 * b;
        model.Maximize(profit);
        
        // Create the solver and solve the model.
        CpSolver solver = new CpSolver();
        CpSolverStatus status = solver.Solve(model);

        // Check for the optimal solution.
        if (status == CpSolverStatus.Optimal)
        {
            Console.WriteLine($"Optimal solution found!");
            Console.WriteLine($"Produce {solver.Value(a)} units of product A.");
            Console.WriteLine($"Produce {solver.Value(b)} units of product B.");
            Console.WriteLine($"Total profit: {solver.ObjectiveValue} euro");
        }
        else
        {
            Console.WriteLine("No optimal solution found.");
        }
    }
}
