# 📌 Participant Management System (VB.NET OOP Project)

## 📖 Project Overview

This project is a **school IT assignment** focused on applying **Object-Oriented Programming (OOP)** principles using **VB.NET** in Visual Studio.

The system models a simple **participant management process** for an organisation, allowing basic handling of participant registration and staff interaction in a structured and object-oriented way.

---

## 🎯 Purpose

The goal of this project is to demonstrate a clear understanding of:

* Object-Oriented Programming concepts
* Class design and relationships
* Inheritance and encapsulation
* Basic system modelling using UML

The system simulates how an organisation can manage people (participants and staff) in a clean and scalable way.

---

## 🧱 System Design

The system is built around **three core classes**:

### 1. Person (Base Class)

Represents a general person and stores shared information such as:

* ID
* Full Name
* Phone Number
* Date of Birth

This class provides a reusable foundation for other classes.

---

### 2. Participant (Child Class)

Inherits from `Person` and represents individuals registered in a programme.

Key features:

* Participant type (e.g., student, trainee)
* Programme name
* Registration date
* Status (active/cancelled)

Includes functionality to:

* Register a participant
* Display participant details
* Cancel registration

---

### 3. Staff (Child Class)

Also inherits from `Person` and represents staff members within the system.

Key features:

* Role
* Department

Includes functionality to:

* View participants in the system

---

## 🔗 Key OOP Concepts Used

* **Inheritance**
  `Participant` and `Staff` inherit from the `Person` class to reuse common attributes and methods.

* **Encapsulation**
  Attributes are kept private and accessed through public methods.

* **Abstraction**
  Each class focuses only on its specific responsibility.

* **Class Relationships**
  A relationship exists between `Staff` and `Participant`, where one staff member can manage multiple participants.

---

## ⚙️ Technologies Used

* **Language:** VB.NET
* **IDE:** Visual Studio
* **Paradigm:** Object-Oriented Programming (OOP)

---

## 🚀 How It Works

1. A `Participant` can be created and registered into a programme.
2. Participant details can be viewed and managed.
3. A `Staff` member can view participants within the system.

The system is intentionally kept simple to focus on **core OOP principles rather than complex business logic**.

---

## 📌 Notes

This project is designed for **learning and demonstration purposes**.
It does not include advanced features such as databases, user interfaces, or persistent storage.

---

## 🧠 What I Learned

* Designing clean and simple class structures
* Applying inheritance effectively
* Translating UML diagrams into working code
* Keeping systems simple while still meeting requirements

---

## 📎 Conclusion

This project demonstrates a foundational understanding of **OOP design and implementation** in VB.NET. It highlights how real-world systems can be broken down into logical classes and relationships, even at a beginner level.

---
