using AB.Settings.Model.Entity;
using NUnit.Framework;

namespace AB.Settings.Model.Test
{
    [TestFixture]
    public partial class ABSettingsModelTest
    {
        [Test]
        public void Applications_CanAdd1()
        {
            string applications_name = GetRandomString(8);

            set_applications applications = new set_applications();
            applications.applications_name = applications_name;

            Assert.IsTrue(settingsmodel.Applications.CanAdd(applications));
        }

        [Test]
        public void Applications_CanAdd2()
        {
            set_applications applications = new set_applications();
            Assert.IsFalse(settingsmodel.Applications.CanAdd(applications));
        }

        [Test]
        public void Applications_CanAdd3()
        {
            //invalid name
            set_applications applications = new set_applications();
            applications.applications_name = "test<";
            Assert.IsFalse(settingsmodel.Applications.CanAdd(applications));
        }

        [Test]
        public void Applications_CanAdd4()
        {
            string applications_name = GetRandomString(8);

            set_applications applications = new set_applications();
            applications.applications_name = applications_name;

            settingsmodel.Applications.Add(applications);

            Assert.IsFalse(settingsmodel.Applications.CanAdd(applications));

            settingsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Applications_CanUpdate1()
        {
            string applications_name = GetRandomString(8);
            set_applications applications = new set_applications();
            applications.applications_name = applications_name;

            settingsmodel.Applications.Add(applications);

            string applications_name2 = GetRandomString(8);
            set_applications applications2 = new set_applications();
            applications2.applications_name = applications_name2;

            settingsmodel.Applications.Add(applications2);

            applications2.applications_name = applications_name;
            Assert.IsFalse(settingsmodel.Applications.CanUpdate(applications2));

            settingsmodel.Applications.Remove(settingsmodel.Applications.Find(applications.applications_id));
            settingsmodel.Applications.Remove(settingsmodel.Applications.FirstOrDefault(r => r.applications_name == applications_name2));
        }

        [Test]
        public void Applications_CanRemove1()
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

            Assert.IsFalse(settingsmodel.Applications.CanRemove(applications));

            settingsmodel.Modules.Remove(modules);

            Assert.IsTrue(settingsmodel.Applications.CanRemove(applications));

            applications = settingsmodel.Applications.Find(applications.applications_id);
            settingsmodel.Applications.Remove(applications);
        }
    }
}