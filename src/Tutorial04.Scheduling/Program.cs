using Google.OrTools.Sat;
using Google.Protobuf.WellKnownTypes;
using System.Threading;

namespace Tutorial04.Scheduling;

internal class Program
{
    /// <summary>
    /// Key Concepts
    /// =================
    /// Tasks: Activities that need to be scheduled.
    /// Resources: Entities (e.g., machines, workers) that perform the tasks.
    /// Constraints: Rules that define when and how tasks can be scheduled (e.g., start times, durations, dependencies).
    /// Objective: Often involves minimizing the total time or cost, or maximizing resource utilization.
    /// 
    /// Example Problem
    /// =================
    /// Let's consider a simple job shop scheduling problem:
    ///   You have three tasks: Task A, Task B, and Task C.
    ///   Each task has a fixed duration: Task A takes 3 hours, Task B takes 2 hours, and Task C takes 4 hours.
    ///   Task B can only start after Task A is completed.
    ///   Task C can only start after Task B is completed.
    ///   You want to minimize the total time to complete all tasks.
    /// </summary>
    /// <param name="args"></param>
    static void Main(string[] args)
    {
        // Create the CP-SAT model.
        CpModel model = new CpModel();

        // Define the durations of the tasks.
        int durationA = 3;
        int durationB = 2;
        int durationC = 4;

        // Create interval variables for each task.
        IntVar startA = model.NewIntVar(0, 100, "startA");
        IntVar startB = model.NewIntVar(0, 100, "startB");
        IntVar startC = model.NewIntVar(0, 100, "startC");

        IntervalVar taskA = model.NewIntervalVar(startA, durationA, durationA, "taskA");
        IntervalVar taskB = model.NewIntervalVar(startB, durationB, durationB, "taskB");
        IntervalVar taskC = model.NewIntervalVar(startC, durationC, durationC, "taskC");

        // Add precedence constraints.
        model.Add(startB >= startA + durationA); // Task B starts after Task A finishes.
        model.Add(startC >= startB + durationB); // Task C starts after Task B finishes.

        // Define the objective: minimize the makespan (total completion time).
        IntVar makespan = model.NewIntVar(0, 100, "makespan");
        model.Add(makespan >= startC + durationC);
        model.Minimize(makespan);

        // Create the solver and solve the model.
        CpSolver solver = new CpSolver();
        CpSolverStatus status = solver.Solve(model);

        // Check if a solution was found.
        if (status == CpSolverStatus.Optimal)
        {
            Console.WriteLine($"Optimal schedule found!");
            Console.WriteLine($"Task A starts at: {solver.Value(startA)}");
            Console.WriteLine($"Task B starts at: {solver.Value(startB)}");
            Console.WriteLine($"Task C starts at: {solver.Value(startC)}");
            Console.WriteLine($"Total completion time (makespan): {solver.Value(makespan)} hours");
        }
        else
        {
            Console.WriteLine("No optimal schedule found.");
        }
    }
}
