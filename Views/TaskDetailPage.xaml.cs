using App_Xamarin.Models;
using System.Diagnostics;

namespace App_Xamarin.Views
{
    public partial class TaskDetailPage : ContentPage
    {
        private readonly TaskItem _task;

        public TaskDetailPage(TaskItem task)
        {
            InitializeComponent();
            
            // Si recibimos un objeto nulo, creamos uno por defecto para evitar excepciones
            _task = task ?? new TaskItem();
            BindingContext = _task;

            // Determinar si estamos agregando una nueva tarea o editando una existente
            if (_task.Id != 0)
            {
                TitleHeaderLabel.Text = "Editar Tarea";
                Title = "Editar Tarea";
                NombreEntry.Text = _task.Nombre;
                DescripcionEditor.Text = _task.Descripcion;
                
                // Mostrar el botón de eliminación ya que la tarea ya existe en la base de datos
                DeleteBtn.IsVisible = true;
            }
            else
            {
                TitleHeaderLabel.Text = "Nueva Tarea";
                Title = "Nueva Tarea";
                
                // Ocultar botón de eliminación para tareas nuevas
                DeleteBtn.IsVisible = false;
            }
        }

        /// <summary>
        /// Guarda o actualiza la tarea en la base de datos local SQLite.
        /// </summary>
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // Validación de negocio: El nombre es obligatorio
            if (string.IsNullOrWhiteSpace(NombreEntry.Text))
            {
                await DisplayAlert("Campo Requerido", "Por favor, ingresa el nombre de la tarea antes de guardar.", "Entendido");
                NombreEntry.Focus();
                return;
            }

            try
            {
                // Asignar los valores del formulario al modelo
                _task.Nombre = NombreEntry.Text.Trim();
                _task.Descripcion = DescripcionEditor.Text?.Trim();

                // Intentar guardar (Insert/Update) en SQLite
                await App.Database.SaveTaskAsync(_task);

                // Regresar a la pantalla anterior (MainPage) tras guardar con éxito
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[UI ERROR] Error al guardar en TaskDetailPage: {ex.Message}");
                await DisplayAlert("Error de Guardado", "No se pudo guardar la tarea. Inténtalo de nuevo.", "Aceptar");
            }
        }

        /// <summary>
        /// Elimina la tarea actual tras pedir confirmación al usuario.
        /// </summary>
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_task.Id == 0)
                return;

            try
            {
                bool confirm = await DisplayAlert("Confirmar Eliminación", $"¿Estás seguro de que deseas eliminar permanentemente la tarea '{_task.Nombre}'?", "Sí, Eliminar", "Cancelar");
                
                if (confirm)
                {
                    // Eliminar la tarea en SQLite
                    await App.Database.DeleteTaskAsync(_task);

                    // Regresar a MainPage
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[UI ERROR] Error al eliminar en TaskDetailPage: {ex.Message}");
                await DisplayAlert("Error al Eliminar", "Ocurrió un error al intentar eliminar la tarea.", "Aceptar");
            }
        }

        /// <summary>
        /// Cancela la operación actual y regresa a la pantalla principal sin realizar cambios.
        /// </summary>
        private async void OnCancelClicked(object sender, EventArgs e)
        {
            try
            {
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[UI ERROR] Error al cancelar en TaskDetailPage: {ex.Message}");
            }
        }
    }
}
