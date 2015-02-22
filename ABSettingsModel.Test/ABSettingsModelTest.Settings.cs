using System;
using System.Configuration;
using System.Linq;
using AB.Settings.Model.Entity;
using NUnit.Framework;

namespace AB.Settings.Model.Test
{
    [TestFixture]
    public partial class ABSettingsModelTest
    {
        [Test]
        public void Settings_CanAdd1()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            settingsmodel.Modules.Add(modules);

            string settings_name = GetRandomString(8);

            set_settings settings = new set_settings();
            settings.modules_id = modules.modules_id;
            settings.settings_name = settings_name;

            Assert.IsTrue(settingsmodel.Settings.CanAdd(settings));

            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Settings_CanAdd2()
        {
            string settings_name = GetRandomString(8);

            set_settings settings = new set_settings();
            Assert.IsFalse(settingsmodel.Settings.CanAdd(settings));
        }

        [Test]
        public void Settings_CanAdd3()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            settingsmodel.Modules.Add(modules);

            //invalid name
            set_settings settings = new set_settings();
            settings.modules_id = modules.modules_id;
            settings.settings_name = "test<";
            Assert.IsFalse(settingsmodel.Settings.CanAdd(settings));

            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Settings_CanAdd4()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            settingsmodel.Modules.Add(modules);

            string settings_name = GetRandomString(8);

            set_settings settings = new set_settings();
            settings.modules_id = modules.modules_id;
            settings.settings_name = settings_name;

            settingsmodel.Settings.Add(settings);

            Assert.IsFalse(settingsmodel.Settings.CanAdd(settings));

            settingsmodel.Settings.Remove(settings);
            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Settings_CanUpdate1()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            settingsmodel.Modules.Add(modules);

            string settings_name = GetRandomString(8);
            set_settings settings = new set_settings();
            settings.modules_id = modules.modules_id;
            settings.settings_name = settings_name;

            settingsmodel.Settings.Add(settings);

            string settings_name2 = GetRandomString(8);
            set_settings settings2 = new set_settings();
            settings2.modules_id = modules.modules_id;
            settings2.settings_name = settings_name2;

            settingsmodel.Settings.Add(settings2);

            settings2.settings_name = settings_name;
            Assert.IsFalse(settingsmodel.Settings.CanUpdate(settings2));
            settings2 = settingsmodel.Settings.List(r => r.settings_name == settings_name2).FirstOrDefault();

            settingsmodel.Settings.Remove(settings);
            settingsmodel.Settings.Remove(settings2);
            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Settings_CanRemove1()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            settingsmodel.Modules.Add(modules);

            string settings_name = GetRandomString(8);
            set_settings settings = new set_settings();
            settings.modules_id = modules.modules_id;
            settings.settings_name = settings_name;

            settingsmodel.Settings.Add(settings);

            set_settingsvalues settingsvalues = new set_settingsvalues();
            settingsvalues.settings_id = settings.settings_id;

            settingsmodel.SettingsValues.Add(settingsvalues);

            Assert.IsTrue(settingsmodel.Settings.CanRemove(settings));

            settingsmodel.SettingsValues.Remove(settingsvalues);

            settingsmodel.Settings.Remove(settings);
            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }
    }
}