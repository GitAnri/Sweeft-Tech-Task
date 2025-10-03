using System;
using System.Threading;
using System.Threading.Tasks;

namespace TeacherInfoApp
{
    public static class Neo
    {
        public static async Task RunSimulation()
        {
            var semaphore = new SemaphoreSlim(1, 1);
            var cts = new CancellationTokenSource();

            // Task 1: Continuous 1/0 output
            var outputTask = Task.Run(async () =>
            {
                int toggle = 1;
                while (!cts.Token.IsCancellationRequested)
                {
                    await semaphore.WaitAsync();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(toggle);
                    toggle = 1 - toggle;
                    semaphore.Release();
                    await Task.Delay(100); // small delay to make it readable
                }
            }, cts.Token);

            // Task 2: Periodic message
            var messageTask = Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    await Task.Delay(5000); // every 5 seconds

                    await semaphore.WaitAsync();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nNeo, you are the chosen one");
                    await Task.Delay(5000);
                    semaphore.Release();
                }
            }, cts.Token);

            Console.WriteLine("Press Enter to stop the simulation...\n");
            Console.ReadLine();

            // Stop all tasks
            cts.Cancel();
            await Task.WhenAll(outputTask, messageTask);

            Console.ResetColor();
        }
    }
}