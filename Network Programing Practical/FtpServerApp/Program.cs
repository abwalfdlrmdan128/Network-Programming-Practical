using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FtpServerApp
{
    class Program
    {
        private const int ControlPort = 2121;
        private static string RootDirectory = Path.Combine(AppContext.BaseDirectory, "FtpRoot");

        static async Task Main(string[] args)
        {
            Directory.CreateDirectory(RootDirectory);
            TcpListener listener = new TcpListener(IPAddress.Any, ControlPort);
            listener.Start();

            Console.WriteLine($">> FTP Server started on port {ControlPort}");
            Console.WriteLine($">> Root folder: {RootDirectory}");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(client));
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            string remoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            Console.WriteLine($">> Client connected: {remoteEndPoint}");

            using (client)
            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                await writer.WriteLineAsync("220 Simple C# FTP Server Ready");

                bool isLoggedIn = false;
                string currentUser = "";
                string currentRelativeDir = "/";

                while (client.Connected)
                {
                    string? line = await reader.ReadLineAsync();
                    if (line == null) break;

                    Console.WriteLine($"[{remoteEndPoint}] CMD: {line}");
                    string[] parts = line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    string command = parts.Length > 0 ? parts[0].ToUpperInvariant() : "";
                    string argument = parts.Length > 1 ? parts[1].Trim() : "";

                    switch (command)
                    {
                        case "USER":
                            currentUser = argument;
                            await writer.WriteLineAsync("331 Username OK, need password");
                            break;

                        case "PASS":
                            if (!string.IsNullOrEmpty(currentUser) && argument == "1234")
                            {
                                isLoggedIn = true;
                                await writer.WriteLineAsync($"230 User {currentUser} logged in");
                            }
                            else
                            {
                                await writer.WriteLineAsync("530 Invalid username or password");
                            }
                            break;

                        case "PWD":
                            if (!isLoggedIn) { await writer.WriteLineAsync("530 Not logged in"); break; }
                            await writer.WriteLineAsync($"257 \"{currentRelativeDir}\" is current directory");
                            break;

                        case "LIST":
                            if (!isLoggedIn) { await writer.WriteLineAsync("530 Not logged in"); break; }
                            await SendDirectoryListingAsync(writer, currentRelativeDir);
                            break;

                        case "RETR":
                            if (!isLoggedIn) { await writer.WriteLineAsync("530 Not logged in"); break; }
                            await SendFileToClientAsync(writer, currentRelativeDir, argument);
                            break;

                        case "STOR":
                            if (!isLoggedIn) { await writer.WriteLineAsync("530 Not logged in"); break; }
                            await ReceiveFileFromClientAsync(writer, currentRelativeDir, argument);
                            break;

                        case "QUIT":
                            await writer.WriteLineAsync("221 Goodbye");
                            return;

                        default:
                            await writer.WriteLineAsync("502 Command not implemented");
                            break;
                    }
                }
            }

            Console.WriteLine($">> Client disconnected: {remoteEndPoint}");
        }

        private static string ResolveSafePath(string relativeDir, string fileName = "")
        {
            string rel = relativeDir.TrimStart('/', '\\');
            string combined = string.IsNullOrEmpty(fileName)
                ? Path.Combine(RootDirectory, rel)
                : Path.Combine(RootDirectory, rel, fileName);

            string fullBase = Path.GetFullPath(RootDirectory);
            string fullTarget = Path.GetFullPath(combined);

            if (!fullTarget.StartsWith(fullBase, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Path traversal blocked");

            return fullTarget;
        }

        private static async Task SendDirectoryListingAsync(StreamWriter writer, string relativeDir)
        {
            string targetDir = ResolveSafePath(relativeDir);
            TcpListener dataListener = new TcpListener(IPAddress.Loopback, 0);
            dataListener.Start();
            int dataPort = ((IPEndPoint)dataListener.LocalEndpoint).Port;

            await writer.WriteLineAsync($"150 Opening data connection on port {dataPort}");

            using (TcpClient dataClient = await dataListener.AcceptTcpClientAsync())
            using (NetworkStream dataStream = dataClient.GetStream())
            using (StreamWriter dataWriter = new StreamWriter(dataStream, Encoding.UTF8) { AutoFlush = true })
            {
                foreach (string dir in Directory.GetDirectories(targetDir))
                    await dataWriter.WriteLineAsync($"<DIR>  {Path.GetFileName(dir)}");

                foreach (string file in Directory.GetFiles(targetDir))
                {
                    FileInfo fi = new FileInfo(file);
                    await dataWriter.WriteLineAsync($"{fi.Length,10} bytes  {fi.Name}");
                }
            }

            dataListener.Stop();
            await writer.WriteLineAsync("226 Directory send OK");
        }

        private static async Task SendFileToClientAsync(StreamWriter writer, string relativeDir, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                await writer.WriteLineAsync("550 File name required");
                return;
            }

            string filePath;
            try { filePath = ResolveSafePath(relativeDir, fileName); }
            catch { await writer.WriteLineAsync("550 Access denied"); return; }

            if (!File.Exists(filePath))
            {
                await writer.WriteLineAsync("550 File not found");
                return;
            }

            TcpListener dataListener = new TcpListener(IPAddress.Loopback, 0);
            dataListener.Start();
            int dataPort = ((IPEndPoint)dataListener.LocalEndpoint).Port;

            await writer.WriteLineAsync($"150 Opening data connection on port {dataPort}");

            using (TcpClient dataClient = await dataListener.AcceptTcpClientAsync())
            using (NetworkStream dataStream = dataClient.GetStream())
            using (FileStream fs = File.OpenRead(filePath))
            {
                await fs.CopyToAsync(dataStream);
            }

            dataListener.Stop();
            await writer.WriteLineAsync("226 Transfer complete");
        }

        private static async Task ReceiveFileFromClientAsync(StreamWriter writer, string relativeDir, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                await writer.WriteLineAsync("550 File name required");
                return;
            }

            string filePath;
            try { filePath = ResolveSafePath(relativeDir, fileName); }
            catch { await writer.WriteLineAsync("550 Access denied"); return; }

            TcpListener dataListener = new TcpListener(IPAddress.Loopback, 0);
            dataListener.Start();
            int dataPort = ((IPEndPoint)dataListener.LocalEndpoint).Port;

            await writer.WriteLineAsync($"150 Ready to receive on port {dataPort}");

            using (TcpClient dataClient = await dataListener.AcceptTcpClientAsync())
            using (NetworkStream dataStream = dataClient.GetStream())
            using (FileStream fs = File.Create(filePath))
            {
                await dataStream.CopyToAsync(fs);
            }

            dataListener.Stop();
            await writer.WriteLineAsync("226 File uploaded successfully");
        }
    }
}