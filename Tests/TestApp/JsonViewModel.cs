using GTASaveData;

namespace TestApp
{
    public class JsonViewModel : TabPageViewModelBase
    {
        private string m_text;

        public string Text
        {
            get { return m_text; }
            set { m_text = value; OnPropertyChanged(); }
        }

        public JsonViewModel(MainViewModel mainViewModel)
            : base("JSON Viewer", PageVisibility.Always, mainViewModel)
        {
            MainViewModel.TabRefresh += MainViewModel_TabRefresh;
        }

        private void MainViewModel_TabRefresh(object sender, TabRefreshEventArgs e)
        {
            Text = MainViewModel.CurrentSaveFile?.ToJsonString() ?? "";
        }
    }
}
