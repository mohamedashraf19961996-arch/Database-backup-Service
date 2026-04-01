using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Data.SqlClient;
namespace Database_Backup_Service
{
    public partial class Service1 : ServiceBase
    {
        public Service1()
        {
            InitializeComponent();

            BackUpLogDirectory = ConfigurationManager.AppSettings["LogFolder"];
            BackUpDirectory = ConfigurationManager.AppSettings["BakeUpFolder"];
            ConnectingString = ConfigurationManager.AppSettings["ConnectingString"];
           if(! int.TryParse( ConfigurationManager.AppSettings["BakeUpIntervalInMinutes"],out int value))
            {
                value = 0;
            }
            BackUpIntervalInMinutes = value;

            if (string.IsNullOrEmpty(BackUpDirectory))
            {
                BackUpDirectory = "C:\\Users\\MO\\Service Log\\BakeupFolder";
                throw new ConfigurationErrorsException("Error,BackupDirectory In Config file is not found");
            }

            if (string.IsNullOrEmpty(BackUpLogDirectory))
            {
                BackUpLogDirectory = "C:\\Users\\MO\\Service Log";
                throw new ConfigurationErrorsException("Error,BakeUpLogDirectory In Config file is not found");
            }

            if (string.IsNullOrEmpty(ConnectingString))
            {
                ConnectingString = "Server=.;Database=Employees;User=sa;Password=123456";
                throw new ConfigurationErrorsException("Error,ConnectingString In Config file is not found");
          
            }

            if(BackUpIntervalInMinutes<=0)
            {
                BackUpIntervalInMinutes = 5;
                throw new ConfigurationErrorsException("Error,BackUpIntervalInMinutes In Config file is not found");
            }

            if(!Directory.Exists(BackUpDirectory))
            {
                Directory.CreateDirectory(BackUpDirectory);
            }

            if (!Directory.Exists(BackUpLogDirectory))
            {
                Directory.CreateDirectory(BackUpLogDirectory);
            }

            BackUpLogPath = Path.Combine(BackUpLogDirectory, "BakeUpLogPath.txt");
            


        }



        string BackUpLogDirectory;
        string BackUpDirectory;
        string BackUpLogPath;
        string BackUpPath;
        string ConnectingString;
        int BackUpIntervalInMinutes;
        bool IsRunning = false;
        Timer timer;
        private static readonly object _Lock=new object();
        private void LogService(string Message)
        {
            string LogMessage = $"{DateTime.Now:yyyy-MM-dd hh-mm-ss} {Message}\n\n";

            
                lock(_Lock)
                { 
                    File.AppendAllText(BackUpLogPath, LogMessage);

                }
            
                if(Environment.UserInteractive)
            {
                Console.WriteLine(LogMessage);
            }




        }

        private  void CallDataBase()
        {
           
            try
            {
                BackUpPath = Path.Combine(BackUpDirectory, $"backup_{DateTime.Now:yyy-MM-dd hh-mm-ss}.bak");

                using (SqlConnection connection = new SqlConnection(ConnectingString))
                {
                    string Query = $"BackUp database [{connection.Database}] to disk = '{BackUpPath}' with INIT";
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(Query, connection))
                    {
                        command.ExecuteNonQuery();

                    }



                    LogService($"Database BackUp Succefully {BackUpPath}");


                }
            }
            catch (Exception ex)
            {
                LogService(ex.Message);
                


            }

        }
        private  void  DoWork(object state)
        {
            if (IsRunning) return;

            IsRunning = true;

            try
            {
                LogService("Start Backup ....");
                
                CallDataBase();

            }
            finally
            {
                IsRunning= false;
            }



        }


        protected override void OnStart(string[] args)
        {
            LogService("Service Started....");
            timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(BackUpIntervalInMinutes));
        
            

        }

        protected override void OnStop()
        {
            timer?.Dispose();
            LogService("Service Stooped");
        }


        public void StartInConsole()
        {
            Console.WriteLine("Start Tracing ....");
            OnStart(null);
            Console.WriteLine("Waiting Dont Press any key...");
            Console.ReadLine();
            OnStop();
            Console.ReadKey();







        }


    }
}
