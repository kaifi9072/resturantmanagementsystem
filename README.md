# resturantmanagementsystem
# Restaurant Management System

## Project Overview

The Restaurant Management System is a desktop-based application developed using C# Windows Forms and Microsoft SQL Server.

The main purpose of this project is to manage restaurant operations digitally, including food items, customer orders, billing, and database records.

The system provides a simple interface for managing restaurant activities and storing information in a structured database.

## Technologies Used

- **Programming Language:** C#
- **GUI Framework:** Windows Forms
- **Database:** Microsoft SQL Server
- **Database Connectivity:** ADO.NET
- **Authentication:** Windows Authentication
- **IDE:** Visual Studio
- **Database Management:** SQL Server Management Studio (SSMS)

## Main Features

- Manage restaurant menu items.
- Display available food items.
- Create and manage customer orders.
- Add multiple food items to an order.
- Calculate order totals.
- Generate bills.
- Store and retrieve restaurant records from SQL Server.
- Validate user input.
- Perform database operations using SQL queries and stored procedures.

## Project Structure

The project is organized into the following main components:

### 1. Frontend

The frontend is developed using C# Windows Forms.

It provides the graphical user interface through which users can interact with the restaurant management system.

### 2. Backend

C# handles the application logic, including:

- Managing orders.
- Processing selected menu items.
- Calculating totals.
- Communicating with the database.

### 3. Database

Microsoft SQL Server is used to store and manage the system's information.

The database contains tables for restaurant operations, such as menu items, orders, order details, and payments.

## Database Features

The database is designed using SQL Server and includes:

- Primary Keys
- Foreign Keys
- Identity Columns
- Constraints
- Stored Procedures
- User-Defined Functions
- Data Validation

### Stored Procedures

Stored procedures are used to perform database operations such as inserting, updating, deleting, and retrieving records.

### User-Defined Functions

SQL functions are used to perform reusable calculations and return specific values or result sets.

## Database Connection

The project uses Windows Authentication to connect to Microsoft SQL Server.

Example connection string:

```csharp
Data Source=.;Initial Catalog=RestaurantDB;Integrated Security=True;TrustServerCertificate=True;
```

The database name and server instance should match the local SQL Server configuration.

## How to Run the Project

1. Install Visual Studio.
2. Install Microsoft SQL Server.
3. Open SQL Server Management Studio.
4. Execute the database creation SQL script.
5. Create the required database tables and database objects.
6. Open the C# project in Visual Studio.
7. Check the SQL Server connection string.
8. Build the solution.
9. Run the application.

## Project Objectives

- Reduce manual restaurant management work.
- Improve order management.
- Maintain organized restaurant records.
- Simplify billing and total calculations.
- Understand practical implementation of C# and SQL Server.
- Apply database concepts in a real-world application.

## Conclusion

The Restaurant Management System demonstrates the practical use of C# Windows Forms and Microsoft SQL Server in developing a desktop application.

It combines graphical user interface development, database connectivity, SQL programming, and application logic to provide a structured approach to restaurant management.

---

**Project Type:** Semester Project  
**Domain:** Database Management System  
**Language:** C#  
**Database:** Microsoft SQL Server
