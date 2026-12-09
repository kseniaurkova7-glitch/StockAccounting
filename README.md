# StockAccounting

Настольное приложение на языке **C#** (.NET 8, Windows Forms) для учета товародвижения и анализа товарных запасов магазина «Копеечка» ЗАО «Доброном» (г. Пинск).

## Требования

* Операционная система: **Windows 10** или **Windows 11**.
* Среда выполнения для запуска готового приложения: **.NET 8 Desktop Runtime** (x64).
* Для сборки и запуска тестов из исходного кода: **.NET 8 SDK** и среда **Microsoft Visual Studio 2022** (с поддержкой .NET 8 и Windows Forms).

## Сборка и запуск тестов

В командной строке из корня решения (`StockAccounting.sln`):

```bash
dotnet build StockAccounting.sln -c Release
dotnet test StockAccounting.sln -c Release