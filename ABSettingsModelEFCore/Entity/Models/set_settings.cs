using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Settings.Model.Entity.Models
{
    public partial class set_settings
    {
        public set_settings()
        {
            set_settingsvalues = new HashSet<set_settingsvalues>();
        }

        public int settings_id { get; set; }
        public int modules_id { get; set; }
        public string settings_name { get; set; }
        public string settings_description { get; set; }

        public virtual set_modules modules { get; set; }
        public virtual ICollection<set_settingsvalues> set_settingsvalues { get; set; }
    }
}
