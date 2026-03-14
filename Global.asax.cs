using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using log4net;
using log4net.Appender;
using log4net.Layout;
using log4net.Config;

namespace MaterialManagementAuth
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            
            try
            {
                var fileAppender = new FileAppender();
                fileAppender.Name = "FileAppender";
                fileAppender.File = @"C:\Logs\MyComfort.log";
                fileAppender.AppendToFile = true;

                var layout = new PatternLayout();
                layout.ConversionPattern = "%d [%t] %-5p %c - %m%n";
                layout.ActivateOptions();

                fileAppender.Layout = layout;
                fileAppender.ActivateOptions();

                BasicConfigurator.Configure(fileAppender);

                var log = LogManager.GetLogger(typeof(MvcApplication));
                log.Info("=== ПРИЛОЖЕНИЕ ЗАПУЩЕНО (программная настройка) ===");
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(@"C:\Logs\error_log.txt",
                    "Ошибка log4net: " + ex.ToString() + Environment.NewLine);
            }
        }
    }
}