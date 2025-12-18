// Компоненти
public interface IScreen { string GetSpec(); }
public interface IProcessor { string GetSpec(); }

// Реалізація для Смартфона
public class SmartphoneScreen : IScreen { public string GetSpec() => "5.5' OLED"; }
public class SmartphoneProcessor : IProcessor { public string GetSpec() => "ARM v8 Mobile"; }

// Абстрактна фабрика
public interface ITechFactory
{
    IScreen CreateScreen();
    IProcessor CreateProcessor();
}

public class SmartphoneFactory : ITechFactory
{
    public IScreen CreateScreen() => new SmartphoneScreen();
    public IProcessor CreateProcessor() => new SmartphoneProcessor();
}