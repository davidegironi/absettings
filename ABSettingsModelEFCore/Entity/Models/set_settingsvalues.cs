using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Settings.Model.Entity.Models
{
    public partial class set_settingsvalues
    {
        public int settingsvalues_id { get; set; }
        public int settings_id { get; set; }
        public int? users_id { get; set; }
        public string settingsvalues_value { get; set; }
        public string settingsvalues_notes { get; set; }
        public string settingsvalues_logusername { get; set; }

        public virtual set_settings settings { get; set; }
    }
}
