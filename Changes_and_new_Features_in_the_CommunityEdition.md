
### **Changes for the "Community Edition" Release**



##### "**ReadMe.md**"

**Change/add new Title to**:  

```
"# CsvTextEditor Community Edition (Init-Release v1)"
```

___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **SolutionAssemblyInfo.cs**

**updated**:
```
[assembly: AssemblyCompany("WildGums")]
[assembly: AssemblyCopyright("Copyright © WildGums 2016 - 2017")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

[assembly: AssemblyVersion("1.0")]
[assembly: AssemblyInformationalVersion("1.0, Nightly, Released on 2013-09-01 13:32")]
```

**to**:

```
[assembly: AssemblyCompany("WildGums | Chaikobar")]
[assembly: AssemblyCopyright("Copyright © WildGums 2016 - 2017 | Copyright © Chaikobar 2027 (modifications)")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

[assembly: AssemblyVersion("1.0")]
[assembly: AssemblyInformationalVersion("1.0, Community-Edition, Released on 2026-12-13 02:32")]
```


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **App.xaml**

**Change the Theme Color**:

```
<SolidColorBrush x:Key="AccentColorBrush" Color="#19B493" />
```

**to**:

`<SolidColorBrush x:Key="AccentColorBrush" Color="#0097A7" />`      # **(Eye-friendly deep cyan-turquoise blue)**


App.xaml.cs, SettingsViewModel.cs and SettingsWindow.xaml expanded to
JsonLanguageService and ImportLanguageFile compatibility


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### "**Constants.cs**"

**added new Strings**:

```
                public static readonly ImmutableArray<string> AvailableThemeBaseColors = ImmutableArray.Create(
                    "System",
                    "Light",
                    "Dark"
                );

                public const string LanguageCode = "General.LanguageCode";
                public const string LanguageCodeDefaultValue = "System";
```


-------------------------------------------------------------------------------------------------------------------


**Changed Strings to disable Analytics telemetry**:

```
                public const string EnableAnalytics = "General.EnableAnalytics";
                public const bool EnableAnalyticsDefaultValue = true -to-> false;
```


-------------------------------------------------------------------------------------------------------------------


**Changes UpdateChannel**: (and deleted one of the 3 update channels for a later implemented update checker.)


```
            public static class AutomaticUpdates
            {
                public const bool CheckForUpdatesDefaultValue = true;

                public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(
                    new UpdateChannel("Stable", "https://downloads.wildgums.com/csvtexteditor/stable"),
                    new UpdateChannel("Beta", "https://downloads.wildgums.com/csvtexteditor/beta"),
                    new UpdateChannel("Alpha", "https://downloads.wildgums.com/csvtexteditor/alpha")
                );
```

**to**:

```
            public static class AutomaticUpdates
            {
                public const bool CheckForUpdatesDefaultValue = true;

                public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(
                    new UpdateChannel("Stable", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition"),
                    new UpdateChannel("Beta", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition")
                );
```


-------------------------------------------------------------------------------------------------------------------


**Added an option to choose between “Dark”, “Light”, or "system Settings"**


```
  public static class Settings
    {
        public static class Application
        {
            public static class General
            {
                public const string EnableAnalytics = "General.EnableAnalytics";
                public const bool EnableAnalyticsDefaultValue = true;

                public const string ThemeBaseColor = "General.ThemeBaseColor";
                public const string ThemeBaseColorDefaultValue = "Light";
            }

            public static class AutomaticUpdates
            {
                public const bool CheckForUpdatesDefaultValue = true;

                public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(
                    new UpdateChannel("Stable", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition"),
                    new UpdateChannel("Beta", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition")
                );

                public static readonly UpdateChannel DefaultChannel = AvailableChannels[0];
            }
        }
    }"
```

**Changed to**:

```
    public static class Settings
    {
        public static class Application
        {
            public static class General
            {
                public const string EnableAnalytics = "General.EnableAnalytics";
                public const bool EnableAnalyticsDefaultValue = false;

                public const string ThemeBaseColor = "General.ThemeBaseColor";
                public const string ThemeBaseColorDefaultValue = "System";

                public static readonly ImmutableArray<string> AvailableThemeBaseColors = ImmutableArray.Create(
                    "System",
                    "Light",
                    "Dark"
                );
            }

            public static class AutomaticUpdates
            {
                public const bool CheckForUpdatesDefaultValue = true;

                public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(
                    new UpdateChannel("Stable", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition"),
                    new UpdateChannel("Beta", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition")
                );

                public static readonly UpdateChannel DefaultChannel = AvailableChannels[0];
            }
        }
    }
```


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **App.xaml.cs**


**Added lines**:

```
    using Microsoft.Win32;
    using Orc.Theming;
```


-------------------------------------------------------------------------------------------------------------------


```
	protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceProvider = IoCContainer.ServiceProvider;

            var configurationService = serviceProvider.GetRequiredService<IConfigurationService>();
            await configurationService.LoadAsync();

            serviceProvider.CreateTypesThatMustBeConstructedAtStartup();

            var languageService = serviceProvider.GetRequiredService<ILanguageService>();

            // Note: it's best to use .CurrentUICulture in actual apps since it will use the preferred language
            // of the user. But in order to demo multilingual features for devs (who mostly have en-US as .CurrentUICulture),
            // we use .CurrentCulture for the sake of the demo
            languageService.PreferredCulture = CultureInfo.CurrentCulture;
            languageService.FallbackCulture = new CultureInfo("en-US");

            var shellService = serviceProvider.GetRequiredService<IShellService>();
            await shellService.CreateAsync<ShellWindow>();
        }
```

**to**:

```
protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceProvider = IoCContainer.ServiceProvider;

            var configurationService = serviceProvider.GetRequiredService<IConfigurationService>();
            await configurationService.LoadAsync();

            var configuredTheme = configurationService.GetRoamingValue(
                Settings.Application.General.ThemeBaseColor,
                Settings.Application.General.ThemeBaseColorDefaultValue);
            ApplyConfiguredTheme(configuredTheme);

            serviceProvider.CreateTypesThatMustBeConstructedAtStartup();

            var languageService = serviceProvider.GetRequiredService<ILanguageService>();

            // Note: it's best to use .CurrentUICulture in actual apps since it will use the preferred language
            // of the user. But in order to demo multilingual features for devs (who mostly have en-US as .CurrentUICulture),
            // we use .CurrentCulture for the sake of the demo
            languageService.PreferredCulture = CultureInfo.CurrentCulture;
            languageService.FallbackCulture = new CultureInfo("en-US");

            var shellService = serviceProvider.GetRequiredService<IShellService>();
            await shellService.CreateAsync<ShellWindow>();
        }
        
        public static void ApplyConfiguredTheme(string configuredTheme)
        {
            var effectiveTheme = configuredTheme;

            if (string.Equals(configuredTheme, "System", StringComparison.OrdinalIgnoreCase))
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                var value = key?.GetValue("AppsUseLightTheme");
                effectiveTheme = (value is int intValue && intValue == 0) ? "Dark" : "Light";
            }

                ThemeManager.Current.SynchronizeTheme();
                ControlzEx.Theming.ThemeManager.Current.ChangeThemeBaseColor(Current, effectiveTheme);
        }
```


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **SettingsViewModel.cs**

**Changes for adding BaseColor and enable the default settings to "System" Color theme**


```
        protected override async Task<bool> SaveAsync()
        {
            _updateService.IsCheckForUpdatesEnabled = CheckForUpdates;
            _updateService.CurrentChannel = UpdateChannel;

            _configurationService.SetRoamingValue(Configuration.CustomEditor, CustomEditor);
            _configurationService.SetRoamingValue(Configuration.AutoSaveEditor, AutoSaveEditor);

            return await base.SaveAsync();
```

**to**:

```
        protected override async Task<bool> SaveAsync()
        {
            _updateService.IsCheckForUpdatesEnabled = CheckForUpdates;
            _updateService.CurrentChannel = UpdateChannel;

            _configurationService.SetRoamingValue(Settings.Application.General.ThemeBaseColor, ThemeBaseColor);
            App.ApplyConfiguredTheme(ThemeBaseColor);

            _configurationService.SetRoamingValue(Configuration.CustomEditor, CustomEditor);
            _configurationService.SetRoamingValue(Configuration.AutoSaveEditor, AutoSaveEditor);

            return await base.SaveAsync();
```


-------------------------------------------------------------------------------------------------------------------


```
            Title = "Settings";
        }

        public bool IsUpdateSystemAvailable { get; private set; }
        public bool CheckForUpdates { get; set; }
        public bool AutoSaveEditor { get; set; }
        public string CustomEditor { get; private set; }
        public List<UpdateChannel> AvailableUpdateChannels { get; private set; }
        public UpdateChannel UpdateChannel { get; set; }

        public Command OpenApplicationDataDirectory { get; private set; }

        private void OnOpenApplicationDataDirectoryExecute()
        {
            _manageAppDataService.OpenApplicationDataDirectory(Catel.IO.ApplicationDataTarget.UserRoaming);
        }
```

**to**:

```
            Title = "Settings";
        }

        public bool IsUpdateSystemAvailable { get; private set; }
        public bool CheckForUpdates { get; set; }
        public bool AutoSaveEditor { get; set; }
        public string CustomEditor { get; private set; }
        public List<UpdateChannel> AvailableUpdateChannels { get; private set; }
        public UpdateChannel UpdateChannel { get; set; }

        public List<string> AvailableThemeBaseColors { get; private set; }
        public string ThemeBaseColor { get; set; }

        public Command OpenApplicationDataDirectory { get; private set; }

        private void OnOpenApplicationDataDirectoryExecute()
        {
            _manageAppDataService.OpenApplicationDataDirectory(Catel.IO.ApplicationDataTarget.UserRoaming);
        }
```


App.xaml.cs, SettingsViewModel.cs and SettingsWindow.xaml expanded to
JsonLanguageService and ImportLanguageFile compatibility


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **SettingsWindow.xaml**

New GroupBox added and set to "0" to first Position and under it the other Groupbox Entries (resorted)


**added Groupbox "0"**:

```
<GroupBox Grid.Row="0" Header="Appearance">
            <orccontrols:StackGrid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto" />
                </Grid.RowDefinitions>

                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="Auto" />
                    <ColumnDefinition Width="*" MinWidth="300" />
                </Grid.ColumnDefinitions>

                <Label Content="Theme" />
                <ComboBox ItemsSource="{Binding AvailableThemeBaseColors}" SelectedItem="{Binding ThemeBaseColor}" />
            </orccontrols:StackGrid>
        </GroupBox>
```


App.xaml.cs, SettingsViewModel.cs and SettingsWindow.xaml expanded to 
JsonLanguageService and ImportLanguageFile compatibility


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________

##### **MainView.xaml**

**set the Background & Foreground parameters**

```
    <csvTextEditor:CsvTextEditorControl x:Name="CsvTextEditor"
        <xamlbehaviors:Interaction.Behaviors>
```

**to**:

```
    <csvTextEditor:CsvTextEditorControl x:Name="CsvTextEditor"
                                        Background="{DynamicResource Orc.Brushes.Control.Background}"
                                        Foreground="{DynamicResource Orc.Brushes.Control.Foreground}">
        <xamlbehaviors:Interaction.Behaviors>
```

**enhanced and renewed that later to**:

```
    <csvTextEditor:CsvTextEditorControl x:Name="CsvTextEditor">
        <csvTextEditor:CsvTextEditorControl.Style>
            <Style TargetType="{x:Type csvTextEditor:CsvTextEditorControl}">
                <Setter Property="Background" Value="#FFFFFF" />
                <Setter Property="Foreground" Value="#1E1E1E" />
                <Style.Triggers>
                    <DataTrigger Binding="{Binding Source={x:Static Application.Current}, Path=Resources[Orc.Colors.ThemeBaseColor]}" Value="Dark">
                        <Setter Property="Background" Value="#1F1F1F" />
                        <Setter Property="Foreground" Value="#E8EAED" />
                    </DataTrigger>
                </Style.Triggers>
            </Style>
        </csvTextEditor:CsvTextEditorControl.Style>

        <xamlbehaviors:Interaction.Behaviors>
            <behaviors:ExternalFileDragDropBehavior/>
        </xamlbehaviors:Interaction.Behaviors>
    </csvTextEditor:CsvTextEditorControl>
```

  
___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **AssemblyInfo.cs**

**Name changes**: 

```
[assembly: AssemblyTitle("Csv Text Editor")]
[assembly: AssemblyProduct("Csv Text Editor")]
[assembly: AssemblyDescription("Csv Text Editor")]
[assembly: NeutralResourcesLanguage("en-US")]
```

**to**:

```
[assembly: AssemblyTitle("Csv Text Editor CE")]
[assembly: AssemblyProduct("Csv Text Editor Community Edition")]
[assembly: AssemblyDescription("Csv Text Editor Community Edition")]
[assembly: NeutralResourcesLanguage("en-US")]
```


___________________________________________________________________________________________________________________
===================================================================================================================
___________________________________________________________________________________________________________________


##### **Select language Feature**:

Created the Folder "Languages" in %ROOT% [CsvTextEditor--Community-Edition]/src/CsvTextEditor/
to add an 'select Language feature'

Create Basic Integration lang*.json:
			  en-US.json
			  de-DE.json


-------------------------------------------------------------------------------------------------------------------


**Multi-Language Support** (catel:LanguageBinding)

**Replaced hardcoded English UI strings in**:
 
WindowCommandsView.xaml
StatusBarView.xaml
OpenFileView.xaml
RecentlyUsedItemsView.xaml
RibbonView.xaml
SettingsWindow.xaml

with catel:LanguageBinding keys, mapped to bundled and external .json language files (Languages/*.json).


**Extracted & Mapped String Keys**

Window & Status Bar (WindowCommandsView.xaml, StatusBarView.xaml)
• Window_SwitchToDarkMode — "Switch to dark mode"
• Window_SwitchToLightMode — "Switch to light mode"
• StatusBar_Line — "Line "
• StatusBar_Column — "Column "
• StatusBar_UpdateInstalled — "Update is installed, restart to enable new features"
Backstage & File Views (OpenFileView.xaml, RecentlyUsedItemsView.xaml, RibbonView.xaml)
• Backstage_File — "File"
• Backstage_Open — "Open"
• Backstage_OpenEllipsis — "Open..."
• Backstage_Save — "Save"
• Backstage_SaveAs — "Save As"
• Backstage_RecentDocuments — "Recent documents"
• Backstage_Computer — "Computer"
• Backstage_OpenInExplorer — "Open in explorer"
Main Ribbon (RibbonView.xaml)
• Ribbon_Tab_View — "View"
• Ribbon_Group_File — "File"
• Ribbon_OpenInEditor — "Open in editor"
• Ribbon_Excel — "Excel"
• Ribbon_Group_Edit — "Edit"
• Ribbon_Copy — "Copy"
• Ribbon_Cut — "Cut"
• Ribbon_Paste — "Paste"
• Ribbon_Undo — "Undo"
• Ribbon_Redo — "Redo"
• Ribbon_FindAndReplace — "Find and replace"
• Ribbon_QuoteColumn — "Quote column"
• Ribbon_QuickFormat — "Quick Format"
• Ribbon_RemoveBlankLines — "Remove blank lines"
• Ribbon_RemoveDuplicateLines — "Remove duplicate lines"
• Ribbon_TrimWhitespaces — "Trim whitespaces"
• Ribbon_Group_Settings — "Settings"
• Ribbon_Settings — "Settings"
• Ribbon_Shortcuts — "Shortcuts"
• Ribbon_Group_Highlight — "Highlight"
• Ribbon_Group_Statistic — "Statistic"
Settings Window (SettingsWindow.xaml)
• Settings_Title — "Settings"
• Settings_Group_Appearance — "Appearance"
• Settings_Theme — "Theme"
• Settings_Language — "Language"
• Settings_ImportLanguage — "Import language file..."
• Settings_ImportHint — "Want to help others? Submit your translated JSON file as a pull request on GitHub!"
• Settings_RestartRequired — "Please restart the application to apply all language changes."
• Settings_Group_Updates — "Automatic updates"
• Settings_UpdatesUnavailable — "Automatic updates are currently not available for this installation. Please contact support if you would like to receive automatic updates of this product."
• Settings_AutoInstallUpdates — "Automatically install new updates"
• Settings_UpdateChannel — "Update channel"
• Settings_Group_UserData — "User data options"
• Settings_OpenDataDir — "Open data directory..."
• Settings_BackupUserData — "Create user data backup"
• Settings_Group_Editor — "Editor options"
• Settings_PickEditor — "Pick Editor..."
• Settings_AutoSave — "Auto save every minute"


All UI strings are consolidated into a single language file. 
You can export and edit this file to create your own translation, or import an existing one.
The language file must be in .json format and follow standard locale naming conventions 
(e.g., en-US.json or it-IT.json for Italian). 
To get started, you can use the en-US.json file located in 
"%ROOT%/src/CsvTextEditor/Languages" as a template.

**How to apply a Translation**:

• Via the app: Use the Import button in the Options menu to load your .json file.
• Manually: Copy the file into %APPDATA%\CsvTextEditor\Language 
(which points to AppData\Roaming\CsvTextEditor\Language). 
The application will detect it automatically.

If you create a new translation, please consider submitting a Pull Request to this repository on GitHub. 
This will help other users run CsvTextEditor in their own language!


-------------------------------------------------------------------------------------------------------------------


##### **Created .cs file "JsonLanguageService.cs" in**: 

%ROOT%[CsvTextEditor--Community-Edition]/src/CsvTextEditor/Services

**This script file ensures that the language selection function locates all *.json language files stored in the 
directories**:  

  `"%ROOT%/src/CsvTextEditor/Services"`        or
	`"[WindowsPartition | Default C:\]Users\%UserName%\AppData\Roaming"  or shortly "%APPDATA%"`

(For all integrated supported languages or your own translations)


-------------------------------------------------------------------------------------------------------------------


##### **.csproj**

**ItemGroup added**: 

```
  <ItemGroup>
    <EmbeddedResource Include="Languages\*.json" />
  </ItemGroup>
```


-------------------------------------------------------------------------------------------------------------------


**Created first state language database for main V1 Init-Release**:

en-US.json
de-DE.json

can expanded at any time (Import file function)

-------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------



