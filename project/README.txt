Mini Bank (WinForms, .NET 8
, MySQL)

1. Run database/setup_mysql.sql in MySQL Workbench (creates the minibank database, tables, sample data).
2. Open mini.slnx in Visual Studio.
3. Edit mini/Db.cs and set your MySQL password (and user/server if different).
4. Build and run (NuGet restores MySqlConnector automatically).

Test logins:
  Admin:    ADMIN1 / admin12
  Customer: ADMIN1 / admin12 / ACC001


Ready-built app: exe\mini.exe (needs .NET 8 Desktop Runtime x64).
It connects to MySQL on localhost as root with password minibank123.
If your password is different, edit mini/Db.cs and rebuild in Visual Studio.
