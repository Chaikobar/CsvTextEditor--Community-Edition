### 

### Changes for the "Community Edition" Release







###### "**ReadMe.md**"



Change/add new Title to:  



"# CsvTextEditor Community Edition (Init-Release v1)"



\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **SolutionAssemblyInfo.cs**



**updated:**

\[assembly: AssemblyCompany("WildGums")]

\[assembly: AssemblyCopyright("Copyright © WildGums 2016 - 2017")]

\[assembly: AssemblyTrademark("")]

\[assembly: AssemblyCulture("")]



\[assembly: AssemblyVersion("1.0")]

\[assembly: AssemblyInformationalVersion("1.0, Nightly, Released on 2013-09-01 13:32")]



**to:**



\[assembly: AssemblyCompany("WildGums | Chaikobar")]

\[assembly: AssemblyCopyright("Copyright © WildGums 2016 - 2017 | Copyright © Chaikobar 2027 (modifications)")]

\[assembly: AssemblyTrademark("")]

\[assembly: AssemblyCulture("")]



\[assembly: AssemblyVersion("1.0")]

\[assembly: AssemblyInformationalVersion("1.0, Community-Edition, Released on 2026-12-13 02:32")]





\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **App.xaml**



**Change the Theme Color**:



<SolidColorBrush x:Key="AccentColorBrush" Color="#19B493" />



**to**:



<SolidColorBrush x:Key="AccentColorBrush" Color="#0097A7" />      # \*(Eye-friendly deep cyan-turquoise blue)\*





**App.xaml.cs, SettingsViewModel.cs and SettingsWindow.xaml expanded to**

**JsonLanguageService and ImportLanguageFile compatibility**



\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### "**Constants.cs**"



added new Strings:



&#x20;               public static readonly ImmutableArray<string> AvailableThemeBaseColors = ImmutableArray.Create(

&#x20;                   "System",

&#x20;                   "Light",

&#x20;                   "Dark"

&#x20;               );



&#x20;               public const string LanguageCode = "General.LanguageCode";

&#x20;               public const string LanguageCodeDefaultValue = "System";





\-------------------------------------------------------------------------------------------------------------------





Changed Strings to disable Analytics telemetry:



&#x20;               public const string EnableAnalytics = "General.EnableAnalytics";

&#x20;               public const bool EnableAnalyticsDefaultValue = true -to-> false;





\-------------------------------------------------------------------------------------------------------------------





**Changes UpdateChannel**: (and deleted one of the 3 update channels for a later implemented update checker.)





&#x20;           public static class AutomaticUpdates

&#x20;           {

&#x20;               public const bool CheckForUpdatesDefaultValue = true;



&#x20;               public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(

&#x20;                   new UpdateChannel("Stable", "https://downloads.wildgums.com/csvtexteditor/stable"),

&#x20;                   new UpdateChannel("Beta", "https://downloads.wildgums.com/csvtexteditor/beta"),

&#x20;                   new UpdateChannel("Alpha", "https://downloads.wildgums.com/csvtexteditor/alpha")

&#x20;               );



**to**:



&#x20;           public static class AutomaticUpdates

&#x20;           {

&#x20;               public const bool CheckForUpdatesDefaultValue = true;



&#x20;               public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(

&#x20;                   new UpdateChannel("Stable", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition"),

&#x20;                   new UpdateChannel("Beta", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition")

&#x20;               );





\-------------------------------------------------------------------------------------------------------------------





**Added an option to choose between “Dark”, “Light”, or "system Settings"**





&#x20; public static class Settings

&#x20;   {

&#x20;       public static class Application

&#x20;       {

&#x20;           public static class General

&#x20;           {

&#x20;               public const string EnableAnalytics = "General.EnableAnalytics";

&#x20;               public const bool EnableAnalyticsDefaultValue = true;



&#x20;               public const string ThemeBaseColor = "General.ThemeBaseColor";

&#x20;               public const string ThemeBaseColorDefaultValue = "Light";

&#x20;           }



&#x20;           public static class AutomaticUpdates

&#x20;           {

&#x20;               public const bool CheckForUpdatesDefaultValue = true;



&#x20;               public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(

&#x20;                   new UpdateChannel("Stable", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition"),

&#x20;                   new UpdateChannel("Beta", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition")

&#x20;               );



&#x20;               public static readonly UpdateChannel DefaultChannel = AvailableChannels\[0];

&#x20;           }

&#x20;       }

&#x20;   }"



**Changed to:**





&#x20;   public static class Settings

&#x20;   {

&#x20;       public static class Application

&#x20;       {

&#x20;           public static class General

&#x20;           {

&#x20;               public const string EnableAnalytics = "General.EnableAnalytics";

&#x20;               public const bool EnableAnalyticsDefaultValue = false;



&#x20;               public const string ThemeBaseColor = "General.ThemeBaseColor";

&#x20;               public const string ThemeBaseColorDefaultValue = "System";



&#x20;               public static readonly ImmutableArray<string> AvailableThemeBaseColors = ImmutableArray.Create(

&#x20;                   "System",

&#x20;                   "Light",

&#x20;                   "Dark"

&#x20;               );

&#x20;           }



&#x20;           public static class AutomaticUpdates

&#x20;           {

&#x20;               public const bool CheckForUpdatesDefaultValue = true;



&#x20;               public static readonly ImmutableArray<UpdateChannel> AvailableChannels = ImmutableArray.Create(

&#x20;                   new UpdateChannel("Stable", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition"),

&#x20;                   new UpdateChannel("Beta", "https://github.com/Chaikobar/CsvTextEditor--Community-Edition")

&#x20;               );



&#x20;               public static readonly UpdateChannel DefaultChannel = AvailableChannels\[0];

&#x20;           }

&#x20;       }

&#x20;   }







\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **App.xaml.cs**





**Added lines**:



&#x20;   using Microsoft.Win32;

&#x20;   using Orc.Theming;





\-------------------------------------------------------------------------------------------------------------------





&#x09;protected override async void OnStartup(StartupEventArgs e)

&#x20;       {

&#x20;           base.OnStartup(e);



&#x20;           var serviceProvider = IoCContainer.ServiceProvider;



&#x20;           var configurationService = serviceProvider.GetRequiredService<IConfigurationService>();

&#x20;           await configurationService.LoadAsync();



&#x20;           serviceProvider.CreateTypesThatMustBeConstructedAtStartup();



&#x20;           var languageService = serviceProvider.GetRequiredService<ILanguageService>();



&#x20;           // Note: it's best to use .CurrentUICulture in actual apps since it will use the preferred language

&#x20;           // of the user. But in order to demo multilingual features for devs (who mostly have en-US as .CurrentUICulture),

&#x20;           // we use .CurrentCulture for the sake of the demo

&#x20;           languageService.PreferredCulture = CultureInfo.CurrentCulture;

&#x20;           languageService.FallbackCulture = new CultureInfo("en-US");



&#x20;           var shellService = serviceProvider.GetRequiredService<IShellService>();

&#x20;           await shellService.CreateAsync<ShellWindow>();

&#x20;       }



to:



protected override async void OnStartup(StartupEventArgs e)

&#x20;       {

&#x20;           base.OnStartup(e);



&#x20;           var serviceProvider = IoCContainer.ServiceProvider;



&#x20;           var configurationService = serviceProvider.GetRequiredService<IConfigurationService>();

&#x20;           await configurationService.LoadAsync();



&#x20;           var configuredTheme = configurationService.GetRoamingValue(

&#x20;               Settings.Application.General.ThemeBaseColor,

&#x20;               Settings.Application.General.ThemeBaseColorDefaultValue);

&#x20;           ApplyConfiguredTheme(configuredTheme);



&#x20;           serviceProvider.CreateTypesThatMustBeConstructedAtStartup();



&#x20;           var languageService = serviceProvider.GetRequiredService<ILanguageService>();



&#x20;           // Note: it's best to use .CurrentUICulture in actual apps since it will use the preferred language

&#x20;           // of the user. But in order to demo multilingual features for devs (who mostly have en-US as .CurrentUICulture),

&#x20;           // we use .CurrentCulture for the sake of the demo

&#x20;           languageService.PreferredCulture = CultureInfo.CurrentCulture;

&#x20;           languageService.FallbackCulture = new CultureInfo("en-US");



&#x20;           var shellService = serviceProvider.GetRequiredService<IShellService>();

&#x20;           await shellService.CreateAsync<ShellWindow>();

&#x20;       }

&#x20;       

&#x20;       public static void ApplyConfiguredTheme(string configuredTheme)

&#x20;       {

&#x20;           var effectiveTheme = configuredTheme;



&#x20;           if (string.Equals(configuredTheme, "System", StringComparison.OrdinalIgnoreCase))

&#x20;           {

&#x20;               using var key = Registry.CurrentUser.OpenSubKey(@"Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");

&#x20;               var value = key?.GetValue("AppsUseLightTheme");

&#x20;               effectiveTheme = (value is int intValue \&\& intValue == 0) ? "Dark" : "Light";

&#x20;           }



&#x20;               ThemeManager.Current.SynchronizeTheme();

&#x20;               ControlzEx.Theming.ThemeManager.Current.ChangeThemeBaseColor(Current, effectiveTheme);

&#x20;       }





\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **SettingsViewModel.cs**



**Changes for adding BaseColor and enable the default settings to "System" Color theme**





&#x20;       protected override async Task<bool> SaveAsync()

&#x20;       {

&#x20;           \_updateService.IsCheckForUpdatesEnabled = CheckForUpdates;

&#x20;           \_updateService.CurrentChannel = UpdateChannel;



&#x20;           \_configurationService.SetRoamingValue(Configuration.CustomEditor, CustomEditor);

&#x20;           \_configurationService.SetRoamingValue(Configuration.AutoSaveEditor, AutoSaveEditor);



&#x20;           return await base.SaveAsync();



**to**:



&#x20;       protected override async Task<bool> SaveAsync()

&#x20;       {

&#x20;           \_updateService.IsCheckForUpdatesEnabled = CheckForUpdates;

&#x20;           \_updateService.CurrentChannel = UpdateChannel;



&#x20;           \_configurationService.SetRoamingValue(Settings.Application.General.ThemeBaseColor, ThemeBaseColor);

&#x20;           App.ApplyConfiguredTheme(ThemeBaseColor);



&#x20;           \_configurationService.SetRoamingValue(Configuration.CustomEditor, CustomEditor);

&#x20;           \_configurationService.SetRoamingValue(Configuration.AutoSaveEditor, AutoSaveEditor);



&#x20;           return await base.SaveAsync();





\-------------------------------------------------------------------------------------------------------------------





&#x20;           Title = "Settings";

&#x20;       }



&#x20;       public bool IsUpdateSystemAvailable { get; private set; }

&#x20;       public bool CheckForUpdates { get; set; }

&#x20;       public bool AutoSaveEditor { get; set; }

&#x20;       public string CustomEditor { get; private set; }

&#x20;       public List<UpdateChannel> AvailableUpdateChannels { get; private set; }

&#x20;       public UpdateChannel UpdateChannel { get; set; }



&#x20;       public Command OpenApplicationDataDirectory { get; private set; }



&#x20;       private void OnOpenApplicationDataDirectoryExecute()

&#x20;       {

&#x20;           \_manageAppDataService.OpenApplicationDataDirectory(Catel.IO.ApplicationDataTarget.UserRoaming);

&#x20;       }



**to**:



&#x20;           Title = "Settings";

&#x20;       }



&#x20;       public bool IsUpdateSystemAvailable { get; private set; }

&#x20;       public bool CheckForUpdates { get; set; }

&#x20;       public bool AutoSaveEditor { get; set; }

&#x20;       public string CustomEditor { get; private set; }

&#x20;       public List<UpdateChannel> AvailableUpdateChannels { get; private set; }

&#x20;       public UpdateChannel UpdateChannel { get; set; }



&#x20;       public List<string> AvailableThemeBaseColors { get; private set; }

&#x20;       public string ThemeBaseColor { get; set; }



&#x20;       public Command OpenApplicationDataDirectory { get; private set; }



&#x20;       private void OnOpenApplicationDataDirectoryExecute()

&#x20;       {

&#x20;           \_manageAppDataService.OpenApplicationDataDirectory(Catel.IO.ApplicationDataTarget.UserRoaming);

&#x20;       }







**App.xaml.cs, SettingsViewModel.cs and SettingsWindow.xaml expanded to**

**JsonLanguageService and ImportLanguageFile compatibility**





\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **SettingsWindow.xaml**



**New GroupBox added and set to "0" to first Position and under it the other Groupbox Entries (resorted)**





**added Groupbox** "0":



<GroupBox Grid.Row="0" Header="Appearance">

&#x20;           <orccontrols:StackGrid>

&#x20;               <Grid.RowDefinitions>

&#x20;                   <RowDefinition Height="Auto" />

&#x20;               </Grid.RowDefinitions>



&#x20;               <Grid.ColumnDefinitions>

&#x20;                   <ColumnDefinition Width="Auto" />

&#x20;                   <ColumnDefinition Width="\*" MinWidth="300" />

&#x20;               </Grid.ColumnDefinitions>



&#x20;               <Label Content="Theme" />

&#x20;               <ComboBox ItemsSource="{Binding AvailableThemeBaseColors}" SelectedItem="{Binding ThemeBaseColor}" />

&#x20;           </orccontrols:StackGrid>

&#x20;       </GroupBox>





**App.xaml.cs, SettingsViewModel.cs and SettingsWindow.xaml expanded to** 

**JsonLanguageService and ImportLanguageFile compatibility**





\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **MainView.xaml**



**set the Background \& Foreground parameters**



&#x20;   <csvTextEditor:CsvTextEditorControl x:Name="CsvTextEditor"

&#x20;       <xamlbehaviors:Interaction.Behaviors>



**to**:



&#x20;   <csvTextEditor:CsvTextEditorControl x:Name="CsvTextEditor"

&#x20;                                       Background="{DynamicResource Orc.Brushes.Control.Background}"

&#x20;                                       Foreground="{DynamicResource Orc.Brushes.Control.Foreground}">

&#x20;       <xamlbehaviors:Interaction.Behaviors>







**enhanced and renewed that later to**:



&#x20;   <csvTextEditor:CsvTextEditorControl x:Name="CsvTextEditor">

&#x20;       <csvTextEditor:CsvTextEditorControl.Style>

&#x20;           <Style TargetType="{x:Type csvTextEditor:CsvTextEditorControl}">

&#x20;               <Setter Property="Background" Value="#FFFFFF" />

&#x20;               <Setter Property="Foreground" Value="#1E1E1E" />

&#x20;               <Style.Triggers>

&#x20;                   <DataTrigger Binding="{Binding Source={x:Static Application.Current}, Path=Resources\[Orc.Colors.ThemeBaseColor]}" Value="Dark">

&#x20;                       <Setter Property="Background" Value="#1F1F1F" />

&#x20;                       <Setter Property="Foreground" Value="#E8EAED" />

&#x20;                   </DataTrigger>

&#x20;               </Style.Triggers>

&#x20;           </Style>

&#x20;       </csvTextEditor:CsvTextEditorControl.Style>



&#x20;       <xamlbehaviors:Interaction.Behaviors>

&#x20;           <behaviors:ExternalFileDragDropBehavior/>

&#x20;       </xamlbehaviors:Interaction.Behaviors>

&#x20;   </csvTextEditor:CsvTextEditorControl>

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





###### **AssemblyInfo.cs**



**Name changes**: 



\[assembly: AssemblyTitle("Csv Text Editor")]

\[assembly: AssemblyProduct("Csv Text Editor")]

\[assembly: AssemblyDescription("Csv Text Editor")]

\[assembly: NeutralResourcesLanguage("en-US")]



**to**:



\[assembly: AssemblyTitle("Csv Text Editor CE")]

\[assembly: AssemblyProduct("Csv Text Editor Community Edition")]

\[assembly: AssemblyDescription("Csv Text Editor Community Edition")]

\[assembly: NeutralResourcesLanguage("en-US")]





\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

===================================================================================================================

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





#### **Select language Feature:**



Created the Folder "Languages" in %ROOT% \[CsvTextEditor--Community-Edition]/src/CsvTextEditor/

to add an 'select Language feature'



Create Basic Integration lang\*.json:

&#x09;		  en-US.json

&#x09;		  de-DE.json





\-------------------------------------------------------------------------------------------------------------------





###### **Multi-Language Support** (catel:LanguageBinding)



**Replaced hardcoded English UI strings in**:

&#x20;

WindowCommandsView.xaml

StatusBarView.xaml

OpenFileView.xaml

RecentlyUsedItemsView.xaml

RibbonView.xaml

SettingsWindow.xaml



with catel:LanguageBinding keys, mapped to bundled and external .json language files (Languages/\*.json).





**Extracted \& Mapped String Keys**



Window \& Status Bar (WindowCommandsView.xaml, StatusBarView.xaml)

• Window\_SwitchToDarkMode — "Switch to dark mode"

• Window\_SwitchToLightMode — "Switch to light mode"

• StatusBar\_Line — "Line "

• StatusBar\_Column — "Column "

• StatusBar\_UpdateInstalled — "Update is installed, restart to enable new features"

Backstage \& File Views (OpenFileView.xaml, RecentlyUsedItemsView.xaml, RibbonView.xaml)

• Backstage\_File — "File"

• Backstage\_Open — "Open"

• Backstage\_OpenEllipsis — "Open..."

• Backstage\_Save — "Save"

• Backstage\_SaveAs — "Save As"

• Backstage\_RecentDocuments — "Recent documents"

• Backstage\_Computer — "Computer"

• Backstage\_OpenInExplorer — "Open in explorer"

Main Ribbon (RibbonView.xaml)

• Ribbon\_Tab\_View — "View"

• Ribbon\_Group\_File — "File"

• Ribbon\_OpenInEditor — "Open in editor"

• Ribbon\_Excel — "Excel"

• Ribbon\_Group\_Edit — "Edit"

• Ribbon\_Copy — "Copy"

• Ribbon\_Cut — "Cut"

• Ribbon\_Paste — "Paste"

• Ribbon\_Undo — "Undo"

• Ribbon\_Redo — "Redo"

• Ribbon\_FindAndReplace — "Find and replace"

• Ribbon\_QuoteColumn — "Quote column"

• Ribbon\_QuickFormat — "Quick Format"

• Ribbon\_RemoveBlankLines — "Remove blank lines"

• Ribbon\_RemoveDuplicateLines — "Remove duplicate lines"

• Ribbon\_TrimWhitespaces — "Trim whitespaces"

• Ribbon\_Group\_Settings — "Settings"

• Ribbon\_Settings — "Settings"

• Ribbon\_Shortcuts — "Shortcuts"

• Ribbon\_Group\_Highlight — "Highlight"

• Ribbon\_Group\_Statistic — "Statistic"

Settings Window (SettingsWindow.xaml)

• Settings\_Title — "Settings"

• Settings\_Group\_Appearance — "Appearance"

• Settings\_Theme — "Theme"

• Settings\_Language — "Language"

• Settings\_ImportLanguage — "Import language file..."

• Settings\_ImportHint — "Want to help others? Submit your translated JSON file as a pull request on GitHub!"

• Settings\_RestartRequired — "Please restart the application to apply all language changes."

• Settings\_Group\_Updates — "Automatic updates"

• Settings\_UpdatesUnavailable — "Automatic updates are currently not available for this installation. Please contact support if you would like to receive automatic updates of this product."

• Settings\_AutoInstallUpdates — "Automatically install new updates"

• Settings\_UpdateChannel — "Update channel"

• Settings\_Group\_UserData — "User data options"

• Settings\_OpenDataDir — "Open data directory..."

• Settings\_BackupUserData — "Create user data backup"

• Settings\_Group\_Editor — "Editor options"

• Settings\_PickEditor — "Pick Editor..."

• Settings\_AutoSave — "Auto save every minute"





All UI strings are consolidated into a single language file. 

You can export and edit this file to create your own translation, or import an existing one.

The language file must be in .json format and follow standard locale naming conventions 

(e.g., en-US.json or it-IT.json for Italian). 

To get started, you can use the en-US.json file located in 

"%ROOT%/src/CsvTextEditor/Languages" as a template.



**How to apply a Translation:**



• Via the app: Use the Import button in the Options menu to load your .json file.

• Manually: Copy the file into %APPDATA%\\CsvTextEditor\\Language 

(which points to AppData\\Roaming\\CsvTextEditor\\Language). 

The application will detect it automatically.



If you create a new translation, please consider submitting a Pull Request to this repository on GitHub. 

This will help other users run CsvTextEditor in their own language!





\-------------------------------------------------------------------------------------------------------------------





###### **Created .cs file "JsonLanguageService.cs" in**: 



%ROOT%\[CsvTextEditor--Community-Edition]/src/CsvTextEditor/Services



**This script file ensures that the language selection function locates all \*.json language files stored in the** 

**directories:**  



&#x09;     "%ROOT%/src/CsvTextEditor/Services"        or

&#x09;     "\[WindowsPartition | Default C:\\]Users\\%UserName%\\AppData\\Roaming"  or shortly "%APPDATA%"



(For all integrated supported languages or your own translations)





\-------------------------------------------------------------------------------------------------------------------





###### **.csproj**



ItemGroup added: 



&#x20; <ItemGroup>

&#x20;   <EmbeddedResource Include="Languages\\\*.json" />

&#x20; </ItemGroup>



\-------------------------------------------------------------------------------------------------------------------





Created first state language database for main V1 Init-Release:



en-US.json

de-DE.json



can expanded at any time (Import file function)



\-------------------------------------------------------------------------------------------------------------------

\-------------------------------------------------------------------------------------------------------------------

\-------------------------------------------------------------------------------------------------------------------

\-------------------------------------------------------------------------------------------------------------------

\-------------------------------------------------------------------------------------------------------------------

\-------------------------------------------------------------------------------------------------------------------





















