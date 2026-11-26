using System;
using System.Collections.Generic;

namespace AB.Settings.Importer.Test
{
    class Program
    {
        public static IList<ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            SettingsClassTest c = new SettingsClassTest();
            return c.BuildAndGetSettingsSchema();
        }

        static void Main(string[] args)
        {
            Console.ReadKey();
        }
    }
}