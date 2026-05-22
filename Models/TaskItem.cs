using SQLite;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace App_Xamarin.Models
{
    public class TaskItem : INotifyPropertyChanged
    {
        private int _id;
        private string _nombre;
        private string _descripcion;
        private bool _completada;

        [PrimaryKey, AutoIncrement]
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        public string Descripcion
        {
            get => _descripcion;
            set => SetProperty(ref _descripcion, value);
        }

        public bool Completada
        {
            get => _completada;
            set => SetProperty(ref _completada, value);
        }

        // Implementación del patrón de notificación de cambios MVVM
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(storage, value))
                return false;

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
