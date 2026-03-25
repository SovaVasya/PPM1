using PPM1.Models;
using PPM1.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PPM1.ViewModels
{
    public class MainViewModel : BindableObject
    {
        private readonly JsonDataService _dataService;
        private List<Sportsman> _allSportsmen;
        private string _searchText;
        private bool _isLoading;
        private bool _hasData;

        public ObservableCollection<Sportsman> Sportsmen { get; set; }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                Search();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public bool HasData
        {
            get => _hasData;
            set
            {
                _hasData = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NoData));
            }
        }

        public bool NoData => !HasData;

        public string FilePath => _dataService.GetFilePath();

        public ICommand LoadDataCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SelectSportsmanCommand { get; }

        public MainViewModel()
        {
            _dataService = new JsonDataService();
            Sportsmen = new ObservableCollection<Sportsman>();
            _allSportsmen = new List<Sportsman>();

            LoadDataCommand = new Command(async () => await LoadDataAsync());
            RefreshCommand = new Command(async () => await RefreshDataAsync());
            SelectSportsmanCommand = new Command<Sportsman>(OnSelectSportsman);

            // Загрузка данных при создании
            Task.Run(async () => await LoadDataAsync());
        }

        private async Task LoadDataAsync()
        {
            IsLoading = true;

            try
            {
                System.Diagnostics.Debug.WriteLine("Начинаем загрузку данных...");

                _allSportsmen = await _dataService.LoadSportsmenAsync();

                System.Diagnostics.Debug.WriteLine($"Загружено спортсменов: {_allSportsmen.Count}");

                HasData = _allSportsmen.Any();

                Sportsmen.Clear();
                foreach (var sportsman in _allSportsmen)
                {
                    Sportsmen.Add(sportsman);
                    System.Diagnostics.Debug.WriteLine($"Добавлен: {sportsman.FullName}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RefreshDataAsync()
        {
            await LoadDataAsync();
        }

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Sportsmen.Clear();
                foreach (var sportsman in _allSportsmen)
                {
                    Sportsmen.Add(sportsman);
                }
                return;
            }

            var filtered = _allSportsmen
                .Where(s => s.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                            (s.Team != null && s.Team.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                            (s.Rank != null && s.Rank.Contains(SearchText, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            Sportsmen.Clear();
            foreach (var sportsman in filtered)
            {
                Sportsmen.Add(sportsman);
            }
        }

        private async void OnSelectSportsman(Sportsman sportsman)
        {
            if (sportsman == null) return;

            await Application.Current.MainPage.DisplayAlert(
                "Детали спортсмена",
                $"ФИО: {sportsman.FullName}\n" +
                $"Год рождения: {sportsman.Birthday}\n" +
                $"Возраст: {sportsman.Age}\n" +
                $"Команда: {sportsman.Team ?? "—"}\n" +
                $"Разряд: {sportsman.Rank ?? "—"}\n" +
                $"Видов спорта: {sportsman.SportsCount}",
                "OK");
        }
    }
}