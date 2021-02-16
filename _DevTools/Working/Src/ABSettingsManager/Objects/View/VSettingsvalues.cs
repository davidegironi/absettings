#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.Settings.Manager.Objects.View
{
    class VSettingsvalues
    {
        public int settingsvalues_id { get; set; }

        public Nullable<int> users_id { get; set; }

        public string value { get; set; }

        public string user { get; set; }
    }
}
