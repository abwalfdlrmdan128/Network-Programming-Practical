using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FtpClientApp
{
    class Program
    {
        private const string ServerHost = "127.0.0.1";
        private const int ControlPort = 2121;

        static async Task Main(string[] args)
        {
            string downloadsDir = Path.Combine(AppContext.BaseDirectory, "Downloads");
            Directory.CreateDirectory(downloadsDir);

            using (TcpClient client = new TcpClient())
            {
                await client.ConnectAsync(ServerHost, ControlPort);
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    Console.WriteLine(await reader.ReadLineAsync());

                    Console.Write("Username: ");
                    string user = Console.ReadLine() ?? "admin";
                    await writer.WriteLineAsync($"USER {user}");
                    Console.WriteLine(await reader.ReadLineAsync());

                    Console.Write("Password: ");
                    string pass = Console.ReadLine() ?? "1234";
                    await writer.WriteLineAsync($"PASS {pass}");
                    string loginResp = await reader.ReadLineAsync() ?? "";
                    Console.WriteLine(loginResp);

                    if (!loginResp.StartsWith("230")) return;

                    Console.WriteLine("\nCommands: pwd | ls | get <file> | put <local_path> | quit");

                    while (true)
                    {
                        Console.Write("ftp> ");
                        string input = (Console.ReadLine() ?? "").Trim();
                        if (string.IsNullOrEmpty(input)) continue;

                        string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                        string cmd = parts[0].ToLowerInvariant();
                        string arg = parts.Length > 1 ? parts[1].Trim() : "";

                        if (cmd == "pwd")
                        {
                            await writer.WriteLineAsync("PWD");
                            Console.WriteLine(await reader.ReadLineAsync());
                        }
                        else if (cmd == "ls")
                        {
                            await writer.WriteLineAsync("LIST");
                            string resp150 = await reader.ReadLineAsync() ?? "";
                            Console.WriteLine(resp150);

                            int? dataPort = ExtractPort(resp150);
                            if (dataPort.HasValue)
                            {
                                using (TcpClient dataClient = new TcpClient())
                                {
                                    await dataClient.ConnectAsync(ServerHost, dataPort.Value);
                                    using (StreamReader dataReader = new StreamReader(dataClient.GetStream(), Encoding.UTF8))
                                    {
                                        string listing = await dataReader.ReadToEndAsync();
                                        Console.WriteLine(listing);
                                    }
                                }
                                Console.WriteLine(await reader.ReadLineAsync());
                            }
                        }
                        else if (cmd == "get")
                        {
                            if (string.IsNullOrEmpty(arg)) { Console.WriteLine("Usage: get <filename>"); continue; }

                            await writer.WriteLineAsync($"RETR {arg}");
                            string resp150 = await reader.ReadLineAsync() ?? "";
                            Console.WriteLine(resp150);

                            int? dataPort = ExtractPort(resp150);
                            if (dataPort.HasValue)
                            {
                                string savePath = Path.Combine(downloadsDir, Path.GetFileName(arg));
                                using (TcpClient dataClient = new TcpClient())
                                {
                                    await dataClient.ConnectAsync(ServerHost, dataPort.Value);
                                    using (NetworkStream dataStream = dataClient.GetStream())
                                    using (FileStream fs = File.Create(savePath))
                                    {
                                        await dataStream.CopyToAsync(fs);
                                    }
                                }
                                Console.WriteLine($"Saved to: {savePath}");
                                Console.WriteLine(await reader.ReadLineAsync());
                            }
                        }
                        else if (cmd == "put")
                        {
                            if (string.IsNullOrEmpty(arg) || !File.Exists(arg))
                            {
                                Console.WriteLine("Local file not found. Usage: put <local_path>");
                                continue;
                            }

                            string remoteFileName = Path.GetFileName(arg);
                            await writer.WriteLineAsync($"STOR {remoteFileName}");
                            string resp150 = await reader.ReadLineAsync() ?? "";
                            Console.WriteLine(resp150);

                            int? dataPort = ExtractPort(resp150);
                            if (dataPort.HasValue)
                            {
                                using (TcpClient dataClient = new TcpClient())
                                {
                                    await dataClient.ConnectAsync(ServerHost, dataPort.Value);
                                    using (NetworkStream dataStream = dataClient.GetStream())
                                    using (FileStream fs = File.OpenRead(arg))
                                    {
                                        await fs.CopyToAsync(dataStream);
                                    }
                                }
                                Console.WriteLine(await reader.ReadLineAsync());
                            }
                        }
                        else if (cmd == "quit")
                        {
                            await writer.WriteLineAsync("QUIT");
                            Console.WriteLine(await reader.ReadLineAsync());
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Unknown command. Use: pwd | ls | get <file> | put <local_path> | quit");
                        }
                    }
                }
            }
        }

        private static int? ExtractPort(string responseLine)
        {
            const string marker = "port ";
            int idx = responseLine.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx == -1) return null;

            string portPart = responseLine[(idx + marker.Length)..].Trim();
            return int.TryParse(portPart, out int port) ? port : null;
        }
    }
}