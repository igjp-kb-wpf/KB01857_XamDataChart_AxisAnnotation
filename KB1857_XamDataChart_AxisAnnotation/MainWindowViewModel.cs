using KB1857_XamDataChart_AxisAnnotation.Infrastructure;
using KB1857_XamDataChart_AxisAnnotation.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB1857_XamDataChart_AxisAnnotation
{
    public class MainWindowViewModel : ObservableObject
    {
        private ObservableCollection<DataPoint> _sampleData;

        public ObservableCollection<DataPoint> SampleData
        {
            get { return _sampleData; }
            set { _sampleData = value; OnPropertyChanged(); }
        }


        public MainWindowViewModel()
        {
            _sampleData = new ObservableCollection<DataPoint>();
            _sampleData.Add(new DataPoint() { XCategory = "Cat1", YValue = 54 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat2", YValue = 47 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat3", YValue = 74 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat4", YValue = 40 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat5", YValue = 62 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat6", YValue = 43 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat7", YValue = 73 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat8", YValue = 55 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat9", YValue = 69 });
            _sampleData.Add(new DataPoint() { XCategory = "Cat10", YValue = 44 });
        }
    }
}
