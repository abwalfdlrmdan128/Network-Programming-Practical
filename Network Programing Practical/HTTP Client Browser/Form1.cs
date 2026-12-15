using System;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace HTTP_Client_Browser
{
    public partial class Form1 : Form
    {
        private WebBrowser webBrowser1;

        public Form1()
        {
            InitializeComponent();
            InitBrowserControl();
            webBrowser1.ScriptErrorsSuppressed = true;
        }

        private void InitBrowserControl()
        {
            webBrowser1 = new WebBrowser
            {
                Name = "webBrowser1",
                Location = new System.Drawing.Point(430, 200),
                Size = new System.Drawing.Size(420, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(webBrowser1);
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            string url = txtURL.Text;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

            // Defined Properties for the Web Request
            request.Method = "GET";
            request.MediaType = "HTTP / 1.1";
            request.ContentType = "text / html";

            // send web request and receive a web response
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            // Convert data from the Web Response to a string
            Stream responseStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(responseStream, Encoding.UTF8);
            string responseString = reader.ReadToEnd();

            //print on form text box and navigate the browser to the url
            txtSource.Text = responseString;
            webBrowser1.Navigate(url);
            reader.Close();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}