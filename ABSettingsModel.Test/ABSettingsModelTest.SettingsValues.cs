#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Models;
#endif
using NUnit.Framework;

namespace AB.Settings.Model.Test
{
    [TestFixture]
    public partial class ABSettingsModelTest
    {
        [Test]
        public void SettingsValues_CanAdd1()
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

            Assert.That(settingsmodel.SettingsValues.CanAdd(settingsvalues), Is.EqualTo(true));

            settingsmodel.SettingsValues.Add(settingsvalues);

            Assert.That(settingsmodel.SettingsValues.CanAdd(settingsvalues), Is.EqualTo(false));

            settingsmodel.SettingsValues.Remove(settingsvalues);

            settingsmodel.Settings.Remove(settings);
            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void SettingsValues_CanUpdate1()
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

            Assert.That(settingsmodel.SettingsValues.CanUpdate(settingsvalues), Is.EqualTo(false));

            settingsmodel.SettingsValues.Remove(settingsvalues);

            settingsmodel.Settings.Remove(settings);
            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }
    }
}