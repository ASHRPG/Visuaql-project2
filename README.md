# ASP.NET MVC Sample App

This project is a minimal ASP.NET MVC scaffold demonstrating:
- Form with seven fields (Name, Email, Mobile, Address, Gender, State autocomplete, Hobbies multi-select)
- Server and client validation
- State autocomplete bound from database
- Save, Update, Delete via AJAX
- Grid listing saved records and row-click detail modal

Requirements:
- Visual Studio (2015+ or newer) with ASP.NET tooling
- SQL Server 2014 (Microsoft Management Studio)



Notes:
- Validation messages show in a popup modal when client validation fails.
- State autocomplete calls the `/Home/StatesAutocomplete` endpoint which returns values from the `States` table.
