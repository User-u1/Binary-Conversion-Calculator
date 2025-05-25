# Practical Work 2 – Binary Conversion Calculator

## Table of Contents
1. [Introduction](#introduction)
2. [Description](#description)
   - [System Overview](#system-overview)
   - [Class Diagram](#class-diagram)
3. [Problems Faced](#problems-faced)
4. [Conclusions](#conclusions)

---

## Introduction

This document provides a detailed description of the development process, design, and decisions taken during the creation of a GUI-based binary conversion calculator using .NET MAUI.

---

## Description

### System Overview

The solution consists of a multi-page application that supports the following features:

- **Login Page**: Allows users to access the system.
- **Register Page**: Collects name, username, and password with validation. Users must agree to the data protection policy.
- **Password Recovery Page**: Provides a mechanism for users to recover their password.
- **Conversor Page**: Acts as the calculator where users can input values, select a conversion operation, and view results.
- **Operations Page**: Displays user information including the number of conversions performed.

User data is stored in a `users.json` file and includes fields like name, username, password, and operations count.

### Technologies Used

- **.NET MAUI**
- **C#**
- **XAML** for UI layout
- **JSON** for data persistence

### Key Design & Development Decisions

- **MVVM Pattern** was partially followed for UI and code-behind separation.
- **Input validation** for formats like binary, decimal, etc., is handled in the backend conversion logic.
- Conversion classes were reused from a console-based application and integrated into the MAUI app.
- Each screen is implemented as a separate `ContentPage` for modularity.
- Navigation is handled using `Navigation.PushAsync()` and `Navigation.PopAsync()` for a fluid user experience.
- **Popup alerts** are used for invalid input or login errors.

### Class Diagram

![Class Diagram](./PracticalWork2/PracticalWork2/Files/class-diagram.png)

---

## Problems Faced

- **Integrating Console Logic into MAUI**: The conversion logic was originally written for a console app using `Console.ReadLine()` and `Console.WriteLine()`, but had to be changed to work with input fields and labels in a visual app.
- **UI Responsiveness**: Adjusting layout and alignment so the app looks and works well on different screen sizes and devices.
- **Validation**: Making sure the entered values for conversions and passwords are correct.
- **State Management**: Managing user login state and data passing between pages.
- **Syntax**: At the beginning, the code contained issues that were difficult to identify.


---

## Conclusions

- The project successfully transformed a console-based number system converter into a complete cross-platform graphical application using .NET MAUI. It includes essential features such as user registration, login with password recovery, input validation, and persistent storage of user data. Once authenticated, users can perform various number system conversions through an intuitive interface and view their operation history.
- Lessons learned:
  - The implementation required integrating backend conversion logic with frontend components.
  - Handling user state across multiple pages.
  - Enforcing validation rules for secure data handling.

---

