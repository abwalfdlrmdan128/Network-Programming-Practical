using System;
using System.IO;
using System.Net;
using System.Text;

namespace HTTPServer
{
    class Program
    {
        static void Main(string[] args)
        {
            HttpListener server = new HttpListener();

            server.Prefixes.Add("http://127.0.0.1:5000/");
            server.Prefixes.Add("http://localhost:5000/");

            try
            {
                server.Start();
                Console.WriteLine(">> Server Started... Waiting for web requests");

                while (true)
                {
                    HttpListenerContext context = server.GetContext();
                    HttpListenerResponse response = context.Response;
                    string clientEndPoint = context.Request?.RemoteEndPoint != null ? context.Request.RemoteEndPoint.ToString() : "Unknown Client";
                    string requestedPath = context.Request.Url != null ? context.Request.Url.LocalPath : "/";

                    Console.WriteLine($">> Client connected: {clientEndPoint} | Requested: {requestedPath}");

                    try
                    {
                        string relativePath = requestedPath.TrimStart('/', '\\');
                        if (string.IsNullOrEmpty(relativePath))
                        {
                            relativePath = "index.html";
                        }

                        string baseDir = Path.GetFullPath(Directory.GetCurrentDirectory());
                        string page = Path.GetFullPath(Path.Combine(baseDir, relativePath));

                        // منع الخروج خارج مجلد التشغيل عبر مسارات مثل ../
                        if (!page.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase))
                        {
                            response.StatusCode = (int)HttpStatusCode.Forbidden;
                            byte[] forbiddenBytes = Encoding.UTF8.GetBytes("403 Forbidden");
                            response.ContentLength64 = forbiddenBytes.Length;
                            response.OutputStream.Write(forbiddenBytes, 0, forbiddenBytes.Length);
                            Console.WriteLine($">> Returned [403 Forbidden] to {clientEndPoint} for {relativePath}");
                            continue;
                        }

                        if (!File.Exists(page))
                        {
                            response.StatusCode = (int)HttpStatusCode.NotFound;
                            byte[] notFoundBytes = Encoding.UTF8.GetBytes("404 Not Found");
                            response.ContentLength64 = notFoundBytes.Length;
                            response.OutputStream.Write(notFoundBytes, 0, notFoundBytes.Length);
                            Console.WriteLine($">> Returned [404 Not Found] to {clientEndPoint} for {relativePath}");
                            continue;
                        }

                        string reply;
                        using (TextReader reader = new StreamReader(page, Encoding.UTF8))
                        {
                            reply = reader.ReadToEnd();
                        }

                        byte[] buffer = Encoding.UTF8.GetBytes(reply);
                        response.StatusCode = (int)HttpStatusCode.OK;
                        response.ContentLength64 = buffer.Length;
                        response.ContentType = GetContentType(page);
                        response.OutputStream.Write(buffer, 0, buffer.Length);

                        Console.WriteLine($">> Returned page [{relativePath}] (200 OK) to {clientEndPoint}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($">> Error handling client {clientEndPoint}: " + ex.Message);
                        try
                        {
                            response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            byte[] errBytes = Encoding.UTF8.GetBytes("500 Internal Server Error");
                            response.ContentLength64 = errBytes.Length;
                            response.OutputStream.Write(errBytes, 0, errBytes.Length);
                            Console.WriteLine($">> Returned [500 Internal Server Error] to {clientEndPoint}");
                        }
                        catch
                        {
                            // تجاهل خطأ الإرسال إذا كان الاتصال قد أُغلق بالفعل
                        }
                    }
                    finally
                    {
                        response.Close();
                    }
                }
            }
            catch (HttpListenerException ex)
            {
                Console.WriteLine(">> Listener Error (try running Visual Studio as Administrator): " + ex.Message);
            }
            finally
            {
                if (server.IsListening)
                {
                    server.Stop();
                }
                server.Close();
            }
        }

        static string GetContentType(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            switch (ext)
            {
                case ".html":
                case ".htm":
                    return "text/html; charset=utf-8";
                case ".css":
                    return "text/css; charset=utf-8";
                case ".js":
                    return "application/javascript; charset=utf-8";
                case ".json":
                    return "application/json; charset=utf-8";
                case ".png":
                    return "image/png";
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                default:
                    return "application/octet-stream";
            }
        }
    }
}