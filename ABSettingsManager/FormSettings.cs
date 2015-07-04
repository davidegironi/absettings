#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AB.Data.Model.Helpers;
using AB.Settings.Manager.Objects.View;
using AB.Settings.Model;
using AB.Settings.Model.Entity;
using AB.UI.GHF;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;
using AB.Utils.UI.Helpers;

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
            //set sort on View bindingSource
            vSettingsBindingSource.Sort = "name";
            vSettingsvaluesBindingSource.Sort = "value";

            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));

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

                BindingSourceList = vSettingsBindingSource,
                GetDataSourceList = GetDataSource_main,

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
            //load applications combobox
            comboBox_search_applications_id.Items.Clear();
            foreach (set_applications a in settingsmodel.Applications.List().OrderBy(r => r.applications_name))
            {
                comboBox_search_applications_id.Items.Add(new ABComboBoxItem(a.applications_id.ToString(), a.applications_name));
            }
            comboBox_search_applications_id.SelectedIndex = -1;
            comboBox_search_applications_id_SelectedIndexChanged(sender, e);

            //load members users combobox
            comboBox_tabValues_users.Items.Clear();
            foreach (ugp_users a in usersgroupsmodel.Users.List().OrderBy(r => r.users_username))
            {
                comboBox_tabValues_users.Items.Add(new ABComboBoxItem(a.users_id.ToString(), a.users_username + " - " + a.users_displayname + " (" + a.users_id.ToString() + ")"));
            }
            comboBox_tabValues_users.SelectedIndex = -1;
            comboBox_tabValues_users.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            comboBox_tabValues_users.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;

            ReloadView();
        }

        private object GetDataSource_main()
        {
            int modules_id = -1;
            if (comboBox_search_modules_id.SelectedIndex != -1)
                modules_id = Convert.ToInt32(((ABComboBoxItem)comboBox_search_modules_id.SelectedItem).Id);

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

        private void comboBox_search_applications_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            int applications_id = -1;
            if (comboBox_search_applications_id.SelectedIndex != -1)
                applications_id = Convert.ToInt32(((ABComboBoxItem)comboBox_search_applications_id.SelectedItem).Id);

            //load combobox modules_id
            comboBox_search_modules_id.Items.Clear();
            if (applications_id != -1)
            {
                foreach (set_modules a in settingsmodel.Modules.List(r => r.applications_id == applications_id).OrderBy(r => r.modules_name))
                {
                    comboBox_search_modules_id.Items.Add(new ABComboBoxItem(a.modules_id.ToString(), a.modules_name));
                }
            }
            comboBox_search_modules_id.SelectedIndex = -1;

            comboBox_search_modules_id_SelectedIndexChanged(sender, e);
        }

        private void comboBox_search_modules_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadView();
        }


        #region filters

        private void UnsetFilter()
        {
            IsBindingSourceLoading = true;
            textBox_filter_settings_id.Text = "";
            textBox_filter_name.Text = "";
            IsBindingSourceLoading = false;
            SetFilter();
        }

        private void SetFilter()
        {
            try
            {
                string filter_s = string.Empty;
                if (textBox_filter_settings_id.Text.CompareTo(string.Empty) != 0)
                {
                    try
                    {
                        int settings_idf = Convert.ToInt32(textBox_filter_settings_id.Text);
                        if (filter_s.CompareTo(string.Empty) != 0)
                            filter_s += " AND ";
                        filter_s +=
                                "settings_id = " + settings_idf;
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
                vSettingsBindingSource.Filter = filter_s;
            }
            catch { }
        }

        private void textBox_filter_name_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void textBox_filter_settings_id_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        #endregion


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
                    ((set_settings)set_settingsBindingSource.Current).modules_id = Convert.ToInt32(((ABComboBoxItem)comboBox_search_modules_id.SelectedItem).Id); ;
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
                r.user = (r.users_id != null ? (usersgroupsmodel.Users.List(x => x.users_id == r.users_id).FirstOrDefault() != null ? usersgroupsmodel.Users.List(x => x.users_id == r.users_id).FirstOrDefault().users_username + " (" + r.users_id + ")" : "/") : "/");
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
                if(((set_settingsvalues)ret).users_id != null)
                {
                    radioButton_tabValues_users.Checked = true;
                    ABComboBoxItem.SelectItemById(comboBox_tabValues_users, ((set_settingsvalues)ret).users_id);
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
                ((set_settingsvalues)item).users_id = Convert.ToInt32(((ABComboBoxItem)comboBox_tabValues_users.SelectedItem).Id);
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
