using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf.Model;

namespace wpf.ViewModel
{
    public class FindTheCellViewModel : ViewModelBase
    {
        private FindTheCellModel _model;

        public ObservableCollection<GridTile> Tiles { get; set; }

        public RelayCommand NewSpotCommand { get; private set; }

        public int Size { get { return _model.MapSize; }
            set
            {
                if (_model.MapSize != value)
                {
                    _model.ChangeMapSize(value);
                    GenerateTable();
                    UpdateTable();
                    OnPropertyChanged(nameof(Size));
                }
            }
        }

        public FindTheCellViewModel(FindTheCellModel model)
        {
            _model = model;
            Tiles = new ObservableCollection<GridTile>();
            NewSpotCommand = new RelayCommand(OnNewSpot);
            GenerateTable();
            UpdateTable();
        }

        public FindTheCellViewModel()
        {
        }

        public void UpdateTable()
        {
            foreach (GridTile tile in Tiles)
            {
                tile.Color = _model.GetCell(tile.X, tile.Y);
            }
            OnPropertyChanged(nameof(Tiles));
        }

        private void OnNewSpot()
        {
            _model.GenerateNewSpot();
            UpdateTable();
        }

        private void OnTileGuess(int x, int y)
        {
            _model.GuessTile(x, y);
            UpdateTable();
        }

        public void GenerateTable()
        {
            Tiles.Clear();
            OnPropertyChanged(nameof(Tiles));
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    Tiles.Add(
                        new GridTile
                        {
                            Color = _model.GetCell(i, j),
                            X = i,
                            Y = j,
                            GuessCommand = new RelayCommand<int[]>(param =>
                            {
                                if (param != null)
                                {
                                    OnTileGuess(param[0], param[1]);
                                }
                            })
                        }
                    );
                }
            }
        }
    }
}
