public interface IDataTemplate
{
    IDataTemplate Clone();
    string Content { get; set; }
}

public class DataRecord : IDataTemplate
{
    public string Content { get; set; }
    public IDataTemplate Clone() => new DataRecord { Content = this.Content };
}

public interface ITargetFormat { void Request(); }

public class JsonData { public string GetJson() => "{\"status\": \"ok\"}"; }

public class JsonToXmlAdapter : ITargetFormat
{
    private readonly JsonData _jsonData;
    public JsonToXmlAdapter(JsonData jsonData) => _jsonData = jsonData;

    public void Request()
    {
        string json = _jsonData.GetJson();
        Console.WriteLine($"[Adapter] Конвертація {json} у формат <XML>...</XML>");
    }
}