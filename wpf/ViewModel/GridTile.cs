using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wpf.ViewModel
{
    public class GridTile : ViewModelBase
    {
        private int _color;
        public int Color
        {
            get { return _color; }
            set
            {
                if (_color != value)
                {
                    _color = value;
                    OnPropertyChanged(nameof(Color));
                }
            }
        }

        public int X { get; set; }
        public int Y { get; set; }

        public int[] Position { get { return new int[] { X, Y }; } } 
        public RelayCommand<int[]>? GuessCommand { get; set; }
    }
}
