using FileWatcher.Classes.FileSystem;
using FileWatcher.Classes.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace FileWatcher.Classes.CORE.FW_Network
{
    public sealed class SendData
    {
        private static Logger log = new Logger();
        

       /*public static void SendDataOverNetwork (string server, string data)
        {
            //Firstly we have to make sure that server is set...
            if (string.IsNullOrEmpty(server))
            {
                DateTime executionTime = DateTime.Now;
                log._wLogger(executionTime + " - Can´t reach the server under: " + server);
            }
            else
            {
                //Verify if the server is reachable
                Ping ping = new Ping();
                PingReply reply = ping.Send(server);

                if (reply.Status == IPStatus.Success)
                {
                    //Then we can send the udp package.
                    UdpClient client = new UdpClient();
                    try
                    {
                        client.Connect(server, 5000);
                        

                        //Firstly we will send some filewatcher data
                        //this include the current version and buildnumber
                        string fileWatcherInformation = Assembly.GetExecutingAssembly().GetName().Version.ToString();
                        string sendingAgent = "FileWatcher (" + fileWatcherInformation + ")";
                        string versionMessage = "This is " + sendingAgent + "prepare to recieve some DataPackages";

                        Byte[] sendFileWatcherInfo = Encoding.ASCII.GetBytes(versionMessage);
                        client.Send(sendFileWatcherInfo, sendFileWatcherInfo.Length);

                        //Now we can send the messages that we would send...
                        Byte[] fileInformations = Encoding.ASCII.GetBytes(data);
                        client.Send(fileInformations, fileInformations.Length);

                    }
                    catch (Exception ex)
                    {
                        log._eLogger(ex);
                    }
                }
                else
                {
                    DateTime executionTime = DateTime.Now;
                    log._wLogger(executionTime + " - Can´t reach the server under: " + server);
                }
            }          
        }*/

        private static readonly Lazy<SendData> _instance = new Lazy<SendData>(() => new SendData(), isThreadSafe: true);

        public static SendData instance => _instance.Value;

        private UdpClient _udpClient;
        private IPEndPoint _endPoint;

        private SendData()
        {
            _udpClient = new UdpClient();
            IPAddress ip = IPAddress.Parse("192.168.0.47");
            _endPoint = new IPEndPoint(ip, 5000);
        }

        public async Task SendAsync(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await _udpClient.SendAsync(data, data.Length, _endPoint);
        }

        public void Dispose()
        {
            _udpClient?.Dispose();
        }

    }
}
