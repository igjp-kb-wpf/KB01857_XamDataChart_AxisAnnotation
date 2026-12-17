using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KB1857_XamDataChart_AxisAnnotation.Infrastructure
{
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public ObservableObject()
        {

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] String propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
