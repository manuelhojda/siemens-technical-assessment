# Siemens Internship 2026 - Technical Assessment

## Project Structure
- **Problema1-CoffeeShop/** - UML and ER diagrams for the coffee shop system
- **Problema2-SieMarket/** - C# implementation for the order processing system

---

## Problem 1 - Coffee Shop

Two diagrams based on the requirements:
- **Class Diagram** - class hierarchy, relationships, properties and methods
- **ER Diagram** - database structure with tables, primary keys and foreign keys

---

## Problem 2 - SieMarket

C# implementation covering all requirements:
- `CalculateFinalPrice()` - calculates the final price with a 10% discount for orders over 500€
- `GetTopSpenderName()` - finds the customer with the highest total spend across all orders
- `GetPopularProducts()` - returns products sorted by total quantity sold

The analytics methods use explicit iteration for readability, but could also be written using LINQ.

### How to Run
```bash
cd Problema2_SieMarket/src
dotnet run
```