using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using AB.Settings.Model;
using AB.Settings.Model.Entity;
using AB.UsersGroups.Model;
using NCrontab;

namespace AB.Settings.Service
{
    public class ServiceWorker
    {
        private log4net.ILog log = null;

        private DateTime nextOccurrence = DateTime.Now;

        private readonly string cronTab = "";

        private ABSettingsModel settingsmodel = null;
        private ABUsersGroupsModel usersgroupsmodel = null;
        
        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            cronTab = ConfigurationManager.AppSettings["CronTab"];

            settingsmodel = new ABSettingsModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
        }

        public void Do()
        {
            if (nextOccurrence < DateTime.Now || nextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(cronTab);
                nextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                log.Info("starting...");

                set_settingsvalues[] settingsvaluesToRemove = new set_settingsvalues[] { };
                foreach (set_settingsvalues settingsvalue in settingsmodel.SettingsValues.List())
                {
                    if (settingsvalue.users_id != null)
                    {
                        //check if users exists
                        if (usersgroupsmodel.Users.Find(settingsvalue.users_id) == null)
                        {
                            log.Info("Can not find user id \"" + settingsvalue.users_id + "\", delete settings value for this user");
                            settingsvaluesToRemove = settingsvaluesToRemove.Concat(new set_settingsvalues[] { settingsvalue }).ToArray();
                        }
                    }
                }
                //delete settingsvalue with invalid users
                settingsmodel.SettingsValues.Remove(settingsvaluesToRemove);

            }
        }

    }
}
