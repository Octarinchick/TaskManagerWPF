using System.Collections.Generic;
using TaskManagerWPF.Models;

namespace TaskManagerWPF.Services;

public interface IDataService
{
    List<TaskItem> Load();
    void Save(List<TaskItem> items);
}