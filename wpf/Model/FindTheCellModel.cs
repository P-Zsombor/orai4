using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wpf.Model
{
    public class FindTheCellModel
    {
        private int[,] _cells;
        private int _size;
        private int _cellX;
        private int _cellY;
        private Random _random;
        public FindTheCellModel()
        {
            _random = new Random();
            _size = 5;
            _cells = new int[_size, _size];

            for (int i = 0; i < _size; i++)
            {
                for (int j = 0; j < _size; j++)
                {
                    _cells[i, j] = 0;
                }
            }
        }

        public void GuessTile(int x, int y)
        {
            if (x == _cellX && y == _cellY)
            {
                _cells[x, y] = 100;
            }
            else if (Math.Abs(x-_cellX) >= 5 || Math.Abs(y - _cellY) >= 5)
            {
                _cells[x, y] = 3;
            }
            else if (Math.Abs(x - _cellX) >= 3 || Math.Abs(y - _cellY) >= 3)
            {
                _cells[x, y] = 2;
            }
            else if (Math.Abs(x - _cellX) >= 1 || Math.Abs(y - _cellY) >= 1)
            {
                _cells[x, y] = 1;
            }
        }

        public void GenerateNewSpot()
        {
            _cellX = _random.Next(0, _size);
            _cellY = _random.Next(0, _size);

            _cells = new int[_size, _size];

            for (int i = 0; i < _size; i++)
            {
                for (int j = 0; j < _size; j++)
                {
                    _cells[i, j] = 0;
                }
            }
        }

        public int GetCell(int x, int y)
        {
            return _cells[x, y];
        }

        public int MapSize { get { return _size; } }

        public void ChangeMapSize(int size = 5)
        {
            _size = size;
            GenerateNewSpot();
        }
    }
}
