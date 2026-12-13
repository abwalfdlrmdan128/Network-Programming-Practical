using System.Net.Sockets;
using System.Text;

namespace UDP_Client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {

            // Create a udp socket
            UdpClient client = new UdpClient();

            // Connect to the server (localhost on port 8080)
            client.Connect("127.0.0.1", 8080);

            // Convert text message to byte array to be transfered
            byte[] buffer = Encoding.ASCII.GetBytes(txtMsg.Text);

            // send
            client.Send(buffer, buffer.Length);

            // close the socket
            client.Close();
        }
    }
}
