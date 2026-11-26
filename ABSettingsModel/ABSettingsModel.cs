#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System;
#if NETFRAMEWORK
using AB.Settings.Model.Entity;
#else
using AB.Settings.Model.Entity.Context;
#endif

namespace AB.Settings.Model
{
    public class ABSettingsModel : GenericDataModel
    {
        // Repositories
        public ApplicationsRepository Applications { get; private set; }
        public ModulesRepository Modules { get; private set; }
        public SettingsRepository Settings { get; private set; }
        public SettingsValuesRepository SettingsValues { get; private set; }

        /// <summary>
        /// Initialize Permissions Model
        /// </summary>
        public ABSettingsModel(bool loadExtCalls)
        {
            Type contextType = typeof(settingsContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}