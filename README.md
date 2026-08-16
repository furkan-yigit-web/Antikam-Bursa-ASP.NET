# Antikam Bursa

Antikam Bursa is a full-stack e-commerce web application developed as my final project for the Butgem Software Development Course.

The project was designed around an antique and vintage marketplace where customers can browse products and place orders, while vendors and administrators can manage products, orders, users, and business-related data through dedicated panels.

This project represents an important milestone in my transition into software development, as it allowed me to bring together the concepts I learned throughout the course into a complete web application.

## 🚀 Project Overview

Antikam Bursa is built using ASP.NET MVC 5 with C# and follows an MVC-based architecture.

The application includes separate experiences and management capabilities for:

- Customers
- Vendors
- Administrators

The main goal of the project was not only to create an e-commerce interface, but also to implement the backend logic, database operations, authentication, authorization, session management, filtering, reporting, and administrative functionality required by a real-world web application.

## 🛠️ Technologies Used

### Backend
- C#
- ASP.NET MVC 5
- Object-Oriented Programming (OOP)
- Entity Framework
- LINQ
- Asynchronous programming with `async/await`

### Database
- Microsoft SQL Server
- T-SQL
- Entity Framework database operations

### Frontend
- HTML5
- CSS3
- JavaScript
- Razor / CSHTML
- Responsive web design

### Reporting
- SAP Crystal Reports
- PDF report generation

### Development Tools
- Visual Studio 2019
- Git
- GitHub

## ✨ Main Features

### 👤 Customer System

Customers can:

- Create an account
- Log in to their accounts
- Browse products
- Browse products by category
- View product details
- Add products to their shopping cart
- Remove products from the cart
- Place orders
- View their order-related information

### 🏪 Vendor System

Vendors have their own management area where they can:

- Log in securely
- Manage their products
- View incoming orders
- Monitor order statuses
- Filter orders
- View sales-related information
- Generate reports
- View graphical sales/order statistics

### 👨‍💼 Administrator System

The administrator panel provides centralized management functionality, including:

- Vendor management
- Customer management
- Product management
- Category management
- Order management
- Order filtering
- Vendor-specific order tracking
- Reporting
- Statistical and graphical data analysis

## 🔐 Authentication & Authorization

The application contains separate login systems for customers, vendors, and administrators.

Session-based authentication is used to maintain logged-in users and control access to different areas of the application.

Different user types have access to different parts of the application according to their roles.

For example:

- Customers can access customer-related functionality.
- Vendors can access their own management panel.
- Administrators can access centralized management functionality.

## 🛒 Shopping Cart

The project includes a session-based shopping cart system.

Users can add products to their cart and remove them before completing an order.

The cart keeps track of product information and quantities and is used when creating orders.

## 📦 Product & Order Management

Products are organized through categories and can be managed through the relevant management panels.

The order system keeps track of information such as:

- Product
- Customer
- Vendor
- Quantity
- Unit price
- Order status
- Order date

Orders can also be filtered according to different criteria, such as order status and time periods.

## 📊 Reporting & Data Visualization

One of the more advanced parts of the project is the reporting system.

Crystal Reports is used to generate PDF reports from application data.

The application can generate reports containing information such as:

- Order ID
- Customer
- Vendor
- Product
- Quantity
- Unit price
- Order status
- Order date
- Total amount

The project also includes graphical reporting for analyzing orders over time.

For example, order data can be grouped by month and used to display:

- Number of orders
- Total quantity of products sold
- Total sales amount
- Vendor-based statistics

These reports can be exported as PDF documents.

## 🗄️ Database & Data Access

The application uses Microsoft SQL Server as its database system.

Entity Framework is used for database access and communication between the application and the database.

LINQ is used for querying and filtering data.

The project also makes use of asynchronous database operations where appropriate, including methods such as:

- `ToListAsync()`
- `FirstOrDefaultAsync()`
- `FindAsync()`

This helped me gain practical experience working with relational databases and ORM-based data access.

## 🧩 MVC Architecture

The application follows the Model-View-Controller architecture provided by ASP.NET MVC 5.

### Models
Models represent the application's data and business entities.

Examples include:

- Customer
- Vendor
- Product
- Category
- Order

Additional model classes are used when data needs to be shaped specifically for reporting and graphical analysis.

### Views

Razor views (`.cshtml`) are used to create the application's user interfaces.

Different layouts and views are used for customer, vendor, and administrator areas.

### Controllers

Controllers handle:

- HTTP requests
- Database operations
- Filtering
- Authentication-related operations
- Business logic
- Report generation
- Communication between models and views

## 📄 Reporting Models

For Crystal Reports, dedicated model classes are used to provide the report with the exact data structure it needs.

For example, a report model can combine information from multiple related entities such as:

```text
Order
 ├── Customer
 ├── Vendor
 └── Product
