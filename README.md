# Contacts Management App (C# Windows Forms, 3-Tier)

A desktop application for managing contacts, built with **C#, Windows Forms and SQL Server** using a **3-tier architecture**: Presentation Layer, Business Layer and Data Access Layer.

## Features

- **Contacts list** shown in a grid, loaded from the database
- **Live search and filter:** type in the search box to filter by ID, first name, last name, email, phone, address or country
- **Add a new contact:** first name, last name, email, phone, address, date of birth, country and a photo
- **Edit a contact:** right-click a row and choose *Edit*
- **Delete a contact:** right-click a row and choose *Delete*, with a confirmation message
- **Contact photo:** choose an image for the contact, or remove it
- **Input validation:** required fields, numbers-only phone and a valid email format, with error icons next to the wrong fields
- **Countries** loaded from the database into a drop-down list

## Architecture

```
App_PresentationLayer   →   ContactsBusinessLayer0   →   ContactsDataLayer   →   SQL Server
(Windows Forms UI)          (business objects)           (ADO.NET queries)       (ContactsDB)
```

| Layer | Project | Main classes |
|---|---|---|
| Presentation | `App_PresentationLayer` | `Form1` (contacts list, search, edit/delete menu), `Form2` (add / edit contact) |
| Business | `ContactsBusinessLayer0` | `clsContactsBus`, `clsCountriesBus`: objects with `Find`, `Save` (add or update), `Delete`, `List` |
| Data Access | `ContactsDataLayer` | `clsContactsData`, `clsCountriesData`: parameterized SQL queries with ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`) |

Each layer only talks to the layer below it: the forms never touch the database directly.

## Technologies

- C# / .NET Framework 4.7.2
- Windows Forms
- ADO.NET with SQL Server (parameterized queries)
- 3-tier architecture

## How to run

1. **Create the database:** open `Database/ContactsDB.sql` in SQL Server Management Studio and run it. It creates the `ContactsDB` database with the `Countries` and `Contacts` tables, plus sample data.
2. **Check the connection string** in `ContactsDataLayer/Class2.cs`. The default uses Windows authentication on the local server:

   ```
   Server=.; Database=ContactsDB; Integrated Security=True;
   ```

   If you use a named instance (for example SQL Express), change `Server=.` to `Server=.\SQLEXPRESS`.
3. Open `ContactsApp.sln` in Visual Studio.
4. Make sure `App_PresentationLayer` is the startup project, then press `F5`.

## Database

| Table | Columns |
|---|---|
| `Countries` | `CountryID`, `CountryName` |
| `Contacts` | `ContactID`, `FirstName`, `LastName`, `Email`, `Phone`, `Address`, `DateOfBirth`, `CountryID` (foreign key to `Countries`), `ImagePath` |

> The sample contacts in the script are fictional.
