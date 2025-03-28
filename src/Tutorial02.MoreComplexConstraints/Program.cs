using Google.OrTools.LinearSolver;
using Google.OrTools.Sat;

namespace Tutorial02.MoreComplexConstraints;

internal class Program
{

    /// <summary>
    /// Key Concepts:
    /// =================
    /// Inequality Constraints: Constraints that involve less than(<), greater than(>), less than or equal to(<=), and greater than or equal to(>=).
    /// Logical Constraints: Constraints that involve logical operations like AND, OR, NOT, and implications(if-then-else).
    /// Combining Constraints: Solving problems that require multiple constraints to be satisfied simultaneously.
    /// 
    /// Example Problem
    /// =================
    /// Let's consider a problem where we have three variables, x, y, and z, and we need to satisfy the following constraints:
    ///   x + y ≤ 15
    ///   x − y ≥ 5
    ///   z = x + y
    ///   x and y are integers between 0 and 20.
    ///   z is an integer between 0 and 30.
    ///   If x > 10, then y must be less than 5.
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        // Create the CP-SAT model.
        CpModel model = new CpModel();

        // Create the variables with specified domains.
        IntVar x = model.NewIntVar(0, 20, "x");
        IntVar y = model.NewIntVar(0, 20, "y");
        IntVar z = model.NewIntVar(0, 30, "z");

        // Add the constraints.
        model.Add(x + y <= 15);
        model.Add(x - y >= 5);
        model.Add(z == x + y);

        // Create Boolean variables for the conditions.
        ILiteral xGreaterThan10 = model.NewBoolVar("xGreaterThan10");
        ILiteral yLessThan5 = model.NewBoolVar("yLessThan5");

        // Link Boolean variables to the conditions.
        model.Add(x > 10).OnlyEnforceIf(xGreaterThan10);
        model.Add(x <= 10).OnlyEnforceIf(xGreaterThan10.Not());
        model.Add(y < 5).OnlyEnforceIf(yLessThan5);
        model.Add(y >= 5).OnlyEnforceIf(yLessThan5.Not());

        // Add the logical implication: if x > 10, then y < 5.
        model.AddImplication(xGreaterThan10, yLessThan5);

        // Create the solver and solve the model.
        CpSolver solver = new CpSolver();
        CpSolverStatus status = solver.Solve(model);

        // Check if a solution was found.
        if (status == CpSolverStatus.Optimal || status == CpSolverStatus.Feasible)
        {
            Console.WriteLine($"Solution found!");
            Console.WriteLine($"x = {solver.Value(x)}");
            Console.WriteLine($"y = {solver.Value(y)}");
            Console.WriteLine($"z = {solver.Value(z)}");
        }
        else
        {
            Console.WriteLine("No solution found.");
        }
    }
}
