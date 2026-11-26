#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Settings.Importer.Objects;
using AB.Settings.Model;
using System;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Models;
#endif

namespace AB.Settings.Importer
{
    public class ABSettingsImport
    {
        /// <summary>
        /// Import Application/Modules/Settings to DataBase
        /// </summary>
        /// <param name="settingsimport"></param>
        /// <param name="syncremote"></param>
        /// <param name="addallowall"></param>
        /// <param name="messages"></param>
        internal static void ImportSettings(SettingsImportXML settingsimport, bool syncremote, bool adddefaultvalues, ref string messages)
        {
            ABSettingsModel settingsmodel = new ABSettingsModel(true);

            //try add application
            foreach (SettingsImportXMLApplications application in settingsimport.Applications)
            {
                int applications_id = -1;
                if (settingsmodel.Applications.Any(r => r.applications_name == application.Name))
                {
                    applications_id = settingsmodel.Applications.FirstOrDefault(r => r.applications_name == application.Name).applications_id;
                    messages += "Already inserted: Application \"" + application.Name + "\".\n";
                }
                else
                {
                    set_applications item = new set_applications();
                    item.applications_name = application.Name;
                    if (settingsmodel.Applications.CanAdd(item))
                    {
                        try
                        {
                            settingsmodel.Applications.Add(item);
                            applications_id = item.applications_id;
                            messages += "Added successful: Application \"" + application.Name + "\".\n";
                        }
                        catch
                        {
                            messages += "Error adding: Application \"" + application.Name + "\".\n";
                        }
                    }
                    else
                    {
                        messages += "Can not add: Application \"" + application.Name + "\".\n";
                    }
                }

                if (applications_id != -1)
                {
                    //try add modules
                    foreach (SettingsImportXMLModules module in application.Modules)
                    {
                        int modules_id = -1;
                        if (settingsmodel.Modules.Any(r => r.modules_name == module.Name && r.applications_id == applications_id))
                        {
                            modules_id = settingsmodel.Modules.FirstOrDefault(r => r.modules_name == module.Name && r.applications_id == applications_id).modules_id;
                            messages += "Already inserted: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                        }
                        else
                        {
                            set_modules item = new set_modules();
                            item.applications_id = applications_id;
                            item.modules_name = module.Name;
                            if (settingsmodel.Modules.CanAdd(item))
                            {
                                try
                                {
                                    settingsmodel.Modules.Add(item);
                                    modules_id = item.modules_id;
                                    messages += "Added successful: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                }
                                catch
                                {
                                    messages += "Error adding: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                }
                            }
                            else
                            {
                                messages += "Can not add: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                            }
                        }
                        if (modules_id != -1)
                        {
                            //try add settings
                            foreach (SettingsImportXMLSettings setting in module.Settings)
                            {
                                int settings_id = -1;
                                if (settingsmodel.Settings.Any(r => r.settings_name == setting.Name && r.modules_id == modules_id))
                                {
                                    settings_id = settingsmodel.Settings.FirstOrDefault(r => r.settings_name == setting.Name && r.modules_id == modules_id).settings_id;
                                    messages += "Already inserted: Setting \"" + setting.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                }
                                else
                                {
                                    set_settings item = new set_settings();
                                    item.modules_id = modules_id;
                                    item.settings_name = setting.Name;
                                    item.settings_description = setting.Description;
                                    if (settingsmodel.Settings.CanAdd(item))
                                    {
                                        try
                                        {
                                            settingsmodel.Settings.Add(item);
                                            settings_id = item.settings_id;
                                            messages += "Added successful: Setting \"" + setting.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";

                                            if (adddefaultvalues)
                                            {
                                                set_settingsvalues settingsvalue = new set_settingsvalues()
                                                {
                                                    users_id = null,
                                                    settings_id = settings_id,
                                                    settingsvalues_value = setting.Defaultvalue,
                                                    settingsvalues_logusername = "SettingImporter",
                                                    settingsvalues_notes = ""
                                                };
                                                try
                                                {
                                                    settingsmodel.SettingsValues.Add(settingsvalue);
                                                    messages += "Added successful setting: \"Allow all\" to Setting \"" + setting.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                                }
                                                catch
                                                {
                                                    messages += "Error adding setting: \"Allow all\" to Setting \"" + setting.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                                }
                                            }
                                        }
                                        catch
                                        {
                                            messages += "Error adding: Setting \"" + setting.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                        }
                                    }
                                    else
                                    {
                                        messages += "Can not add: Setting \"" + setting.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                    }
                                }
                            }

                            if (syncremote)
                            {
                                //remove setting not listed
                                foreach (set_settings p in settingsmodel.Settings.List(r => r.modules_id == modules_id).ToList())
                                {
                                    if (module.Settings.Where(r => r.Name == p.settings_name).Count() <= 0)
                                    {
                                        try
                                        {
                                            settingsmodel.Settings.Remove(settingsmodel.Settings.List(r => r.settings_id == p.settings_id).ToArray());
                                            messages += "Deleted successful: Setting: \"" + p.settings_name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                        }
                                        catch
                                        {
                                            messages += "Error deleting: Setting: \"" + p.settings_name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (syncremote)
                    {
                        //remove modules not listed
                        foreach (set_modules m in settingsmodel.Modules.List(r => r.applications_id == applications_id).ToList())
                        {
                            if (application.Modules.Where(r => r.Name == m.modules_name).Count() <= 0)
                            {
                                foreach (set_settings p in settingsmodel.Settings.List(r => r.modules_id == m.modules_id).ToList())
                                {
                                    try
                                    {
                                        settingsmodel.Settings.Remove(settingsmodel.Settings.List(r => r.settings_id == p.settings_id).ToArray());
                                        messages += "Deleted successful: Setting: \"" + p.settings_name + "\" for Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                    }
                                    catch
                                    {
                                        messages += "Error deleting: Setting: \"" + p.settings_name + "\" for Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                    }
                                }

                                try
                                {
                                    settingsmodel.Modules.Remove(settingsmodel.Modules.List(r => r.modules_id == m.modules_id).ToArray());
                                    messages += "Deleted successful: Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                }
                                catch
                                {
                                    messages += "Error deleting: Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Import Application/Modules/Settings to DataBase
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="syncremote"></param>
        /// <param name="addallowall"></param>
        /// <param name="messages"></param>
        internal static void ImportSettings(string filename, bool syncremote, bool addallowall, ref string messages)
        {
            SettingsImportXML settingsimport = new SettingsImportXML();

            //try read file
            if (!File.Exists(filename))
            {
                Console.WriteLine("Can not find input filename.");
                return;
            }
            else
            {
                //deserialize XML file to object
                string xmlstring = File.ReadAllText(filename);
                XmlSerializer serializer = new XmlSerializer(typeof(SettingsImportXML));
                try
                {
                    settingsimport = (SettingsImportXML)serializer.Deserialize(new StringReader(xmlstring));
                }
                catch
                {
                    Console.WriteLine("Can not import input filename.");
                    return;
                }
            }

            ImportSettings(settingsimport, syncremote, addallowall, ref messages);
        }

    }
}
