using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HTTP_TCPServer
{
    class Program
    {
        const int PORT_NO = 5000;
        const string SERVER_IP = "127.0.0.1";

        static void Main(string[] args)
        {
            IPAddress localAddress = IPAddress.Parse(SERVER_IP);
            TcpListener listener = new TcpListener(localAddress, PORT_NO);

            listener.Start();
            Console.WriteLine($">> Server started at {SERVER_IP}:{PORT_NO}...");

            while (true)
            {
                try
                {
                    // waits for a client connection
                    TcpClient client = listener.AcceptTcpClient();
                    Console.WriteLine(">> Client connected");

                    // Run the client handler code on a separate Task
                    Task.Run(() => HandleClient(client));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(">> Error: " + ex.Message);
                }
            }
        }

        static void HandleClient(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    // Prepare HTTP response
                    string body = "<html>\r\n  <head><title>Main Page</title><h1>hello world</h1></head>\r\n  <style>\r\n    *{\r\n      background-color: #f4f4f4;\r\n    }\r\n  </style>\r\n</html>";
                    string httpResponse =
                        "HTTP/1.1 200 OK\r\n" +
                        "Content-Type: text/html\r\n" +
                        $"Content-Length: {body.Length}\r\n" +
                        "Connection: close\r\n" +
                        "\r\n" +
                        body;

                    byte[] buffer = Encoding.ASCII.GetBytes(httpResponse);

                    // Send the response
                    stream.Write(buffer, 0, buffer.Length);
                    Console.WriteLine(">> Response sent to client");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(">> Client error: " + ex.Message);
            }
            finally
            {
                client.Close();
            }
        }
    }
}