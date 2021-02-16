using System.Collections.Generic;
using System.Linq;
using AB.Settings;

namespace AB.Settings.Importer.Test
{
    public class SettingsClassTest
    {
        public IList<ABSettingsClient.SettingsSchema.Setting> BuildAndGetSettingsSchema()
        {
            ABSettingsClient p = new ABSettingsClient();

            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting1", "", "valueSetting1"));
            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting2", "", "valueSetting2"));
            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting3", "", "valueSetting3"));
            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module2", "Setting1", "", "valueSetting1"));
            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module2", "Setting2", "", "valueSetting2"));
            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App2", "Module1", "Setting1", "", "valueSetting1"));
            p.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App2", "Module1", "Setting2", "", "valueSetting2"));

            return p.SettingsCollector.Get().ToList();
        }
    }
}
