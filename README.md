# 📚 Library Management System

This is a simple **Library Management System** built using **ASP.NET Razor Pages**. It allows users to browse books, borrow and return them, and allows admins to manage the system.

---

## 🌟 What You Can Do

### Visitors
- Can view the list of books.
- Can search for books.
- Cannot borrow or return books.

### Registered Users
- Can log in with username and password.
- Can see available books.
- Can borrow books.
- Can return books.
- Each user only sees the books they borrowed.

### Admins
- Can log in with admin account.
- Can add, edit, or delete books.
- Can see all books in the system.

---

## 🧾 How It Works

- Book data is stored in `books.txt`.
- Borrowed books are tracked in `borrowed.txt`.
- When a user borrows a book, it is recorded with their username.
- The system checks which books each user borrowed before showing them.

---

## 🛠️ Technologies Used

- ASP.NET Razor Pages (.NET Core)
- C# Language
- HTML & CSS
- File-based storage (TXT files)

---

## 📂 Files

- `books.txt` → Stores the list of all books.
- `borrowed.txt` → Stores borrowing records with usernames.
- Razor Pages (`.cshtml`) → Pages for register, login, dashboard, etc.
- C# Files → Backend logic (models, handlers)

---

## 🧪 How to Run It

1. Open the solution in **Visual Studio**.
2. Press `F5` or click **Start Debugging**.
3. Use `http://localhost:xxxx` to open the website.
4. Register as a user or login as admin.

---

## ✅ Features Summary

| Role     | View Books | Search | Borrow | Return | Manage Books |
|----------|------------|--------|--------|--------|--------------|
| Guest    |  ✅        | ✅    | ❌    | ❌     | ❌          |
| User     |  ✅        | ✅    | ✅    | ✅     | ❌          |
| Admin    |  ✅        | ✅    | ❌    | ❌     | ✅          |

---

## 👤 Author

Made by **[Yasmin Hababa]**  

