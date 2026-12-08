

namespace My
{
    [global::System.Runtime.CompilerServices.CompilerGenerated()]
    [global::System.CodeDom.Compiler.GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "14.0.0.0")]
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Advanced)]
    internal sealed partial class MySettings : global::System.Configuration.ApplicationSettingsBase
    {
        private static MySettings defaultInstance = (MySettings)global::System.Configuration.ApplicationSettingsBase.Synchronized(new MySettings());

        /* TODO ERROR: Skipped IfDirectiveTrivia *//* TODO ERROR: Skipped DisabledTextTrivia *//* TODO ERROR: Skipped EndIfDirectiveTrivia */
        public static MySettings Default
        {
            get
            {

                /* TODO ERROR: Skipped IfDirectiveTrivia *//* TODO ERROR: Skipped DisabledTextTrivia *//* TODO ERROR: Skipped EndIfDirectiveTrivia */
                return defaultInstance;
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("SXGW")]
        public string SG_ServerName
        {
            get
            {
                return System.Convert.ToString(this["SG_ServerName"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("SaxsGW")]
        public string SG_DatabaseName
        {
            get
            {
                return System.Convert.ToString(this["SG_DatabaseName"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("sa")]
        public string SG_Account
        {
            get
            {
                return System.Convert.ToString(this["SG_Account"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("sa")]
        public string SG_Password
        {
            get
            {
                return System.Convert.ToString(this["SG_Password"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("120")]
        public string SG_ConnectionTimeout
        {
            get
            {
                return System.Convert.ToString(this["SG_ConnectionTimeout"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("120")]
        public int SG_CommandTimeout
        {
            get
            {
                return System.Convert.ToInt32(this["SG_CommandTimeout"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("dellpc7")]
        public string CD_ServerName
        {
            get
            {
                return System.Convert.ToString(this["CD_ServerName"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("container_yokohama")]
        public string CD_DatabaseName
        {
            get
            {
                return System.Convert.ToString(this["CD_DatabaseName"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("sa")]
        public string CD_Account
        {
            get
            {
                return System.Convert.ToString(this["CD_Account"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("sa")]
        public string CD_Password
        {
            get
            {
                return System.Convert.ToString(this["CD_Password"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("120")]
        public string CD_ConnectionTimeout
        {
            get
            {
                return System.Convert.ToString(this["CD_ConnectionTimeout"]);
            }
        }

        [global::System.Configuration.ApplicationScopedSetting()]
        [global::System.Diagnostics.DebuggerNonUserCode()]
        [global::System.Configuration.DefaultSettingValue("120")]
        public string CD_CommandTimeout
        {
            get
            {
                return System.Convert.ToString(this["CD_CommandTimeout"]);
            }
        }
    }
}

namespace My
{
    [global::Microsoft.VisualBasic.HideModuleName()]
    [global::System.Diagnostics.DebuggerNonUserCode()]
    [global::System.Runtime.CompilerServices.CompilerGenerated()]
    internal static class MySettingsProperty
    {
        [global::System.ComponentModel.Design.HelpKeyword("My.Settings")]
        internal static global::My.MySettings Settings
        {
            get
            {
                return global::My.MySettings.Default;
            }
        }
    }
}

