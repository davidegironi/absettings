using AB.Settings.Model;
#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Models;
#endif
using AB.UsersGroups.Model;
using NCrontab;
using System;
using System.Configuration;
using System.IO;
using System.Linq;

namespace AB.Settings.Service
{
#if NETFRAMEWORK
    public class ServiceWorker
#else
    public class ServiceWorker : AB.Service.ABServiceBase
#endif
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

#if !NETFRAMEWORK
            ServiceManager = new AB.Service.ABServiceManager(60, Do);
#endif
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
