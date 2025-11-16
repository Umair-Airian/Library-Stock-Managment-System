# Library Stock Managment System

A Windows Forms–based application for managing library books, built using **C# (.NET WinForms)** and **SQL Server**.
It provides core CRUD features for maintaining book records efficiently.

---

##  **Features**

###  **Add New Books**

* Title, Author, Publisher
* Category
* ISBN
* Quantity
* Price
* Rack No
* Date Added

###  **View Books**

* Display all books in a DataGrid
* Search and filter capabilities

###  **Update Book Details**

* Modify existing book information
* Safe editing with validation

###  **Delete Books**

* Remove a book using its Book ID
* SQL parameterized queries for safety
* Confirmation messages

---

##  **Tech Stack**

| Component   | Technology                               |
| ----------- | ---------------------------------------- |
| Frontend    | Windows Forms (.NET Framework / .NET 6+) |
| Backend     | C#                                       |
| Database    | SQL Server (Express)                     |
| Data Access | Microsoft.Data.SqlClient                 |

---

##  **Project Structure**

```
/Library Stock Management System
│
├── AddBookForm.cs
├── ViewBookForm.cs
├── UpdateBook.cs
├── DeleteBook.cs
├── App.config
├── README.md
└── SQL Scripts (optional)
```

---

##  **Database Setup**

Create the database:

```sql
CREATE DATABASE LibraryStockDB;
```

Create the **Books** table:

```sql
CREATE TABLE Books (
    BookId INT PRIMARY KEY IDENTITY,
    Title VARCHAR(200),
    Author VARCHAR(150),
    Publisher VARCHAR(150),
    Category VARCHAR(100),
    ISBN VARCHAR(50),
    Quantity INT,
    Price INT,
    RackNo VARCHAR(50),
    DateAdded DATE
);
```

---

##  **SQL Connection String**

Update your connection string if needed:

```csharp
Data Source=DESKTOP-SFA0M5P\SQLEXPRESS;
Initial Catalog=LibraryStockDB;
Integrated Security=True;
Trust Server Certificate=True;
```

---

##  **Screenshots**

(Add your app screenshots here)

```
/screenshots/add-book.png
/screenshots/view-book.png
/screenshots/delete-book.png
```

---

##  **How to Run the Project**

1. Clone this repository:

```bash
git clone https://github.com/yourusername/Library-Stock-Management-System.git
```

2. Open the solution in **Visual Studio**
3. Restore NuGet packages (if required)
4. Make sure SQL Server is running
5. Run the project using **F5**

---

##  **Known Issues and Fixes**

###  SQL Connection Error (Error 26)

If you see:
**“Error Locating Server/Instance Specified”**

Fix:

* Make sure SQL Server service is running
* Enable SQL Browser
* Verify your SQL instance name
* Update connection string appropriately

---

##  **Contributing**

Pull requests are welcome!
For major changes, please open an issue first to discuss what you want to change.

---

## **License**

This project is licensed under the MIT License.

## **Author**
Muhammad Umair
