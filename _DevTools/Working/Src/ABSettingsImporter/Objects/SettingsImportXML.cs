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
    [XmlRoot("root")]
    public class SettingsImportXML
    {
        [XmlArray("Applications")]
        [XmlArrayItem("Application", typeof(SettingsImportXMLApplications))]
        public List<SettingsImportXMLApplications> Applications { get; set; }
    }
}
