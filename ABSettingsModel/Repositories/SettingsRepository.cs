#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Linq;
using System.Text.RegularExpressions;
#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Models;
#endif

namespace AB.Settings.Model
{
    public class SettingsRepository : GenericDataRepository<set_settings, ABSettingsModel>
    {
        public SettingsRepository() : base() { }


        /// <summary>
        /// Remove Settings and SettingsValues binded
        /// </summary>
        /// <param name="items"></param>
        public override void Remove(params set_settings[] items)
        {
            foreach (set_settings item in items)
            {
                BaseModel.SettingsValues.Remove(BaseModel.SettingsValues.List(r => r.settings_id == item.settings_id).ToArray());
            }

            base.Remove(items);
        }


        /// <summary>
        /// Check if Settings can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params set_settings[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (set_settings item in items)
            {

                try
                {
                    if (!Regex.Match(item.settings_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.settings_name.Length < 1 || item.settings_name.Length > 128)
                        )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Name may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.modules_id == item.modules_id && r.settings_name == item.settings_name))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Setting already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Settings can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params set_settings[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (set_settings item in items)
            {

                try
                {
                    if (!Regex.Match(item.settings_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.settings_name.Length < 1 || item.settings_name.Length > 128)
                        )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Name may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.settings_id != item.settings_id && r.modules_id == item.modules_id && r.settings_name == item.settings_name))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Setting already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Settings can be removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params set_settings[] items)
        {
            errors = new string[] { };

            //do not check for foreings
            bool ret = base.CanRemove(false, excludedForeingKeys, ref errors, items);
            if (!ret)
                return ret;

            return ret;
        }

    }
}
