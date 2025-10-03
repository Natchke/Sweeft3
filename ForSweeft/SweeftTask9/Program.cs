using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    static bool showMessage = false;

    static async Task Main()
    {
       
        var printingTask = PrintZeroAndOneAsync();
        var messageTask = ShowMessagePeriodicallyAsync();


        await Task.WhenAll(printingTask, messageTask);
    }

    static async Task PrintZeroAndOneAsync()
    {
        bool toggle = true;
        while (true)
        {
            await semaphore.WaitAsync();
            try
            {
                if (!showMessage)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(toggle ? "1" : "0");
                    toggle = !toggle;
                }
            }
            finally
            {
                semaphore.Release();
            }

            await Task.Delay(100); 
        }
    }

    static async Task ShowMessagePeriodicallyAsync()
    {
        while (true)
        {
            await Task.Delay(5000);

          
            await semaphore.WaitAsync();
            showMessage = true;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nNeo, you are the chosen one");
            semaphore.Release();

            await Task.Delay(5000); 

           
            await semaphore.WaitAsync();
            showMessage = false;
            semaphore.Release();
        }
    }
}
