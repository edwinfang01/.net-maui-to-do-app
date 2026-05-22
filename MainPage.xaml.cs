using App_Xamarin.Models;
using App_Xamarin.Views;
using System.Diagnostics;

namespace App_Xamarin;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTasksAsync();
    }

    /// <summary>
    /// Carga las tareas desde la base de datos SQLite de forma asíncrona con try-catch.
    /// </summary>
    private async Task LoadTasksAsync()
    {
        try
        {
            var tasks = await App.Database.GetTasksAsync();

            if (tasks == null || tasks.Count == 0)
            {
                TasksListView.IsVisible = false;
                EmptyStateView.IsVisible = true;
                TasksCountLabel.Text = "No tienes tareas pendientes";
            }
            else
            {
                // Ordenar por estado de completada (las no completadas primero)
                var sortedTasks = tasks.OrderBy(t => t.Completada).ToList();
                
                TasksListView.ItemsSource = sortedTasks;
                TasksListView.IsVisible = true;
                EmptyStateView.IsVisible = false;

                int completadas = sortedTasks.Count(t => t.Completada);
                int pendientes = sortedTasks.Count - completadas;
                TasksCountLabel.Text = $"{pendientes} pendientes • {completadas} completadas";
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UI ERROR] Error al cargar tareas en MainPage: {ex.Message}");
            await DisplayAlert("Error de datos", "No se pudieron recuperar las tareas desde la base de datos local.", "Aceptar");
        }
    }

    /// <summary>
    /// Abre el formulario de detalle en blanco para agregar una nueva tarea.
    /// </summary>
    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        try
        {
            // Abre TaskDetailPage pasando un nuevo TaskItem
            await Navigation.PushAsync(new TaskDetailPage(new TaskItem()));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UI ERROR] Error en OnAddTaskClicked: {ex.Message}");
            await DisplayAlert("Error de Navegación", "No se pudo abrir el formulario de creación.", "Aceptar");
        }
    }

    /// <summary>
    /// Abre el formulario de detalle cargando los datos de la tarea seleccionada.
    /// </summary>
    private async void OnEditTaskClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button button && button.CommandParameter is TaskItem task)
            {
                await Navigation.PushAsync(new TaskDetailPage(task));
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UI ERROR] Error en OnEditTaskClicked: {ex.Message}");
            await DisplayAlert("Error de Navegación", "No se pudo abrir el formulario de edición.", "Aceptar");
        }
    }

    /// <summary>
    /// Actualiza en base de datos local y refresca la UI cuando se cambia el estado del Checkbox.
    /// </summary>
    private async void OnTaskCompletionChanged(object sender, CheckedChangedEventArgs e)
    {
        try
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is TaskItem task)
            {
                // Solo guardamos si el estado es diferente al actual del objeto
                if (task.Completada != e.Value)
                {
                    task.Completada = e.Value;
                    await App.Database.SaveTaskAsync(task);
                    
                    // Actualizar las estadísticas de la cabecera dinámicamente
                    var tasksList = (List<TaskItem>)TasksListView.ItemsSource;
                    if (tasksList != null)
                    {
                        int completadas = tasksList.Count(t => t.Completada);
                        int pendientes = tasksList.Count - completadas;
                        TasksCountLabel.Text = $"{pendientes} pendientes • {completadas} completadas";
                    }

                    // Pequeña pausa opcional y reordenamos la lista de manera amigable
                    await Task.Delay(300);
                    await LoadTasksAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UI ERROR] Error en OnTaskCompletionChanged: {ex.Message}");
            await DisplayAlert("Error de actualización", "No se pudo guardar el estado de la tarea.", "Aceptar");
        }
    }

    /// <summary>
    /// Elimina una tarea usando el gesto Deslizar (Swipe) de la tarjeta.
    /// </summary>
    private async void OnSwipeDeleteInvoked(object sender, EventArgs e)
    {
        try
        {
            if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is TaskItem task)
            {
                bool confirm = await DisplayAlert("Eliminar Tarea", $"¿Deseas eliminar permanentemente la tarea '{task.Nombre}'?", "Eliminar", "Cancelar");
                if (confirm)
                {
                    await App.Database.DeleteTaskAsync(task);
                    await LoadTasksAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UI ERROR] Error en OnSwipeDeleteInvoked: {ex.Message}");
            await DisplayAlert("Error al eliminar", "No se pudo borrar la tarea.", "Aceptar");
        }
    }

    /// <summary>
    /// Evento disparado al tocar un ítem de la lista ListView. Abre el detalle para editar la tarea.
    /// </summary>
    private async void OnTaskTapped(object sender, ItemTappedEventArgs e)
    {
        try
        {
            if (e.Item is TaskItem task)
            {
                // Deseleccionar el elemento inmediatamente para una visualización premium
                ((ListView)sender).SelectedItem = null;
                
                await Navigation.PushAsync(new TaskDetailPage(task));
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[UI ERROR] Error en OnTaskTapped: {ex.Message}");
            await DisplayAlert("Error", "Ocurrió un problema al intentar abrir la tarea.", "Aceptar");
        }
    }
}
