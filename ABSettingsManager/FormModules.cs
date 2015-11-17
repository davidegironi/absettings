#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AB.Data.Model.Helpers;
using AB.Settings.Manager.Objects.View;
using AB.Settings.Model;
using AB.Settings.Model.Entity;
using AB.UI.GHF;

namespace AB.Settings.Manager
{
    public partial class FormModules : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();

        private ABSettingsModel settingsmodel = new ABSettingsModel(true);

        public FormModules()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        protected override void InitializeTabElements()
        {
            //set sort on View bindingSource
            vModulesBindingSource.Sort = "Name";

            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));

            //set Main BindingSource
            BindingSourceMain = vModulesBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = panel_filters;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //tabHome Element
            tabElement_tabHome.TabPageElement = tabPage_tabHome;
            tabElement_tabHome.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabHome_data,
                PanelActions = panel_tabHome_actions,
                PanelUpdates = panel_tabHome_updates,

                ParentBindingSourceList = vModulesBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = set_modulesBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabHome,
                AfterSaveAction = AfterSaveAction_tabHome,

                IsConcurrencyHelperEnabled = true,
                GetConcurrencyHelperRecord = GetConcurrencyHelperRecord_tabHome,

                IsConsistencyCheckOnSaveEnabled = true,
                GetEditValues = GetDataSourceEditValues_tabHome,
                AreEditValuesChanged = AreDataSourceEditValuesChanged_tabHome,
                EditValuesViewerParseFieldValuesFunc = null,
                EditValuesViewerParseFieldNameDict = null,

                AddButton = button_tabHome_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabHome_edit,
                RemoveButton = button_tabHome_delete,
                SaveButton = button_tabHome_save,
                CancelButton = button_tabHome_cancel,

                Add = Add_tabHome,
                Update = Update_tabHome,
                Remove = Remove_tabHome
            };

            TabElements.Add(tabElement_tabHome);
        }

        private void FormModules_Load(object sender, EventArgs e)
        {
            IsBindingSourceLoading = true;

            //load applications combobox
            comboBox_search_applications_id.DataSource = settingsmodel.Applications.List().Select(r => new { name = r.applications_name, r.applications_id }).OrderBy(r => r.name).ToArray();
            comboBox_search_applications_id.DisplayMember = "name";
            comboBox_search_applications_id.ValueMember = "applications_id";
            comboBox_search_applications_id.SelectedIndex = -1;

            IsBindingSourceLoading = false;

            ReloadView();
        }

        private object GetDataSource_main()
        {
            int applications_id = -1;
            if (comboBox_search_applications_id.SelectedIndex != -1)
                applications_id = Convert.ToInt32(comboBox_search_applications_id.SelectedValue.ToString());

            IEnumerable<VModules> vModules =
                settingsmodel.Modules.List(
                r => r.applications_id == applications_id).Select(
                r => new VModules
                {
                    modules_id = r.modules_id,
                    name = r.modules_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VModules>(vModules);
        }

        private void comboBox_search_applications_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            ReloadView();
        }


        #region filters

        private void UnsetFilter()
        {
            IsBindingSourceLoading = true;
            textBox_filter_modules_id.Text = "";
            textBox_filter_name.Text = "";
            IsBindingSourceLoading = false;
            SetFilter();
        }

        private void SetFilter()
        {
            try
            {
                string filter_s = string.Empty;
                if (textBox_filter_modules_id.Text.CompareTo(string.Empty) != 0)
                {
                    try
                    {
                        int modules_idf = Convert.ToInt32(textBox_filter_modules_id.Text);
                        if (filter_s.CompareTo(string.Empty) != 0)
                            filter_s += " AND ";
                        filter_s +=
                                "modules_id = " + modules_idf;
                    }
                    catch { }
                }
                if (textBox_filter_name.Text.CompareTo(string.Empty) != 0)
                {
                    if (filter_s.CompareTo(string.Empty) != 0)
                        filter_s += " AND ";
                    filter_s +=
                            "name LIKE '%" + textBox_filter_name.Text + "%'";
                }
                vModulesBindingSource.Filter = filter_s;
            }
            catch { }
        }

        private void textBox_filter_name_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void textBox_filter_modules_id_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        #endregion


        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<set_modules, ABSettingsModel>(settingsmodel.Modules, vModulesBindingSource, new string[] { "modules_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<set_modules, ABSettingsModel>(settingsmodel.Modules, item, vModulesBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<set_modules, ABSettingsModel>(settingsmodel.Modules, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<set_modules, ABSettingsModel>(settingsmodel.Modules, vModulesBindingSource, new string[] { "modules_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<set_modules, ABSettingsModel>(settingsmodel.Modules, item, values);
        }

        private void button_tabHome_new_Click(object sender, EventArgs e)
        {
            if (comboBox_search_applications_id.SelectedIndex != -1)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome))
                    return;

                if (AddClick(tabElement_tabHome))
                {
                    ((set_modules)set_modulesBindingSource.Current).applications_id = Convert.ToInt32(comboBox_search_applications_id.SelectedValue);
                }
            }
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<set_modules, ABSettingsModel>(settingsmodel.Modules, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<set_modules, ABSettingsModel>(settingsmodel.Modules, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<set_modules, ABSettingsModel>(settingsmodel.Modules, item);
        }

        #endregion

    }
}
