using System;

class Program
{
    static void Main(string[] args)
    {
        // Задание 1: Vector
        var v1 = new Vector(1, 2, 3);
        var v2 = new Vector(4, 5, 6);
        var vSum = v1 + v2;
        var vMul = v1 * v2;
        var vScaled = v1 * 2.5;
        Console.WriteLine($"v1: {v1}, v2: {v2}");
        Console.WriteLine($"v1 + v2 = {vSum}");
        Console.WriteLine($"v1 * v2 = {vMul}");
        Console.WriteLine($"v1 * 2.5 = {vScaled}");
        Console.WriteLine($"v1 > v2: {v1 > v2}");
        Console.WriteLine($"v1 < v2: {v1 < v2}");

        // Задание 2: Car и CarsCatalog
        var car1 = new Car("BMW", "V6", 250);
        var car2 = new Car("Audi", "V8", 280);
        var car3 = new Car("Lada", "I4", 160);
        Console.WriteLine($"car1: {car1}");
        Console.WriteLine($"car1 == car2: {car1.Equals(car2)}");
        var catalog = new CarsCatalog();
        catalog.Add(car1);
        catalog.Add(car2);
        catalog.Add(car3);
        for (int i = 0; i < 3; i++)
            Console.WriteLine($"catalog[{i}]: {catalog[i]}");

        // Задание 3: Currency
        // Пользователь может задать курсы вручную
        CurrencyUSD.RateToEUR = 0.92;
        CurrencyUSD.RateToRUB = 89.5;
        CurrencyEUR.RateToUSD = 1.09;
        CurrencyEUR.RateToRUB = 97.0;
        CurrencyRUB.RateToUSD = 0.0112;
        CurrencyRUB.RateToEUR = 0.0103;

        var usd = new CurrencyUSD(100);
        var eur = (CurrencyEUR)usd;
        var rub = (CurrencyRUB)usd;
        Console.WriteLine($"USD: {usd.Value}, EUR: {eur.Value}, RUB: {rub.Value}");
        var usd2 = (CurrencyUSD)eur;
        Console.WriteLine($"EUR -> USD: {usd2.Value}");
        var eur2 = (CurrencyEUR)rub;
        Console.WriteLine($"RUB -> EUR: {eur2.Value}");
    }
}
