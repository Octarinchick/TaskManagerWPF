using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaskManagerWPF.Models;

namespace TaskManagerWPF.Services;

public class JsonDataService : IDataService
{
    private readonly string _filePath = "tasks_data.json";

    public List<TaskItem> Load()
    {
        if (!File.Exists(_filePath)) return new List<TaskItem>();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    public void Save(List<TaskItem> items)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_filePath, JsonSerializer.Serialize(items, options));
    }
}