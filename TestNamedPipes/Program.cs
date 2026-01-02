using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace TestNamedPipes
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Server app started");

            var pipeServer = new NamedPipeServerStream("testpipe", PipeDirection.InOut);
            Console.Write("Server is waiting for connection...");
            await pipeServer.WaitForConnectionAsync();
            Console.WriteLine("Client is connected!");

            var reader = new StreamReader(pipeServer);
            var writer = new StreamWriter(pipeServer) { AutoFlush = true };

            while (true)
            {
                string? message = await reader.ReadLineAsync();
                if (message != null)
                    Console.WriteLine($"Message from client: {message}");

                string? response = Console.ReadLine();
                if (response != null)
                    await writer.WriteLineAsync(response);
            }
        }
    }
}
