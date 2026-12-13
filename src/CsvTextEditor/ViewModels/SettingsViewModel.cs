namespace CsvTextEditor.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Threading.Tasks;
    using Catel.Configuration;
    using Catel.MVVM;
    using Catel.Services;
    using CsvTextEditor.Services;
    using Orc.Squirrel;
    using Orchestra;

    public class SettingsViewModel : ViewModelBase
    {
        private readonly IConfigurationService _configurationService;
        private readonly IManageAppDataService _manageAppDataService;
        private readonly IUpdateService _updateService;
        private readonly IOpenFileService _openFileService;
        private readonly JsonLanguageService _jsonLanguageService;
        private readonly ILanguageService _languageService;
   
        public SettingsViewModel(IConfigurationService configurationService, 
            IManageAppDataService manageAppDataService, IUpdateService updateService, 
            IOpenFileService openFileService, JsonLanguageService jsonLanguageService,
            ILanguageService languageService, IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
            _configurationService = configurationService;
            _manageAppDataService = manageAppDataService;
            _updateService = updateService;
            _openFileService = openFileService;
            _jsonLanguageService = jsonLanguageService;
            _languageService = languageService;

            PickEditor = new TaskCommand(serviceProvider, PickEditorExecuteAsync);
            OpenApplicationDataDirectory = new Command(serviceProvider, OnOpenApplicationDataDirectoryExecute);
            BackupUserData = new TaskCommand(serviceProvider, OnBackupUserDataExecuteAsync);
            ImportLanguageFile = new TaskCommand(serviceProvider, OnImportLanguageFileExecuteAsync);

            Title = _languageService.GetString("Settings_Title") ?? "Settings";
        }

        public bool IsUpdateSystemAvailable { get; private set; }
        public bool CheckForUpdates { get; set; }
        public bool AutoSaveEditor { get; set; }
        public string CustomEditor { get; private set; }
        public List<UpdateChannel> AvailableUpdateChannels { get; private set; }
        public UpdateChannel UpdateChannel { get; set; }

        public List<string> AvailableThemeBaseColors { get; private set; }
        public string ThemeBaseColor { get; set; }

        public List<LanguageFileModel> AvailableLanguages { get; private set; }
        public LanguageFileModel SelectedLanguage { get; set; }

        public Command OpenApplicationDataDirectory { get; private set; }

        private void OnOpenApplicationDataDirectoryExecute()
        {
            _manageAppDataService.OpenApplicationDataDirectory(Catel.IO.ApplicationDataTarget.UserRoaming);
        }

        public TaskCommand PickEditor { get; private set; }

        private async Task PickEditorExecuteAsync()
        {
            var result = await _openFileService.DetermineFileAsync(new DetermineOpenFileContext
            {
                Filter = "Program Files (*.exe)|*exe",
                IsMultiSelect = false
            });

            if (result.Result)
            {
                CustomEditor = result.FileName;
            }       
        }

        public TaskCommand BackupUserData { get; private set; }

        private async Task OnBackupUserDataExecuteAsync()
        {
            await _manageAppDataService.BackupUserDataAsync(Catel.IO.ApplicationDataTarget.UserRoaming);
        }

        public TaskCommand ImportLanguageFile { get; private set; }

        private async Task OnImportLanguageFileExecuteAsync()
        {
            var result = await _openFileService.DetermineFileAsync(new DetermineOpenFileContext
            {
                Filter = "Language Files (*.json)|*.json",
                IsMultiSelect = false
            });

            if (result.Result)
            {
                var imported = _jsonLanguageService.ImportLanguageFile(result.FileName);
                AvailableLanguages = new List<LanguageFileModel>(_jsonLanguageService.AvailableLanguages);
                SelectedLanguage = AvailableLanguages.Find(l => l.LanguageCode == imported.LanguageCode);
            }
        }

        protected override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            IsUpdateSystemAvailable = _updateService.IsUpdateSystemAvailable;
            CheckForUpdates = _updateService.IsCheckForUpdatesEnabled;
            AvailableUpdateChannels = new List<UpdateChannel>(_updateService.AvailableChannels);
            UpdateChannel = _updateService.CurrentChannel;

            AvailableThemeBaseColors = new List<string>(Settings.Application.General.AvailableThemeBaseColors);
            ThemeBaseColor = _configurationService.GetRoamingValue(
                Settings.Application.General.ThemeBaseColor,
                Settings.Application.General.ThemeBaseColorDefaultValue);

            AvailableLanguages = new List<LanguageFileModel>(_jsonLanguageService.AvailableLanguages);
            var savedCode = _configurationService.GetRoamingValue(
                Settings.Application.General.LanguageCode,
                Settings.Application.General.LanguageCodeDefaultValue);
            var targetCode = string.Equals(savedCode, "System", StringComparison.OrdinalIgnoreCase)
                ? CultureInfo.CurrentUICulture.Name
                : savedCode;
            SelectedLanguage = AvailableLanguages.Find(l => l.LanguageCode.Equals(targetCode, StringComparison.OrdinalIgnoreCase))
                               ?? AvailableLanguages.Find(l => l.LanguageCode == "en-US");

            CustomEditor = _configurationService.GetRoamingValue<string>(Configuration.CustomEditor);
            AutoSaveEditor = _configurationService.GetRoamingValue(Configuration.AutoSaveEditor, Configuration.AutoSaveEditorDefaultValue);
        }

        protected override async Task<bool> SaveAsync()
        {
            _updateService.IsCheckForUpdatesEnabled = CheckForUpdates;
            _updateService.CurrentChannel = UpdateChannel;

            _configurationService.SetRoamingValue(Settings.Application.General.ThemeBaseColor, ThemeBaseColor);
            App.ApplyConfiguredTheme(ThemeBaseColor);

            if (SelectedLanguage is not null)
            {
                _configurationService.SetRoamingValue(Settings.Application.General.LanguageCode, SelectedLanguage.LanguageCode);
                _languageService.PreferredCulture = new CultureInfo(SelectedLanguage.LanguageCode);
            }

            _configurationService.SetRoamingValue(Configuration.CustomEditor, CustomEditor);
            _configurationService.SetRoamingValue(Configuration.AutoSaveEditor, AutoSaveEditor);

            return await base.SaveAsync();
        }
    }
}
