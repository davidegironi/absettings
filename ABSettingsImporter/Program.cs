#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Settings.Model;
using NDesk.Options;
using System;
using System.Configuration;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;

namespace AB.Settings.Importer
{
    class Program
    {
        static void Main(string[] args)
        {
            bool showhelp = false;
            bool syncremote = false;
            bool adddefaultvalues = false;
            string filename = "";
            string databasehostname = "";
            string databasename = "";
            string databaseusername = "";
            string databasepassword = "";

            var p = new OptionSet() {
                { "f|filename=", "the XML {FILENAME} to import",
                    v => filename = v },
                { "i|dbhostname=", "the database {HOST}",
                    v => databasehostname = v },
                { "d|dbname=", "the database {NAME}",
                    v => databasename = v },
                { "u|dbusername=", "the database {USERNAME}",
                    v => databaseusername = v },
                { "p|dbpassword=", "the database {PASSWORD}",
                    v => databasepassword = v },
                { "s|syncremote=", "delete database if not in import file",
                    v => syncremote = Boolean.Parse(v) },
                { "a|adddefaultvalues=", "add default values for all members",
                    v => adddefaultvalues = Boolean.Parse(v) },
                { "h|help",  "show help",
                    v => showhelp = v != null }
            };

            try
            {
                p.Parse(args);
            }
            catch (OptionException e)
            {
                Console.WriteLine(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
                Console.WriteLine(e.Message);
                Console.WriteLine("Try `--help' for more information.");
                return;
            }

            if (filename == "" || databasehostname == "" || databasename == "" || showhelp)
            {
                Console.WriteLine("Usage: " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Name + " [OPTIONS]");
                Console.WriteLine("Import a XML settings file.");
                Console.WriteLine();
                Console.WriteLine("Options:");
                p.WriteOptionDescriptions(Console.Out);
                return;
            }
            else
            {
                Console.WriteLine(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
                Console.WriteLine("Running...");
                Console.WriteLine();

                //build entityframework connection string and save to configuration file
                SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
                sqlConnectionStringBuilder.DataSource = databasehostname;
                sqlConnectionStringBuilder.InitialCatalog = databasename;
                sqlConnectionStringBuilder.MultipleActiveResultSets = true;
                sqlConnectionStringBuilder.PersistSecurityInfo = true;
                sqlConnectionStringBuilder.ApplicationName = "EntityFramework";
                if (databaseusername != "" && databasepassword != "")
                {
                    sqlConnectionStringBuilder.Password = databasepassword;
                    sqlConnectionStringBuilder.UserID = databaseusername;
                }
                EntityConnectionStringBuilder entityConnectionStringBuilder = new EntityConnectionStringBuilder();
                entityConnectionStringBuilder.Provider = "System.Data.SqlClient";
                entityConnectionStringBuilder.ProviderConnectionString = sqlConnectionStringBuilder.ToString();
                entityConnectionStringBuilder.Metadata = @"res://*/Entity.Model_settings.csdl|res://*/Entity.Model_settings.ssdl|res://*/Entity.Model_settings.msl";
                ConnectionStringSettings connectionStringSettings = new ConnectionStringSettings
                {
                    Name = "settingsEntities",
                    ConnectionString = entityConnectionStringBuilder.ToString(),
                    ProviderName = "System.Data.EntityClient"
                };
                Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                ConnectionStringSettings connectionString = configuration.ConnectionStrings.ConnectionStrings["settingsEntities"];
                if (connectionString == null)
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettings);
                else
                {
                    configuration.ConnectionStrings.ConnectionStrings.Remove("settingsEntities");
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettings);
                }
                configuration.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("connectionStrings");

                //ConfigurationManager.ConnectionStrings.Add(new ConnectionStringSettings("settingsEntities", entityBuilder.ToString()));
                ABSettingsModel settingsmodel = new ABSettingsModel(true);
                settingsmodel.Applications.List();

                string messages = "";
                ABSettingsImport.ImportSettings(filename, syncremote, adddefaultvalues, ref messages);
                Console.Write(messages);
                if (!String.IsNullOrEmpty(messages))
                    Console.WriteLine();

                //remove temporaray created connection string
                configuration.ConnectionStrings.ConnectionStrings.Remove("settingsEntities");
                configuration.Save(ConfigurationSaveMode.Modified);

                Console.WriteLine("Operation completed.");
#if DEBUG
                Console.ReadKey();
#endif
            }

        }

    }
}
