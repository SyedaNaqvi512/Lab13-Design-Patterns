# Lab 13 - Singleton and Facade Design Patterns (C#)

**Course:** Software Modeling Technologies (SMT)
**Project type:** C# Console Application (.NET 10, Visual Studio)

## Patterns implemented

### 1. Singleton (Creational) - App Settings
`Singleton/AppSettings.cs` - private constructor, static instance and a public `GetInstance()` method. The whole app shares one settings object, so a change made on one screen is visible everywhere.

### 2. Facade (Structural) - Online Food Order
`Facade/` - subsystem classes `Restaurant`, `Payment`, `Delivery` and `Notification`, plus `FoodOrderFacade`, which gives the client one simple method: `PlaceOrder()`.

## Expected output

```
========== SINGLETON DESIGN PATTERN ==========
App settings loaded.
Settings screen changed the theme and language.
Current settings -> Theme: Dark, Language: Urdu
Are both references the same object? True

========== FACADE DESIGN PATTERN ==========
Restaurant confirmed the order.
Payment processed successfully.
Order confirmation sent to the customer.
Food is being prepared.
Rider assigned.
Food delivered to the customer.

Press Enter to exit...
```

## How to run
Open `Lab13_DesignPatterns.sln` in Visual Studio and press **F5** (or Ctrl + F5).
