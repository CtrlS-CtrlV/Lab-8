using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// (Завдання 1)
Console.WriteLine("=== ТЕСТ SINGLETON ===");
var config = ConfigurationManager.Instance;
Console.Write("Введіть новий LogLevel: ");
config.SetSetting("LogLevel", Console.ReadLine());
config.ShowAll();

// (Завдання 2)
Console.WriteLine("\n=== ТЕСТ FACTORY METHOD ===");
Console.WriteLine("Який графік створити? (1 - Line, 2 - Bar):");
string choice = Console.ReadLine();
GraphFactory factory = (choice == "1") ? new LineGraphFactory() : new BarGraphFactory();
IGraph graph = factory.CreateGraph();
graph.Draw();

// (Завдання 4)
Console.WriteLine("\n=== ТЕСТ ADAPTER ===");
JsonData myJson = new JsonData();
ITargetFormat adapter = new JsonToXmlAdapter(myJson);
adapter.Request();

Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
Console.ReadKey();