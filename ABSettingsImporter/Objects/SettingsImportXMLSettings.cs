#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Xml.Serialization;

namespace AB.Settings.Importer.Objects
{
    [Serializable()]
    public class SettingsImportXMLSettings
    {
        [XmlElement("Name")]
        public string Name { get; set; }
        [XmlElement("Description")]
        public string Description { get; set; }
        [XmlElement("Defaultvalue")]
        public string Defaultvalue { get; set; }
    }
}
