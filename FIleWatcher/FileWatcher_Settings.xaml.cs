using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;

using FileWatcher.Classes.Logging;
using System.Text.RegularExpressions;

namespace FileWatcher
{
    /// <summary>
    /// Interaktionslogik für FileWatcher_Settings.xaml
    /// </summary>
    public partial class FileWatcher_Settings : Window
    {
        private Logger logger = new Logger();
        public FileWatcher_Settings()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (rdb_SendData.IsChecked == true)
            {
                //Get the server from the textbox:
                string server = txt_server.Text;

                //check if the server ip is int
                try
                {
                    string ipPattern = @"\b(?:(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\.){3}(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\b";
                    bool isIp = Regex.IsMatch(server, ipPattern);

                    if (isIp)
                    {
                        //save the ip address into a settings file

                    }
                    else
                    {
                        logger._wLogger("Parsing for ip failed, given ip do not match pattern.");
                        lbl_help.Content = "Couldn´t parse ip, please make sure to enter the ip as: xxx.xxx.xxx.xxx and try it again!";
                    }
                }
                catch (Exception ex)
                {
                    logger.ExLogger(ex);
                    lbl_help.Content = "Couldn´t parse ip, please make sure to enter the ip as: xxx.xxx.xxx.xxx and try it again!";
                }
                
            }
            else
            {
                string databaseserver = txt_database.Text;
                string username = txt_username.Text;
                string password = txt_password.Text;
                string database = txt_database.Text;

                //Check if all fields are filled
                if (databaseserver == "" || username == "" || password == "" || database == "")
                {
                    MessageBox.Show("Please fill in all fields");
                }
                else
                {
                    //Save the settings

                }

                if (rdb_SendData.IsChecked == true)
                {
                    if (File.Exists(Classes.Statics.appdata + @"\FileWatcher\settings.settings"))
                    {
                        logger._wLogger("Settings entry for sendData already exists, skipping...");
                    }
                    else
                    {
                        StreamWriter sendData = new StreamWriter(Classes.Statics.appdata + @"\FileWatcher\settings.settings");
                        sendData.WriteLine("SendData=true");
                        sendData.Flush();
                        sendData.Close();
                    }

                }
            }
            
        }

        private static void EncryptPassword(string password)
        {
            //Encrypt the password

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string helpMessage = "For DataSend please enter the ServerIP address into the Server textbox!";
            lbl_help.Content = helpMessage;
        }
    }
}
