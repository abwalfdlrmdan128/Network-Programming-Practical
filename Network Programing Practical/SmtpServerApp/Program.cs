using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SmtpServerApp
{
    class Program
    {
        private const int SmtpPort = 2525;
        private static readonly string MailDropDirectory = Path.Combine(AppContext.BaseDirectory, "MailDrop");

        static async Task Main(string[] args)
        {
            Directory.CreateDirectory(MailDropDirectory);
            TcpListener listener = new TcpListener(IPAddress.Any, SmtpPort);
            listener.Start();

            Console.WriteLine($">> SMTP Server listening on port {SmtpPort}");
            Console.WriteLine($">> Mail drop folder: {MailDropDirectory}");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(client));
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            string remoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            Console.WriteLine($">> Connection from {remoteEndPoint}");

            using (client)
            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                await writer.WriteLineAsync("220 localhost Simple C# SMTP Server Ready");

                string? mailFrom = null;
                List<string> rcptTo = new List<string>();
                bool inDataMode = false;
                StringBuilder messageBuilder = new StringBuilder();

                while (client.Connected)
                {
                    string? line = await reader.ReadLineAsync();
                    if (line == null) break;

                    if (inDataMode)
                    {
                        if (line == ".")
                        {
                            inDataMode = false;
                            string savedPath = SaveMessage(mailFrom, rcptTo, messageBuilder.ToString());
                            Console.WriteLine($"[{remoteEndPoint}] Saved email -> {savedPath}");
                            await writer.WriteLineAsync("250 2.0.0 OK: Message queued for delivery");

                            mailFrom = null;
                            rcptTo.Clear();
                            messageBuilder.Clear();
                        }
                        else
                        {
                            // Dot-stuffing unescape: ".." at start of line represents "."
                            if (line.StartsWith(".."))
                                line = line[1..];

                            messageBuilder.AppendLine(line);
                        }
                        continue;
                    }

                    Console.WriteLine($"[{remoteEndPoint}] CMD: {line}");
                    string[] parts = line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    string cmd = parts.Length > 0 ? parts[0].ToUpperInvariant() : "";
                    string arg = parts.Length > 1 ? parts[1].Trim() : "";

                    switch (cmd)
                    {
                        case "HELO":
                        case "EHLO":
                            if (string.IsNullOrWhiteSpace(arg))
                            {
                                await writer.WriteLineAsync("501 Syntax error in parameters or arguments");
                            }
                            else
                            {
                                await writer.WriteLineAsync($"250 Hello {arg}, pleased to meet you");
                            }
                            break;

                        case "MAIL":
                            if (!arg.StartsWith("FROM:", StringComparison.OrdinalIgnoreCase))
                            {
                                await writer.WriteLineAsync("501 Syntax error: expected MAIL FROM:<address>");
                                break;
                            }
                            mailFrom = arg[5..].Trim();
                            rcptTo.Clear();
                            messageBuilder.Clear();
                            await writer.WriteLineAsync($"250 2.1.0 Sender {mailFrom} OK");
                            break;

                        case "RCPT":
                            if (mailFrom == null)
                            {
                                await writer.WriteLineAsync("503 5.5.1 Bad sequence of commands: send MAIL FROM first");
                                break;
                            }
                            if (!arg.StartsWith("TO:", StringComparison.OrdinalIgnoreCase))
                            {
                                await writer.WriteLineAsync("501 Syntax error: expected RCPT TO:<address>");
                                break;
                            }
                            string recipient = arg[3..].Trim();
                            rcptTo.Add(recipient);
                            await writer.WriteLineAsync($"250 2.1.5 Recipient {recipient} OK");
                            break;

                        case "DATA":
                            if (mailFrom == null || rcptTo.Count == 0)
                            {
                                await writer.WriteLineAsync("503 5.5.1 Bad sequence of commands: MAIL FROM and RCPT TO required");
                                break;
                            }
                            inDataMode = true;
                            messageBuilder.Clear();
                            await writer.WriteLineAsync("354 Start mail input; end with <CRLF>.<CRLF>");
                            break;

                        case "RSET":
                            mailFrom = null;
                            rcptTo.Clear();
                            messageBuilder.Clear();
                            inDataMode = false;
                            await writer.WriteLineAsync("250 2.0.0 Reset OK");
                            break;

                        case "NOOP":
                            await writer.WriteLineAsync("250 2.0.0 OK");
                            break;

                        case "QUIT":
                            await writer.WriteLineAsync("221 2.0.0 Bye");
                            return;

                        default:
                            await writer.WriteLineAsync("502 5.5.1 Command not implemented");
                            break;
                    }
                }
            }

            Console.WriteLine($">> Disconnected: {remoteEndPoint}");
        }

        private static string SaveMessage(string? from, List<string> toList, string body)
        {
            string fileName = $"msg_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..6]}.eml";
            string fullPath = Path.Combine(MailDropDirectory, fileName);

            var content = new StringBuilder();
            content.AppendLine($"X-Envelope-From: {from ?? ""}");
            content.AppendLine($"X-Envelope-To: {string.Join(", ", toList)}");
            content.AppendLine($"Date: {DateTimeOffset.Now:R}");
            content.AppendLine(body.TrimEnd('\r', '\n'));

            File.WriteAllText(fullPath, content.ToString(), Encoding.UTF8);
            return fullPath;
        }
    }
}