using System.Net.Sockets;

namespace TCP_Client_Server
{
    public partial class Form1 : Form
    {
        // frist step create a TCP client and server application in C# using .NET 9.0
        TcpClient tcpclientsocket = new TcpClient("127.0.0.1", 8000);

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void Send_Click(object sender, EventArgs e)
        {
            // second step creare a network stream to send and receive data 
            NetworkStream stream = tcpclientsocket.GetStream();

            byte[] data = System.Text.Encoding.ASCII.GetBytes(textBox1.Text);

            stream.Write(data, 0, data.Length);

             byte[] receivedData = new byte[tcpclientsocket.ReceiveBufferSize];

             int bytesRead = stream.Read(receivedData, 0, tcpclientsocket.ReceiveBufferSize);

            string receivedMessage = System.Text.Encoding.ASCII.GetString(receivedData, 0, bytesRead);

            textBox2.Text =Environment.NewLine +">> "+ receivedMessage;

            textBox1.Clear();

        }

        private void Form1_Leave(object sender, EventArgs e)
        {
            tcpclientsocket.Close();
        }
    }
}
