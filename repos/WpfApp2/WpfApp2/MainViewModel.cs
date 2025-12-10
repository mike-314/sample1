using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    public partial class MyMainVM: CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        private const string FilePath = "appstate.json";
        private AppState _appState = new AppState();
        private bool _isLoading;


        /*
        int _counter;

        public int counter
        {
            get { return _counter; }
            set { SetProperty(ref _counter, value); }
        }*/
        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        int counter;
        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        int red;
        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        int green;
        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        int blue;

        MyMainVM()
        {
            _appState = new AppState();
            LoadAppState();
        }

        [RelayCommand]
        public void IncrementCounterBy3()
        {
            Counter += 3;
        }

        partial void OnCounterChanged(int oldValue, int newValue)
        {
            if (!_isLoading)  this.SaveAppState();
        }
        partial void OnRedChanged(int oldValue, int newValue)
        {
            if (!_isLoading)  this.SaveAppState();
        }
        partial void OnGreenChanged(int oldValue, int newValue)
        {
            if (!_isLoading)  this.SaveAppState();
        }

        partial void OnBlueChanged(int oldValue, int newValue)
        {
            if (!_isLoading) this.SaveAppState();
        }


        public void SaveAppState()
        {             
            _appState.Counter = Counter;
            _appState.Red = Red;
            _appState.Green = Green;
            _appState.Blue = Blue;
            var json = System.Text.Json.JsonSerializer.Serialize(_appState);
            System.IO.File.WriteAllText(FilePath, json);

        }

        public void LoadAppState()
        {
            if(System.IO.File.Exists(FilePath))
            {
                _isLoading = true;
                var json = System.IO.File.ReadAllText(FilePath);
                var temp_AppState = System.Text.Json.JsonSerializer.Deserialize<AppState>(json);
                if (_appState != null)
                {
                    Counter = temp_AppState.Counter;
                    Red = (int)temp_AppState.Red;
                    Green = (int)temp_AppState.Green;
                    Blue = (int)temp_AppState.Blue;
                }
                _appState = temp_AppState;
                _isLoading = false;
            }
        }


    }

}
