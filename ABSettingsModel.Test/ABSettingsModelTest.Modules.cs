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
        public void Modules_CanAdd1()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);

            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;

            Assert.That(settingsmodel.Modules.CanAdd(modules), Is.EqualTo(true));

            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanAdd2()
        {
            string modules_name = GetRandomString(8);

            set_modules modules = new set_modules();
            Assert.That(settingsmodel.Modules.CanAdd(modules), Is.EqualTo(false));
        }

        [Test]
        public void Modules_CanAdd3()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;
            settingsmodel.Applications.Add(applications);

            //invalid name
            set_modules modules = new set_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = "test<";
            Assert.That(settingsmodel.Modules.CanAdd(modules), Is.EqualTo(false));

            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanAdd4()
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

            Assert.That(settingsmodel.Modules.CanAdd(modules), Is.EqualTo(false));

            settingsmodel.Modules.Remove(modules);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanUpdate1()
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

            string modules_name2 = GetRandomString(8);
            set_modules modules2 = new set_modules();
            modules2.applications_id = applications.applications_id;
            modules2.modules_name = modules_name2;

            settingsmodel.Modules.Add(modules2);

            modules2.modules_name = modules_name;
            Assert.That(settingsmodel.Modules.CanUpdate(modules2), Is.EqualTo(false));
            modules2 = settingsmodel.Modules.FirstOrDefault(r => r.modules_name == modules_name2);

            settingsmodel.Modules.Remove(modules);
            settingsmodel.Modules.Remove(modules2);
            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanRemove1()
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

            Assert.That(settingsmodel.Modules.CanRemove(modules), Is.EqualTo(false));

            settingsmodel.Settings.Remove(settings);

            Assert.That(settingsmodel.Modules.CanRemove(modules), Is.EqualTo(true));

            modules = settingsmodel.Modules.Find(modules.modules_id);
            settingsmodel.Modules.Remove(modules);
            applications = settingsmodel.Applications.Find(applications.applications_id);
            settingsmodel.Applications.Remove(applications);
        }
    }
}