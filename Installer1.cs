using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace Database_Backup_Service
{
    [RunInstaller(true)]
    public partial class Installer1 : System.Configuration.Install.Installer
    {
        ServiceProcessInstaller serviceProcessInstaller;
        ServiceInstaller serviceInstaller1;
        public Installer1()
        {
            InitializeComponent();


            serviceProcessInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem
            };

            serviceInstaller1 = new ServiceInstaller
            {
                ServiceName = "Service1",
                DisplayName = "BackUp Service",
                StartType = ServiceStartMode.Automatic,
                ServicesDependedOn = new string[]
                {
                    "MSSQL_SERVER","RpcSs","EventLog"
                }
            };

            Installers.Add(serviceProcessInstaller);
            Installers.Add(serviceInstaller1);



        }
    }
}
