using System;
using System.Collections.Generic;

public class ConfigurationManager
{
    private static ConfigurationManager _instance;
    private Dictionary<string, string> _settings = new Dictionary<string, string>();
    private ConfigurationManager()
    {
        _settings["LogLevel"] = "Info";
        _settings["DBConnection"] = "Server=localhost;Database=TestDB;";
    }

    public static ConfigurationManager Instance
    {
        get
        {
            if (_instance == null) _instance = new ConfigurationManager();
            return _instance;
        }
    }

    public void SetSetting(string key, string value) => _settings[key] = value;
    public string GetSetting(string key) => _settings.ContainsKey(key) ? _settings[key] : "Not found";

    public void ShowAll()
    {
        Console.WriteLine("\n--- Поточна конфігурація ---");
        foreach (var item in _settings) Console.WriteLine($"{item.Key}: {item.Value}");
    }
}