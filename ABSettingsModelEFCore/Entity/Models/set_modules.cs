using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Settings.Model.Entity.Models
{
    public partial class set_modules
    {
        public set_modules()
        {
            set_settings = new HashSet<set_settings>();
        }

        public int modules_id { get; set; }
        public int applications_id { get; set; }
        public string modules_name { get; set; }

        public virtual set_applications applications { get; set; }
        public virtual ICollection<set_settings> set_settings { get; set; }
    }
}
