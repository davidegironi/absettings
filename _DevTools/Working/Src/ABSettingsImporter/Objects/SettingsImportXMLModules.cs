#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AB.Settings.Importer.Objects
{
    [Serializable()]
    public class SettingsImportXMLModules
    {
        [XmlElement("Name")]
        public string Name { get; set; }
        [XmlArray("Settings")]
        [XmlArrayItem("Setting", typeof(SettingsImportXMLSettings))]
        public List<SettingsImportXMLSettings> Settings { get; set; }
    }
}
