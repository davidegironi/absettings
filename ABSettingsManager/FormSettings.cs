#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model.Helpers;
using AB.Settings.Manager.Objects.View;
using AB.Settings.Model;
using AB.Settings.Model.Entity;
using AB.UI.GHF;
using AB.UsersGroups.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Zuby.ADGV;

namespace AB.Settings.Manager
{
    public partial class FormSettings : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();
        private TabElement tabElement_tabValues = new TabElement();

        private ABSettingsModel settingsmodel = new ABSettingsModel(true);
        private ABUsersGroupsModel usersgroupsmodel = new ABUsersGroupsModel(true);

        public FormSettings()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        protected override void InitializeTabElements()
        {
            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(AdvancedDataGridView));

            //set Main BindingSource
            BindingSourceMain = vSettingsBindingSource;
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

                ParentBindingSourceList = vSettingsBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = set_settingsBindingSource,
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

            //tabValues
            tabElement_tabValues.TabPageElement = tabPage_tabValues;
            tabElement_tabValues.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelFilters = null,
                PanelList = panel_tabValues_list,

                PanelData = panel_tabValues_data,
                PanelActions = panel_tabValues_actions,
                PanelUpdates = panel_tabValues_updates,

                BindingSourceList = vSettingsvaluesBindingSource,
                GetDataSourceList = GetDataSourceList_tabValues,

                BindingSourceEdit = set_settingsvaluesBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabValues,
                AfterSaveAction = AfterSaveAction_tabValues,

                IsConcurrencyHelperEnabled = false,

                IsConsistencyCheckOnSaveEnabled = false,

                AddButton = button_tabValues_new,
                IsAddButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabValues_delete,
                SaveButton = button_tabValues_save,
                CancelButton = button_tabValues_cancel,

                Add = Add_tabValues,
                Remove = Remove_tabValues
            };

            TabElements.Add(tabElement_tabHome);
            TabElements.Add(tabElement_tabValues);
        }

        private void FormSettings_Load(object sender, EventArgs e)
        {
            //set main sort
            IsBindingSourceLoading = true;
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[1]);
            IsBindingSourceLoading = false;

            IsBindingSourceLoading = true;

            //load applications combobox
            comboBox_search_applications_id.DataSource = settingsmodel.Applications.List().Select(r => new { name = r.applications_name, r.applications_id }).OrderBy(r => r.name).ToArray();
            comboBox_search_applications_id.DisplayMember = "name";
            comboBox_search_applications_id.ValueMember = "applications_id";
            comboBox_search_applications_id.SelectedIndex = -1;

            //load members users combobox
            comboBox_tabValues_users.DataSource = usersgroupsmodel.Users.List().Select(r => new { name = r.users_username + " - " + r.users_displayname + " (" + r.users_id.ToString() + ")", r.users_id }).OrderBy(r => r.name).ToArray();
            comboBox_tabValues_users.DisplayMember = "name";
            comboBox_tabValues_users.ValueMember = "users_id";
            comboBox_tabValues_users.SelectedIndex = -1;

            IsBindingSourceLoading = false;

            comboBox_search_applications_id_SelectedIndexChanged(sender, e);
        }

        private object GetDataSource_main()
        {
            //set sub sort
            IsBindingSourceLoading = true;
            advancedDataGridView_tabValues_main.CleanFilterAndSort();
            advancedDataGridView_tabValues_main.SortASC(advancedDataGridView_tabValues_main.Columns[0]);
            IsBindingSourceLoading = false;

            int modules_id = -1;
            if (comboBox_search_modules_id.SelectedIndex != -1)
                modules_id = Convert.ToInt32(comboBox_search_modules_id.SelectedValue);

            IEnumerable<VSettings> vSettings =
                settingsmodel.Settings.List(
                r => r.modules_id == modules_id).Select(
                r => new VSettings
                {
                    settings_id = r.settings_id,
                    name = r.settings_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VSettings>(vSettings);
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vSettingsBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vSettingsBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        private void comboBox_search_applications_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            int applications_id = -1;
            if (comboBox_search_applications_id.SelectedIndex != -1)
                applications_id = Convert.ToInt32(comboBox_search_applications_id.SelectedValue.ToString());

            IsBindingSourceLoading = true;

            //load combobox modules_id
            comboBox_search_modules_id.DataSource = settingsmodel.Modules.List(r => r.applications_id == applications_id).Select(r => new { name = r.modules_name, r.modules_id }).OrderBy(r => r.name).ToArray();
            comboBox_search_modules_id.DisplayMember = "name";
            comboBox_search_modules_id.ValueMember = "modules_id";
            comboBox_search_modules_id.SelectedIndex = -1;

            IsBindingSourceLoading = false;

            comboBox_search_modules_id_SelectedIndexChanged(sender, e);
        }

        private void comboBox_search_modules_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            ReloadView();
        }
        

        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<set_settings, ABSettingsModel>(settingsmodel.Settings, vSettingsBindingSource, new string[] { "settings_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<set_settings, ABSettingsModel>(settingsmodel.Settings, item, vSettingsBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<set_settings, ABSettingsModel>(settingsmodel.Settings, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<set_settings, ABSettingsModel>(settingsmodel.Settings, vSettingsBindingSource, new string[] { "settings_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<set_settings, ABSettingsModel>(settingsmodel.Settings, item, values);
        }

        private void button_tabHome_new_Click(object sender, EventArgs e)
        {
            if (comboBox_search_modules_id.SelectedIndex != -1)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome))
                    return;

                if (AddClick(tabElement_tabHome))
                {
                    ((set_settings)set_settingsBindingSource.Current).modules_id = Convert.ToInt32(comboBox_search_modules_id.SelectedValue);
                }
            }
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<set_settings, ABSettingsModel>(settingsmodel.Settings, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<set_settings, ABSettingsModel>(settingsmodel.Settings, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<set_settings, ABSettingsModel>(settingsmodel.Settings, item);
        }

        #endregion


        #region tabValues

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabValues_main_FilterStringChanged(object sender, EventArgs e)
        {
            vSettingsvaluesBindingSource.Filter = advancedDataGridView_tabValues_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabValues_main_SortStringChanged(object sender, EventArgs e)
        {
            vSettingsvaluesBindingSource.Sort = advancedDataGridView_tabValues_main.SortString;
        }

        private object GetDataSourceList_tabValues()
        {
            object ret = null;

            int settings_id = -1;
            if (vSettingsBindingSource.Current != null)
            {
                settings_id = (((DataRowView)vSettingsBindingSource.Current).Row).Field<int>("settings_id");
            }

            //load datasource
            IEnumerable<VSettingsvalues> vSettingsMembers =
                settingsmodel.SettingsValues.List(
                q => q.settings_id == settings_id).Select(
                r => new VSettingsvalues
                {
                    settingsvalues_id = r.settingsvalues_id,
                    value = (!String.IsNullOrEmpty(r.settingsvalues_value) ? (r.settingsvalues_value.Length > 50 ? r.settingsvalues_value.Substring(0, 50) + "..." : r.settingsvalues_value) : ""),
                    users_id = r.users_id,
                    user = ""
                }).ToList();

            foreach (VSettingsvalues r in vSettingsMembers)
            {
                r.user = (r.users_id != null ? (usersgroupsmodel.Users.FirstOrDefault(x => x.users_id == r.users_id) != null ? usersgroupsmodel.Users.FirstOrDefault(x => x.users_id == r.users_id).users_username + " (" + r.users_id + ")" : "/") : "/");
            }

            ret = ABDataTableUtils.ToDataTable<VSettingsvalues>(vSettingsMembers);

            return ret;
        }

        private object GetDataSourceEdit_tabValues()
        {
            object ret = ABUIGHFData.LoadEntityFromCurrentBindingSource<set_settingsvalues, ABSettingsModel>(settingsmodel.SettingsValues, vSettingsvaluesBindingSource, new string[] { "settingsvalues_id" });

            radioButton_tabValues_all.Checked = true;
            comboBox_tabValues_users.SelectedIndex = -1;
            if (ret != null)
            {
                if (((set_settingsvalues)ret).users_id != null)
                {
                    radioButton_tabValues_users.Checked = true;
                    comboBox_tabValues_users.SelectedValue = ((set_settingsvalues)ret).users_id;
                }
            }

            return ret;
        }

        private void AfterSaveAction_tabValues(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<set_settingsvalues, ABSettingsModel>(settingsmodel.SettingsValues, item, vSettingsvaluesBindingSource);
        }

        private void button_tabValues_new_Click(object sender, EventArgs e)
        {
            if (vSettingsBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabValues))
                    return;

                if (AddClick(tabElement_tabValues))
                {
                    ((set_settingsvalues)set_settingsvaluesBindingSource.Current).settings_id = (((DataRowView)vSettingsBindingSource.Current).Row).Field<int>("settings_id");
                    ((set_settingsvalues)set_settingsvaluesBindingSource.Current).users_id = null;
                    ((set_settingsvalues)set_settingsvaluesBindingSource.Current).settingsvalues_logusername = Program.uighfApplication.UserLogin.LogUsername;
                    set_settingsvaluesBindingSource.ResetBindings(true);
                    radioButton_tabValues_all.Checked = true;
                    radioButton_tabValues_all_CheckedChanged(null, null);
                    comboBox_tabValues_users.SelectedIndex = -1;
                }
            }
        }

        private void Add_tabValues(object item)
        {
            if (radioButton_tabValues_users.Checked && comboBox_tabValues_users.SelectedIndex != -1)
            {
                ((set_settingsvalues)item).users_id = Convert.ToInt32(comboBox_tabValues_users.SelectedValue);
            }

            ABUIGHFData.Add<set_settingsvalues, ABSettingsModel>(settingsmodel.SettingsValues, item);
        }

        private void Remove_tabValues(object item)
        {
            ABUIGHFData.Remove<set_settingsvalues, ABSettingsModel>(settingsmodel.SettingsValues, item);
        }


        private void radioButton_tabValues_users_CheckedChanged(object sender, EventArgs e)
        {
            if (tabElement_tabValues.CurrentEditingMode == EditingMode.C)
            {
                if (radioButton_tabValues_users.Checked)
                {
                    comboBox_tabValues_users.Enabled = true;
                }
            }
        }

        private void radioButton_tabValues_all_CheckedChanged(object sender, EventArgs e)
        {
            if (tabElement_tabValues.CurrentEditingMode == EditingMode.C)
            {
                if (radioButton_tabValues_all.Checked)
                {
                    comboBox_tabValues_users.Enabled = false;
                }
            }
        }

        #endregion

    }
}
