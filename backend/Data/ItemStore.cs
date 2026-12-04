using System.Collections.Concurrent;
using KataryApi.Models;

namespace KataryApi.Data;

// Almacén en memoria: se reinicia cada vez que corres la API.
// Reto para casa: reemplázalo por una base de datos con Entity Framework Core.
public class ItemStore
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _nextId;

    public ItemStore()
    {
        // Datos de ejemplo de Katary Fitness: rutinas y clases de entrenamiento.
        Seed(new Item(0, "Full body con mancuernas", "Rutina de cuerpo completo para empezar con técnica y fuerza base.", "Fuerza", 25000, "principiante"));
        Seed(new Item(0, "Cardio HIIT 20 min", "Intervalos de alta intensidad para mejorar resistencia y quemar grasa.", "Cardio", 18000, "intermedio"));
        Seed(new Item(0, "Yoga para principiantes", "Posturas básicas, respiración y estiramiento para soltar el cuerpo.", "Yoga", 20000, "principiante"));
        Seed(new Item(0, "Fuerza tren superior", "Trabajo de pecho, espalda y hombros con progresión de cargas.", "Fuerza", 30000, "intermedio"));
        Seed(new Item(0, "Rutina avanzada de piernas", "Sentadillas, peso muerto y accesorios para fuerza máxima de piernas.", "Fuerza", 35000, "avanzado"));
    }

    public IEnumerable<Item> GetAll() => _items.Values.OrderBy(i => i.Id);

    public Item? Get(int id) => _items.GetValueOrDefault(id);

    public Item Add(Item item)
    {
        var created = item with { Id = Interlocked.Increment(ref _nextId) };
        _items[created.Id] = created;
        return created;
    }

    public bool Remove(int id) => _items.TryRemove(id, out _);

    private void Seed(Item item) => Add(item);
}
