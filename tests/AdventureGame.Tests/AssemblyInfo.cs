using Xunit;

// Several tests redirect Console.In / Console.Out to drive Program.Main, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
