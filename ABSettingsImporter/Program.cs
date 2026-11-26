#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Settings.Model;
using GetOpts.NET;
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
                string sqlConnectionString = BuildSqlConnectionString(databasehostname, databasename, databaseusername, databasepassword);
                EntityConnectionStringBuilder entityConnectionStringBuilder = new EntityConnectionStringBuilder();
                entityConnectionStringBuilder.Provider = "System.Data.SqlClient";
                entityConnectionStringBuilder.ProviderConnectionString = sqlConnectionString;
                entityConnectionStringBuilder.Metadata = @"res://*/Entity.Framework.Model_settings.csdl|res://*/Entity.Framework.Model_settings.ssdl|res://*/Entity.Framework.Model_settings.msl";
                ConnectionStringSettings settingsConnectionString = new ConnectionStringSettings
                {
                    Name = "settingsContext",
                    ConnectionString = entityConnectionStringBuilder.ToString(),
                    ProviderName = "System.Data.EntityClient"
                };
                Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                string originalSettingsConnectionString = configuration.AppSettings.Settings["settingsConnectionString"]?.Value;
                SetAppSetting(configuration, "settingsConnectionString", sqlConnectionString);
                if (configuration.ConnectionStrings.ConnectionStrings[settingsConnectionString.Name] != null)
                    configuration.ConnectionStrings.ConnectionStrings.Remove(settingsConnectionString.Name);
                configuration.ConnectionStrings.ConnectionStrings.Add(settingsConnectionString);
                configuration.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("connectionStrings");
                ConfigurationManager.RefreshSection("appSettings");

                ABSettingsModel settingsmodel = new ABSettingsModel(true);
                settingsmodel.Applications.List();

                string messages = "";
                ABSettingsImport.ImportSettings(filename, syncremote, adddefaultvalues, ref messages);
                Console.Write(messages);
                if (!String.IsNullOrEmpty(messages))
                    Console.WriteLine();

                //remove temporaray created connection string
                configuration.ConnectionStrings.ConnectionStrings.Remove("settingsContext");
                SetAppSetting(configuration, "settingsConnectionString", originalSettingsConnectionString);
                configuration.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");

                Console.WriteLine("Operation completed.");
#if DEBUG
                Console.ReadKey();
#endif
            }
        }

        /// <summary>
        /// Build a SQL connection string from parameters
        /// </summary>
        /// <param name="databasehostname"></param>
        /// <param name="databasename"></param>
        /// <param name="databaseusername"></param>
        /// <param name="databasepassword"></param>
        /// <returns></returns>
        private static string BuildSqlConnectionString(string databasehostname, string databasename, string databaseusername, string databasepassword)
        {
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
            return sqlConnectionStringBuilder.ToString();
        }

        /// <summary>
        /// Set an appsetting in the configuration file
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        private static void SetAppSetting(Configuration configuration, string key, string value)
        {
            if (value == null)
                configuration.AppSettings.Settings.Remove(key);
            else if (configuration.AppSettings.Settings[key] == null)
                configuration.AppSettings.Settings.Add(key, value);
            else
                configuration.AppSettings.Settings[key].Value = value;
        }

    }
}
