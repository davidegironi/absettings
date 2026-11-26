#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Linq;
#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Models;
#endif

namespace AB.Settings.Model
{
    public class SettingsValuesRepository : GenericDataRepository<set_settingsvalues, ABSettingsModel>
    {
        public SettingsValuesRepository() : base() { }


        /// <summary>
        /// Check if SettingsValues can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params set_settingsvalues[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (set_settingsvalues item in items)
            {
                if (Any(r => r.settings_id == item.settings_id && r.users_id == item.users_id))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Setting value already inserted." }).ToArray();
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Update for SettingsValues is disabled
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params set_settingsvalues[] items)
        {
            return false;
        }

    }
}
