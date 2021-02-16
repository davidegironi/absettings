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
    public class SettingsImportXMLApplications
    {
        [XmlElement("Name")]
        public string Name { get; set; }
        [XmlArray("Modules")]
        [XmlArrayItem("Module", typeof(SettingsImportXMLModules))]
        public List<SettingsImportXMLModules> Modules { get; set; }
    }
}
