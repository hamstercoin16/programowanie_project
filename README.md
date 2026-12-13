# ZooAdmin – panel administracyjny sklepu zoologicznego

Projekt zaliczeniowy z programowania obiektowego (WSIiZ).
Autor: **Oleksii Davydenko**, nr albumu 73053. Temat nr 11.

Aplikacja desktopowa (C#, Windows Forms, SQLite) do ewidencji asortymentu
(karmy, akcesoria, leki), stanów magazynowych, dostawców, klientów
oraz realizacji zamówień klientów.

## Funkcje

- **Pulpit** – wskaźniki (liczba produktów, niski stan, zamówienia w toku, sprzedaż
  w bieżącym miesiącu, wartość magazynu), lista produktów do domówienia, historia ruchów magazynowych.
- **Asortyment** – CRUD produktów trzech typów (karma, akcesoria, leki) z polami specyficznymi
  dla typu, filtrowanie, wyszukiwanie, przyjęcie dostawy, korekta stanu (inwentaryzacja),
  ostrzeżenia (brak towaru, niski stan, kończący się termin ważności, lek na receptę).
- **Zamówienia** – składanie i edycja zamówień z kontrolą dostępności towaru, zmiana statusu
  według reguł (Nowe → W realizacji → Wysłane → Zrealizowane, anulowanie zwraca towar na stan).
- **Klienci** i **Dostawcy** – pełny CRUD z walidacją (e-mail, telefon, NIP z sumą kontrolną).

## Wymagania

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (lub nowszy)

## Uruchomienie

```powershell
dotnet run --project src/PetShopAdmin
```

Przy pierwszym uruchomieniu w katalogu programu tworzona jest baza `petshop.db`
wypełniona danymi przykładowymi. Aby zacząć od nowa, wystarczy usunąć ten plik.

Zrzuty ekranu do dokumentacji można wygenerować poleceniem:

```powershell
dotnet run --project src/PetShopAdmin -- --screenshots docs/img
```

## Struktura projektu

```
src/PetShopAdmin/
  Models/     klasy domenowe (EntityBase, Product, Food, Accessory, Medicine, Supplier, Customer, Order, ...)
  Data/       dostęp do SQLite (DatabaseContext, IRepository<T>, RepositoryBase<T>, repozytoria, ProductFactory)
  Services/   logika biznesowa (InventoryService, OrderService, DashboardService, AppServices)
  UI/         interfejs WinForms (MainForm, panele CRUD, formularze edycji)
docs/         dokumentacja (LaTeX + PDF) i zrzuty ekranu
```

## Zastosowane elementy programowania obiektowego

| Mechanizm | Przykład |
|-----------|----------|
| Abstrakcja | `EntityBase`, `Product`, `RepositoryBase<T>`, `CrudPanelBase`, `EditFormBase`, interfejsy `IRepository<T>`, `IRefreshable` |
| Dziedziczenie | `Food`/`Accessory`/`Medicine` : `Product` : `EntityBase`; `ProductRepository` : `RepositoryBase<Product>`; `ProductsPanel` : `CrudPanelBase` |
| Polimorfizm | `Product.GetDetails()`, `VatRate`, `GetWarnings()`, `GetSpecificAttributes()`; `RepositoryBase<T>.Map()`; `CrudPanelBase.LoadData()` |
| Hermetyzacja | prywatny setter `Product.StockQuantity` (zmiana tylko przez `IncreaseStock`/`DecreaseStock`), lista pozycji `Order.Items` tylko do odczytu, status zamówienia zmieniany przez `ChangeStatus()` |
