using SQLite;
using App_Xamarin.Models;
using System.Diagnostics;

namespace App_Xamarin.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            // Ubicación persistente de la base de datos SQLite en el dispositivo móvil
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "Tasks.db3");
        }

        /// <summary>
        /// Inicializa la base de datos de manera asíncrona si no ha sido creada.
        /// </summary>
        private async Task InitAsync()
        {
            if (_database != null)
                return;

            try
            {
                _database = new SQLiteAsyncConnection(_dbPath);
                await _database.CreateTableAsync<TaskItem>();
                Debug.WriteLine($"Base de datos SQLite inicializada correctamente en: {_dbPath}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Error al inicializar la base de datos: {ex.Message}");
                throw new Exception("No se pudo conectar o crear la base de datos de tareas.", ex);
            }
        }

        /// <summary>
        /// Obtiene todas las tareas guardadas en la base de datos.
        /// </summary>
        public async Task<List<TaskItem>> GetTasksAsync()
        {
            try
            {
                await InitAsync();
                return await _database.Table<TaskItem>().ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Error en GetTasksAsync: {ex.Message}");
                throw new Exception("Error al recuperar la lista de tareas de la base de datos.", ex);
            }
        }

        /// <summary>
        /// Obtiene una tarea específica mediante su identificador único ID.
        /// </summary>
        public async Task<TaskItem> GetTaskAsync(int id)
        {
            try
            {
                await InitAsync();
                return await _database.Table<TaskItem>().Where(i => i.Id == id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Error en GetTaskAsync (ID: {id}): {ex.Message}");
                throw new Exception($"Error al recuperar la tarea con ID {id}.", ex);
            }
        }

        /// <summary>
        /// Inserta o actualiza una tarea en la base de datos local.
        /// </summary>
        public async Task<int> SaveTaskAsync(TaskItem item)
        {
            try
            {
                await InitAsync();
                if (item.Id != 0)
                {
                    Debug.WriteLine($"[DB INFO] Actualizando tarea: {item.Nombre}");
                    return await _database.UpdateAsync(item);
                }
                else
                {
                    Debug.WriteLine($"[DB INFO] Guardando nueva tarea: {item.Nombre}");
                    return await _database.InsertAsync(item);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Error en SaveTaskAsync: {ex.Message}");
                throw new Exception("Error al guardar o actualizar la tarea.", ex);
            }
        }

        /// <summary>
        /// Elimina una tarea de la base de datos local.
        /// </summary>
        public async Task<int> DeleteTaskAsync(TaskItem item)
        {
            try
            {
                await InitAsync();
                Debug.WriteLine($"[DB INFO] Eliminando tarea: {item.Nombre} (ID: {item.Id})");
                return await _database.DeleteAsync(item);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Error en DeleteTaskAsync: {ex.Message}");
                throw new Exception("Error al eliminar la tarea de la base de datos.", ex);
            }
        }
    }
}
