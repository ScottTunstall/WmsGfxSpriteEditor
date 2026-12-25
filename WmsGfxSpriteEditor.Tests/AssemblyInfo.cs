using Xunit.Sdk;
using Xunit.v3;

// The clipboard and the keyboard state are shared by every test, so only one test may run at a time
[assembly: Parallelization(Mode = ParallelMode.None)]
