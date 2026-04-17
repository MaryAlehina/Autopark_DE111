using Autopark_DE.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Autopark_DE
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static DE_AutoparkEntities3 context = new DE_AutoparkEntities3();
        public static SistemUser CurrentUser { get; set; }
    }
}
