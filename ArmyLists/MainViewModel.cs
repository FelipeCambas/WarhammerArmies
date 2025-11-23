using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ArmyLists.Modelos;
using ArmyLists.services;

namespace ArmyLists
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CatalogService _catalogService;

        private EditionConfig? _edition;
        private ArmyCatalogue? _selectedArmy;

        public EditionConfig? Edition
        {
            get => _edition;
            set
            {
                _edition = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ArmyCatalogue> Armies { get; } = new();

        public ArmyCatalogue? SelectedArmy
        {
            get => _selectedArmy;
            set
            {
                _selectedArmy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Units));
            }
        }

        public ObservableCollection<UnitDefinition> Units
        {
            get
            {
                var collection = new ObservableCollection<UnitDefinition>();
                if (SelectedArmy != null)
                {
                    foreach (var u in SelectedArmy.Units)
                        collection.Add(u);
                }
                return collection;
            }
        }

        public MainViewModel()
        {
            _catalogService = new CatalogService();

            LoadData();
        }

        private void LoadData()
        {
            Edition = _catalogService.LoadEditionConfig();

            var armies = _catalogService.LoadAllArmies();
            Armies.Clear();
            foreach (var army in armies)
                Armies.Add(army);

            if (Armies.Count > 0)
                SelectedArmy = Armies[0];
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
