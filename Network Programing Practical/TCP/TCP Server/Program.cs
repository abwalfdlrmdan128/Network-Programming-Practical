using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class Program
    { 

        const int port = 8000;
        const string ip = "127.0.0.1";


        static void Main(string[] args)
        {


         IPAddress ipAddress = IPAddress.Parse(ip);

         TcpListener listener = new TcpListener(ipAddress, port);

         listener.Start();
         Console.WriteLine("Server started and listening on " + ip + ":" + port);
         TcpClient client = listener.AcceptTcpClient();
         Console.WriteLine("Client connected.");

            while (true)
            {

                try
                {
                    NetworkStream stream=client.GetStream();
                    byte[] buffer = new byte[client.ReceiveBufferSize];
                    int bytesRread=stream.Read(buffer, 0, buffer.Length);
                    string data=Encoding.ASCII.GetString(buffer,0,bytesRread);
                    Console.WriteLine("data recieved: "+data);
                    Console.WriteLine(">> sending back: "+data);
                    stream.Write(buffer, 0, bytesRread);
                }
                catch(Exception ex) {

                    Console.WriteLine("Error: " + ex.Message);
                }
            }


        client.close();
        listener.Stop();
        console.WriteLine("Server stopped.");
        }


    }
}
