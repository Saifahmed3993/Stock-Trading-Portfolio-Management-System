# 📈 Stock Trading & Portfolio Management System (C#)

A real-world **Console Application** built with **Core C#** to simulate a stock trading system, focusing on **OOP**, **Delegates**, and **Events**.

This project demonstrates strong **C# fundamentals** and clean architecture without relying on external frameworks.

---

## 🚀 Features

- Stock price simulation using percentage-based updates
- Real-time notifications using **Events**
- Trade execution using **Delegates**
- Portfolio management with **Operator Overloading**
- Console output with color-coded price changes
- Clean separation of concerns

---

## 🏗️ Project Structure

Stock-Trading-Portfolio-Management-System
│
├── Core
│ ├── Enums
│ │ └── TradeType.cs
│ │
│ ├── Models
│ │ ├── Stock.cs
│ │ ├── Trade.cs
│ │ └── Portfolio.cs
│ │
│ ├── Events
│ │ └── PriceChangedEventArgs.cs
│ │
│ └── Delegates
│ └── TradeExecutedDelegate.cs
│
├── Services
│ └── TradeService.cs
│
├── Subscribers
│ └── ConsoleNotifier.cs
│
└── Program.cs

---

## 🧠 Concepts Covered

### C# Fundamentals
- Variables & Scope
- Boolean Logic & Operators
- Expressions
- Type Casting

### Object-Oriented Programming
- Fields & Constants
- Properties
- Constructors
- Methods
- Encapsulation

### Advanced C#
- Arrays
- Indexers
- Delegates
- Events (Publisher / Subscriber)
- Operator Overloading
- Lambda Expressions

---

## 🔔 Events & Delegates Overview

### Stock Price Change (Event)
- `Stock` publishes price change events
- `ConsoleNotifier` subscribes and reacts to updates

### Trade Execution (Delegate)
- `TradeService` executes trades
- A delegate notifies when a trade is completed

---

## ▶️ Sample Output

=== Stock Trading System Started ===
Updating stock price...
AAPL: 150 -> 165.00
Executing trade...
TRADE EXECUTED -> Buy | Qty: 10 | Total: 1650.00
=== Program Finished ===

---

## 🛠️ How to Run

1. Clone the repository:
git clone https://github.com/Saifahmed3993/Stock-Trading-Portfolio-Management-System.git


2. Open the project in **Visual Studio**
3. Run the application

---

## 🎯 Why This Project?

- Demonstrates strong **Core C#** knowledge
- Clean and readable architecture
- Interview-ready example for:
  - Delegates
  - Events
  - OOP Design
- Easily extensible to larger systems

---

## 🔮 Future Improvements

- Interactive console menu
- File-based persistence
- Async event handling
- Unit testing
- Migration to ASP.NET MVC / Web API

---

## 👨‍💻 Author

**Saif Ahmed**  
Aspiring Full-Stack .NET Developer  

GitHub: https://github.com/Saifahmed3993

---

⭐ If you find this project useful, consider giving it a star!
