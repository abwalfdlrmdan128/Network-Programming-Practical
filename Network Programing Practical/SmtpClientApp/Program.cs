using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SmtpClientApp
{
    class Program
    {
        private const string ServerHost = "127.0.0.1";
        private const int SmtpPort = 2525;

        static async Task Main(string[] args)
        {
            using (TcpClient client = new TcpClient())
            {
                await client.ConnectAsync(ServerHost, SmtpPort);
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    // 1. Server greeting
                    Console.WriteLine(await reader.ReadLineAsync());

                    // 2. EHLO
                    await writer.WriteLineAsync("EHLO client.local");
                    Console.WriteLine(await reader.ReadLineAsync());

                    // 3. Collect email details
                    Console.Write("From (e.g. fadel@example.com): ");
                    string from = (Console.ReadLine() ?? "fadel@example.com").Trim();

                    Console.Write("To (e.g. student@example.com): ");
                    string to = (Console.ReadLine() ?? "student@example.com").Trim();

                    Console.Write("Subject: ");
                    string subject = Console.ReadLine() ?? "Test Subject";

                    Console.WriteLine("Body (type a single '.' on a new line to finish):");
                    var bodyLines = new System.Collections.Generic.List<string>();
                    while (true)
                    {
                        string? bodyLine = Console.ReadLine();
                        if (bodyLine == null || bodyLine == ".") break;
                        bodyLines.Add(bodyLine);
                    }

                    // 4. MAIL FROM
                    await writer.WriteLineAsync($"MAIL FROM:<{from}>");
                    Console.WriteLine(await reader.ReadLineAsync());

                    // 5. RCPT TO
                    await writer.WriteLineAsync($"RCPT TO:<{to}>");
                    Console.WriteLine(await reader.ReadLineAsync());

                    // 6. DATA
                    await writer.WriteLineAsync("DATA");
                    string dataResp = await reader.ReadLineAsync() ?? "";
                    Console.WriteLine(dataResp);

                    if (dataResp.StartsWith("354"))
                    {
                        await writer.WriteLineAsync($"From: <{from}>");
                        await writer.WriteLineAsync($"To: <{to}>");
                        await writer.WriteLineAsync($"Subject: {subject}");
                        await writer.WriteLineAsync("");

                        foreach (string line in bodyLines)
                        {
                            // Dot-stuffing per RFC 5321
                            if (line.StartsWith("."))
                                await writer.WriteLineAsync("." + line);
                            else
                                await writer.WriteLineAsync(line);
                        }

                        await writer.WriteLineAsync(".");
                        Console.WriteLine(await reader.ReadLineAsync());
                    }

                    // 7. QUIT
                    await writer.WriteLineAsync("QUIT");
                    Console.WriteLine(await reader.ReadLineAsync());
                }
            }
        }
    }
}