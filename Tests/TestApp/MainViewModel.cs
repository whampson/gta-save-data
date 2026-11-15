using GTASaveData;
using GTASaveData.GTA3;
using GTASaveData.IV;
using GTASaveData.LCS;
using GTASaveData.SA;
using GTASaveData.VC;
using GTASaveData.VCS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using WpfEssentials;
using WpfEssentials.Win32;


namespace TestApp
{
    public class MainViewModel : ObservableObject
    {
        #region Events, Variables, and Properties
        public EventHandler<FileDialogEventArgs> FileDialogRequested;
        public EventHandler<MessageBoxEventArgs> MessageBoxRequested;
        public EventHandler<FileLayoutListEventArgs> PopulateFileLayoutList;
        public event EventHandler<TabRefreshEventArgs> TabRefresh;

        private SaveFile m_currentSaveFile;
        private FileLayout m_currentFileFormat;
        private Game m_selectedGame;
        private string m_statusText;
        private ObservableCollection<TabPageViewModelBase> m_tabs;
        private int m_selectedTabIndex;

        public ObservableCollection<TabPageViewModelBase> Tabs
        {
            get { return m_tabs; }
            set { m_tabs = value; OnPropertyChanged(); }
        }

        public int SelectedTabIndex
        {
            get { return m_selectedTabIndex; }
            set { m_selectedTabIndex = value; OnPropertyChanged(); }
        }

        public SaveFile CurrentSaveFile
        {
            get { return m_currentSaveFile; }
            set { m_currentSaveFile = value; OnPropertyChanged(); }
        }

        public FileLayout CurrentFileFormat
        {
            get { return m_currentFileFormat; }
            set { m_currentFileFormat = value; OnPropertyChanged(); }
        }

        public Game SelectedGame
        {
            get { return m_selectedGame; }
            set{ m_selectedGame = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FileLayoutsForCurrentGame));
            }
        }

        public string StatusText
        {
            get { return m_statusText; }
            set { m_statusText = value; OnPropertyChanged(); }
        }

        public static Dictionary<Game, IEnumerable<FileLayout>> FileLayouts => new Dictionary<Game, IEnumerable<FileLayout>>()
        {
            { Game.None, new List<FileLayout>() },
            { Game.GTA3, GTA3Save.FileLayouts.GetAll() },
            { Game.VC, SaveFileVC.FileLayouts.GetAll() },
            { Game.SA, SaveFileSA.FileLayouts.GetAll() },
            { Game.LCS, LCSSave.FileLayouts.GetAll() },
            { Game.VCS, SaveFileVCS.FileLayouts.GetAll() },
            { Game.IV, GTA4Save.FileLayouts.GetAll() },
        };

        public IEnumerable<FileLayout> FileLayoutsForCurrentGame
        {
            get { return FileLayouts[SelectedGame]; }
        }

        public MainViewModel()
        {
            Tabs = new ObservableCollection<TabPageViewModelBase>();
            SelectedTabIndex = -1;
        }

        public void Initialize()
        {
            PopulateTabs();
        }
        #endregion

        #region Commands
        public ICommand FileOpenCommand
        {
            get
            {
                return new RelayCommand
                (
                    () => RequestFileDialog(FileDialogType.OpenFileDialog)
                );
            }
        }

        public ICommand FileCloseCommand
        {
            get
            {
                return new RelayCommand
                (
                    () => CloseSaveData(),
                    () => CurrentSaveFile != null
                );
            }
        }

        public ICommand FileSaveAsCommand
        {
            get
            {
                return new RelayCommand
                (
                    () => RequestFileDialog(FileDialogType.SaveFileDialog),
                    () => CurrentSaveFile != null
                );
            }
        }

        public ICommand FileExitCommand
        {
            get
            {
                return new RelayCommand
                (
                    () => Application.Current.Shutdown()
                );
            }
        }
        #endregion

        public void OnLoadingFile()
        {
            // Do fun stuff here :p
        }

        public void PopulateTabs()
        {
            m_tabs.Add(new JsonViewModel(this));
            m_tabs.Add(new EmpireEditorViewModel(this));

            OnTabRefresh(TabRefreshTrigger.WindowLoaded);
        }

        public void LoadSaveData(string path)
        {
            CleanupOldSaveData();
            CurrentSaveFile = null;
            FileLayout t = FileLayout.Default;

            if (SaveFile.TryGetFileLayout<GTA3Save>(path, out t)) { CurrentSaveFile = GTA3Save.Load(path, t); SelectedGame = Game.GTA3; }
            else if (SaveFile.TryGetFileLayout<SaveFileVC>(path, out t)) { CurrentSaveFile = SaveFileVC.Load(path, t); SelectedGame = Game.VC; }
            else if (SaveFile.TryGetFileLayout<SaveFileSA>(path, out t)) { CurrentSaveFile = SaveFileSA.LoadFromFile(path, t); SelectedGame = Game.SA; }
            else if (SaveFile.TryGetFileLayout<LCSSave>(path, out t)) { CurrentSaveFile = LCSSave.LoadFromFile(path, t); SelectedGame = Game.LCS; }
            else if (SaveFile.TryGetFileLayout<SaveFileVCS>(path, out t)) { CurrentSaveFile = SaveFileVCS.LoadFromFile(path, t); SelectedGame = Game.VCS; }
            else if (SaveFile.TryGetFileLayout<GTA4Save>(path, out t)) { CurrentSaveFile = GTA4Save.LoadFromFile(path, t); SelectedGame = Game.IV; }

            if (CurrentSaveFile != null)
            {
                CurrentFileFormat = t;
                OnTabRefresh(TabRefreshTrigger.FileLoaded);
                StatusText = "Loaded " + path + ".";

                OnLoadingFile();
            }
            else
            {
                RequestMessageBoxError("Unable to detect file layout!");
            }
        }

        private void CleanupOldSaveData()
        {
            if (CurrentSaveFile is GTA3Save)
            {
                (CurrentSaveFile as GTA3Save).Dispose();
            }
            else if (CurrentSaveFile is SaveFileVC)
            {
                (CurrentSaveFile as SaveFileVC).Dispose();
            }
            else if (CurrentSaveFile is SaveFileSA)
            {
                (CurrentSaveFile as SaveFileSA).Dispose();
            }
        }

        public void CloseSaveData()
        {
            CleanupOldSaveData();
            CurrentSaveFile = null;
            CurrentFileFormat = FileLayout.Default;

            OnTabRefresh(TabRefreshTrigger.FileClosed);
            StatusText = "File closed.";
        }

        public void StoreSaveData(string path)
        {
            if (CurrentSaveFile == null)
            {
                RequestMessageBoxError("Please open a file first.");
                return;
            }

            CurrentSaveFile.FileLayout = CurrentFileFormat;
            CurrentSaveFile.Save(path);
            StatusText = "File saved.";
        }

        #region View Operations
        private void RequestFileDialog(FileDialogType type)
        {
            FileDialogRequested?.Invoke(this, new FileDialogEventArgs(type, FileDialogRequested_Callback));
        }

        private void FileDialogRequested_Callback(bool? result, FileDialogEventArgs e)
        {
            if (result != true)
            {
                return;
            }

            switch (e.DialogType)
            {
                case FileDialogType.OpenFileDialog:
                    LoadSaveData(e.FileName);
                    break;
                case FileDialogType.SaveFileDialog:
                    StoreSaveData(e.FileName);
                    break;
            }
        }

        private void RequestMessageBoxError(string text)
        {
            MessageBoxRequested?.Invoke(this, new MessageBoxEventArgs(
                text, "Error", icon: MessageBoxImage.Error));
        }

        private void OnTabRefresh(TabRefreshTrigger trigger, int desiredTabIndex = 0)
        {
            TabRefresh?.Invoke(this, new TabRefreshEventArgs(trigger));
            SelectedTabIndex = desiredTabIndex;
        }
        #endregion
    }

    public enum TabRefreshTrigger
    {
        /// <summary>
        /// Refresh occurred after the window finished loading.
        /// </summary>
        WindowLoaded,

        /// <summary>
        /// Refresh occurred after a file was loaded.
        /// </summary>
        FileLoaded,

        /// <summary>
        /// Refresh occurred after a file was closed.
        /// </summary>
        FileClosed
    }

    /// <summary>
    /// Parameters for handling a tab refresh event.
    /// </summary>
    public class TabRefreshEventArgs : EventArgs
    {
        public TabRefreshEventArgs(TabRefreshTrigger trigger)
        {
            Trigger = trigger;
        }

        public TabRefreshTrigger Trigger
        {
            get;
        }
    }

    public enum Game
    {
        [Description("")]
        None,

        [Description("GTA III")]
        GTA3,

        [Description("Vice City")]
        VC,

        [Description("San Andreas")]
        SA,

        [Description("Liberty City Stories")]
        LCS,

        [Description("Vice City Stories")]
        VCS,

        [Description("GTA IV")]
        IV
    }
}