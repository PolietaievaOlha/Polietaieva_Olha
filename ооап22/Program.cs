using System;
using System.Collections.Generic;

namespace JewelryFactoryApp
{
    // ABSTRACT FACTORY (Абстрактна фабрика): створює сімейства пов'язаних об'єктів
    // без вказівки їхніх конкретних класів.
    // Ролі: Abstract Factory -> IJewelryFactory
    //       Concrete Factory -> GoldJewelryFactory, SilverJewelryFactory
    //       Abstract Product -> Jewelry, Earrings, Ring, Chain, Pendant, Bracelet
    //       Concrete Product -> GoldEarrings, SilverRing, ... (10 класів)
    //       Client           -> JewelryCatalog, Main

    // Абстрактна фабрика (Abstract Factory) — породжувальний патерн, що створює 
    // сімейства пов'язаних об'єктів без прив'язки до їхніх конкретних класів.
    // Проблема (Abstract Factory): потрібно створювати набори пов'язаних об'єктів 
    // (напр., Крісло + Диван + Столик) в одному стилі (Модерн, Ар-деко тощо), 
    // гарантуючи їхню сумісність та можливість додавати нові стилі без зміни старого коду.

    // Рішення (Abstract Factory):
    // 1. Виділяємо спільні інтерфейси для кожного типу продуктів (IKrislo, IDyvan).
    // 2. Створюємо інтерфейс фабрики з методами створення цих продуктів.
    // 3. Під кожен стиль (варіацію) пишемо окрему фабрику (ModernFactory, VictorianFactory),
    //    що випускає лише сумісні між собою об'єкти одного сімейства.
    // 4. Клієнт працює виключно через інтерфейси, а конкретна фабрика обирається на старті програми.

    // Структура патерна Abstract Factory:
    // 1. AbstractProduct — інтерфейси для кожного типу товарів у сімействі (IKrislo, IStolyk).
    // 2. ConcreteProduct — конкретні класи товарів, згруповані за стилями (ModernKrislo, VictorianKrislo).
    // 3. AbstractFactory — інтерфейс фабрики з методами створення кожного продукту.
    // 4. ConcreteFactory — реалізує інтерфейс фабрики і створює продукти лише свого стилю.
    // 5. Client — працює з фабриками й товарами тільки через інтерфейси, не знаючи конкретних класів.

    // Переваги та недоліки Abstract Factory:
    // (+) Гарантує сумісність продуктів одного сімейства.
    // (+) Відв'язує клієнтський код від конкретних класів (принцип Open/Closed).
    // (+) Концентрує код створення об'єктів в одному місці.
    // (-) Збільшує складність коду через велику кількість нових класів.
    // (-) Зобов'язує реалізовувати всі типи продуктів у кожній новій варіації.

    // Ціни металів (грн за грам)
    public static class Prices
    {
        public const decimal Gold = 3000m;
        public const decimal Silver = 40m;
    }

    // Модель виробу (незмінна): однакова для золота і срібла, робота коштує однаково
    public record JewelryModel(string Name, double Weight, decimal WorkCost);

    // ABSTRACT PRODUCTS
    public abstract class Jewelry
    {
        private readonly string _type, _metal;
        private readonly JewelryModel _model;
        private readonly decimal _pricePerGram;

        protected Jewelry(string type, JewelryModel model, string metal, decimal pricePerGram)
        {
            _type = type; _model = model; _metal = metal; _pricePerGram = pricePerGram;
        }

        // Вартість = вага * ціна металу + вартість роботи
        public decimal Price => (decimal)_model.Weight * _pricePerGram + _model.WorkCost;

        public override string ToString() =>
            $"{_type,-9} | {_model.Name,-9} | {_metal,-6} | {_model.Weight,4:F1} г | " +
            $"робота {_model.WorkCost,5:N0} | ВАРТІСТЬ {Price,8:N0} грн";
    }

    public abstract class Earrings : Jewelry { protected Earrings(JewelryModel m, string metal, decimal p) : base("Сережки", m, metal, p) { } }
    public abstract class Ring : Jewelry { protected Ring(JewelryModel m, string metal, decimal p) : base("Каблучка", m, metal, p) { } }
    public abstract class Chain : Jewelry { protected Chain(JewelryModel m, string metal, decimal p) : base("Ланцюжок", m, metal, p) { } }
    public abstract class Pendant : Jewelry { protected Pendant(JewelryModel m, string metal, decimal p) : base("Підвіска", m, metal, p) { } }
    public abstract class Bracelet : Jewelry { protected Bracelet(JewelryModel m, string metal, decimal p) : base("Браслет", m, metal, p) { } }

    //CONCRETE PRODUCTS: сімейство "Золото"
    public class GoldEarrings : Earrings { public GoldEarrings(JewelryModel m) : base(m, "Золото", Prices.Gold) { } }
    public class GoldRing : Ring { public GoldRing(JewelryModel m) : base(m, "Золото", Prices.Gold) { } }
    public class GoldChain : Chain { public GoldChain(JewelryModel m) : base(m, "Золото", Prices.Gold) { } }
    public class GoldPendant : Pendant { public GoldPendant(JewelryModel m) : base(m, "Золото", Prices.Gold) { } }
    public class GoldBracelet : Bracelet { public GoldBracelet(JewelryModel m) : base(m, "Золото", Prices.Gold) { } }

    //CONCRETE PRODUCTS: сімейство "Срібло"
    public class SilverEarrings : Earrings { public SilverEarrings(JewelryModel m) : base(m, "Срібло", Prices.Silver) { } }
    public class SilverRing : Ring { public SilverRing(JewelryModel m) : base(m, "Срібло", Prices.Silver) { } }
    public class SilverChain : Chain { public SilverChain(JewelryModel m) : base(m, "Срібло", Prices.Silver) { } }
    public class SilverPendant : Pendant { public SilverPendant(JewelryModel m) : base(m, "Срібло", Prices.Silver) { } }
    public class SilverBracelet : Bracelet { public SilverBracelet(JewelryModel m) : base(m, "Срібло", Prices.Silver) { } }

    //ABSTRACT FACTORY
    public interface IJewelryFactory
    {
        Earrings CreateEarrings(JewelryModel m);
        Ring CreateRing(JewelryModel m);
        Chain CreateChain(JewelryModel m);
        Pendant CreatePendant(JewelryModel m);
        Bracelet CreateBracelet(JewelryModel m);
    }

    //CONCRETE FACTORIES
    public class GoldJewelryFactory : IJewelryFactory
    {
        public Earrings CreateEarrings(JewelryModel m) => new GoldEarrings(m);
        public Ring CreateRing(JewelryModel m) => new GoldRing(m);
        public Chain CreateChain(JewelryModel m) => new GoldChain(m);
        public Pendant CreatePendant(JewelryModel m) => new GoldPendant(m);
        public Bracelet CreateBracelet(JewelryModel m) => new GoldBracelet(m);
    }

    public class SilverJewelryFactory : IJewelryFactory
    {
        public Earrings CreateEarrings(JewelryModel m) => new SilverEarrings(m);
        public Ring CreateRing(JewelryModel m) => new SilverRing(m);
        public Chain CreateChain(JewelryModel m) => new SilverChain(m);
        public Pendant CreatePendant(JewelryModel m) => new SilverPendant(m);
        public Bracelet CreateBracelet(JewelryModel m) => new SilverBracelet(m);
    }

    //CLIENT: працює лише з IJewelryFactory та абстрактними продуктами
    public class JewelryCatalog
    {
        private readonly List<Jewelry> _items;

        public JewelryCatalog(IJewelryFactory f)
        {
            _items = new List<Jewelry>
            {
                f.CreateEarrings(new JewelryModel("Класика", 2.5, 800m)),
                f.CreateEarrings(new JewelryModel("Ажурні", 3.0, 1500m)),
                f.CreateRing(new JewelryModel("Обручка", 4.0, 600m)),
                f.CreateRing(new JewelryModel("Печатка", 7.5, 1200m)),
                f.CreateChain(new JewelryModel("Бісмарк", 10.0, 1000m)),
                f.CreateChain(new JewelryModel("Якір", 8.0, 700m)),
                f.CreatePendant(new JewelryModel("Серце", 2.0, 500m)),
                f.CreatePendant(new JewelryModel("Хрестик", 1.8, 450m)),
                f.CreateBracelet(new JewelryModel("Панцир", 12.0, 1100m)),
                f.CreateBracelet(new JewelryModel("Плетіння", 9.5, 1800m))
            };
        }

        public void Print(string title)
        {
            Console.WriteLine($"\n===== КАТАЛОГ: {title.ToUpper()} =====");
            _items.ForEach(Console.WriteLine);
        }
    }

    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Write("\nКатегорія (1 - Золото, 2 - Срібло, 0 - вихід): ");
                string? c = Console.ReadLine()?.Trim();

                if (c == "0") break;

                // Єдине місце вибору сімейства об'єктів - вибір фабрики
                IJewelryFactory factory;
                string title;

                if (c == "1") { factory = new GoldJewelryFactory(); title = "Золото"; }
                else if (c == "2") { factory = new SilverJewelryFactory(); title = "Срібло"; }
                else { Console.WriteLine("Невірний вибір."); continue; }

                new JewelryCatalog(factory).Print(title);
            }
        }
    }
}

// Changes in branch_Olha

// Second change in branch_Olha