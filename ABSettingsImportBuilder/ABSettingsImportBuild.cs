#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Settings.Importer.Objects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;

namespace AB.Settings.Importer
{
    public class ABSettingsImportBuild
    {
        /// <summary>
        /// Load a SettingsSchema from an external assembly and output it to a XML format
        /// </summary>
        /// <param name="assemblyFilename"></param>
        /// <param name="assemblyStaticClass"></param>
        /// <param name="loadStaticMethod"></param>
        /// <param name="outputFilename"></param>
        /// <param name="configFilename"></param>
        /// <param name="messages"></param>
        internal static void LoadAndOutputSettings(string assemblyFilename, string assemblyStaticClass, string loadStaticMethod, string outputFilename, string configFilename, ref string messages)
        {
            messages = "";

            if (!File.Exists(Path.GetFullPath(assemblyFilename)))
            {
                messages += "Can not load file \"" + assemblyFilename + "\"\n";
                return;
            }

            //search for method on external assembly
            string assemblyPath = assemblyFilename;
            Assembly assembly = Assembly.LoadFrom(Path.GetFullPath(assemblyPath));
            Type t = assembly.GetType(assemblyStaticClass);
            if (t == null)
            {
                messages += "Can not find Assembly type \"" + assemblyStaticClass + "\"\n";
                return;
            }
            MethodInfo m = t.GetMethod(loadStaticMethod);
            if (m == null)
            {
                messages += "Can not find method \"" + loadStaticMethod + "\"\n";
                return;
            }

            //load the redirected assemblies from config file
            if (!String.IsNullOrEmpty(configFilename))
            {
                ExeConfigurationFileMap configMap = new ExeConfigurationFileMap();
                if (File.Exists(configFilename))
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(configFilename);
                    XmlNode root = doc.DocumentElement;
                    XmlNamespaceManager assemblyBinding = new XmlNamespaceManager(doc.NameTable);
                    assemblyBinding.AddNamespace("bindings", "urn:schemas-microsoft-com:asm.v1");
                    foreach (XmlNode xdependentAssembly in root.SelectNodes("//bindings:dependentAssembly", assemblyBinding))
                    {
                        string assemblyFolder = Path.GetDirectoryName(Path.GetFullPath(assemblyPath));
                        string shortName = xdependentAssembly["assemblyIdentity"].Attributes["name"].Value;
                        string publicKeyToken = xdependentAssembly["assemblyIdentity"].Attributes["publicKeyToken"].Value;
                        string targetVersion = xdependentAssembly["bindingRedirect"].Attributes["newVersion"].Value;
                        ResolveEventHandler handler = null;
                        handler = (sender, args) =>
                        {
                            AssemblyName requestedAssembly = new AssemblyName(args.Name);
                            if (requestedAssembly.Name != shortName)
                                return null;
                            requestedAssembly.CodeBase = assemblyFolder + "\\" + shortName + ".dll";
                            requestedAssembly.Version = new Version(targetVersion);
                            requestedAssembly.SetPublicKeyToken(new AssemblyName("x, PublicKeyToken=" + publicKeyToken).GetPublicKeyToken());
                            requestedAssembly.CultureInfo = CultureInfo.InvariantCulture;
                            AppDomain.CurrentDomain.AssemblyResolve -= handler;
                            return Assembly.Load(requestedAssembly);
                        };
                        AppDomain.CurrentDomain.AssemblyResolve += handler;
                    }
                }
            }

            //invoke method to get setting schema
            List<ABSettingsClient.SettingsSchema.Setting> settings = new List<ABSettingsClient.SettingsSchema.Setting>();
            try
            {
                settings = (List<ABSettingsClient.SettingsSchema.Setting>)m.Invoke(null, null);
            }
            catch (Exception e)
            {
                messages += "Error running method \"" + loadStaticMethod + "\" on assembly \"" + assemblyFilename + "\"\n\n";
                messages += "StackTrace:\n";
                messages += e.ToString();
                return;
            }

            //load the setting classes
            SettingsImportXML settingsImportXML = new SettingsImportXML();
            try
            {
                List<SettingsImportXMLApplications> settingsImportXMLApplications = new List<SettingsImportXMLApplications>();
                foreach (var groupApplication in settings.GroupBy(q => q.ApplicationName))
                {
                    SettingsImportXMLApplications settingsImportXMLApplication = new SettingsImportXMLApplications();
                    settingsImportXMLApplication.Name = groupApplication.Key;

                    List<SettingsImportXMLModules> settingsImportXMLModules = new List<SettingsImportXMLModules>();
                    foreach (var groupModule in groupApplication.GroupBy(q => q.ModuleName))
                    {
                        SettingsImportXMLModules settingsImportXMLModule = new SettingsImportXMLModules();
                        settingsImportXMLModule.Name = groupModule.Key;

                        List<SettingsImportXMLSettings> settingsImportXMLSettings = new List<SettingsImportXMLSettings>();
                        foreach (var setting in groupModule)
                        {
                            SettingsImportXMLSettings settingsImportXMLSetting = new SettingsImportXMLSettings();
                            settingsImportXMLSetting.Name = setting.SettingName;
                            settingsImportXMLSetting.Description = setting.SettingDescription;
                            settingsImportXMLSetting.Defaultvalue = setting.SettingDefaultvalue;
                            settingsImportXMLSettings.Add(settingsImportXMLSetting);

                            messages += "Output Setting \"" + setting.SettingName + "\" for Module \"" + groupModule.Key + "\" for Application \"" + groupApplication.Key + "\".\n";
                        }

                        settingsImportXMLModule.Settings = settingsImportXMLSettings;
                        settingsImportXMLModules.Add(settingsImportXMLModule);
                    }

                    settingsImportXMLApplication.Modules = settingsImportXMLModules;
                    settingsImportXMLApplications.Add(settingsImportXMLApplication);
                }

                settingsImportXML.Applications = settingsImportXMLApplications;
            }
            catch
            {
                messages += "Error reading setting schema\n";
                return;
            }

            //serialize to file
            try
            {
                //serialize object to xml
                TextWriter textWriter = new StreamWriter(outputFilename);
                XmlSerializer serializer = new XmlSerializer(typeof(SettingsImportXML));
                serializer.Serialize(textWriter, settingsImportXML);
                textWriter.ToString();
            }
            catch
            {
                messages += "Error serializing object and writing settings file\n";
                return;
            }
        }
    }
}
