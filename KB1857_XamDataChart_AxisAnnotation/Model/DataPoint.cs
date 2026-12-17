using KB1857_XamDataChart_AxisAnnotation.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB1857_XamDataChart_AxisAnnotation.Model
{
    public class DataPoint : ObservableObject
    {
        private String _xCategory;

        public String XCategory
        {
            get { return _xCategory; }
            set { _xCategory = value; OnPropertyChanged(); }
        }

        private int _yValue;

        public int YValue
        {
            get { return _yValue; }
            set { _yValue = value; OnPropertyChanged(); }
        }

        public DataPoint()
        {

        }
    }
}
