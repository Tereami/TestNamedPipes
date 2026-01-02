using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace TestNamedPipes.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Client app started");

            var pipeClient = new NamedPipeClientStream(".", "testpipe", PipeDirection.InOut);
            Console.Write("Wait for connection...");
            await pipeClient.ConnectAsync();
            Console.WriteLine("Connected!");

            var reader = new StreamReader(pipeClient);
            var writer = new StreamWriter(pipeClient) { AutoFlush = true };

            while (true)
            {
                Console.Write("Message to sent: ");
                string? message = Console.ReadLine();
                if (message != null)
                    await writer.WriteLineAsync(message);

                string? response = await reader.ReadLineAsync();
                if (response != null)
                    Console.WriteLine($"Server response: {response}");
            }
        }
    }
}
