using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Settings.Model.Entity.Models
{
    public partial class set_applications
    {
        public set_applications()
        {
            set_modules = new HashSet<set_modules>();
        }

        public int applications_id { get; set; }
        public string applications_name { get; set; }

        public virtual ICollection<set_modules> set_modules { get; set; }
    }
}
