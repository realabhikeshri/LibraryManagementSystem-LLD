
# 📚 Library Management System – Low Level Design (LLD)

A  Machine Coding solution for an **in-memory Library Management System**, implemented in **C#**, following **SOLID principles**, **clean architecture**, and **real-world domain modeling**.


---

## 🚀 Features

* Book catalog management with **multiple copies**
* Member registration
* Book issue & return workflow
* Copy-level availability tracking
* Due-date based fine calculation
* Thread-safe managers
* Clean, extensible design

---

## 🧠 Problem Scope

**In Scope**

* Add books with multiple copies
* Register members
* Issue a book copy to a member
* Return a book and calculate fine
* Track active loans per member



## 🏗️ Architecture Overview

```
ConsoleApp → Application → Services → Domain
```

**Domain** contains pure business entities and rules
**Services** handle workflows and use-cases
**Application** orchestrates high-level flow
**ConsoleApp** is the runnable entry point

---


## 🧩 Core Domain Model

* **Book** → Logical book (ISBN, title, author)
* **BookCopy** → Physical copy (availability tracked here)
* **Member** → Library user
* **Loan** → Issued book record (aggregate root)

## 🔄 System Flow

1. Librarian adds a book with N copies
2. Member registers
3. Member issues a book copy
4. Loan is created with due date
5. Member returns the book
6. Fine is calculated (if overdue)

---

## 💰 Fine Calculation Logic

* Due date = Issue date + 14 days
* Fine = ₹10 per day after due date
* No fine if returned on time

Fine calculation is **isolated**, making it easy to extend or change.

---

## 🧠 Design Principles Used

* SOLID principles
* Single Responsibility Principle
* Encapsulation
* Separation of Concerns
* Thread-safe collections
* Domain-Driven Design (lite)

---

## 🧪 Thread Safety

* `ConcurrentDictionary` used for books and members
* Copy-level mutation encapsulated in services
* Safe for concurrent issue & return operations

---

## 🛠️ Tech Stack

* **Language**: C#
* **Application Type**: Console Application
* **Storage**: In-memory


---

## ▶️ How to Run

```bash
dotnet build
dotnet run
```

---


## 🌱 Possible Enhancements

* Book reservation / waitlist
* Search by title or author
* Membership borrowing limits
* Strategy pattern for fine calculation
* Persistent storage
* Notifications

---

## 👨‍💻 Author

**Abhishek Keshri**

