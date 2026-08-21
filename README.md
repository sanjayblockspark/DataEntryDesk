# DataEntryDesk

DataEntryDesk is a clean, production-ready Windows Desktop Data Entry Application built with C# and .NET 8 using Windows Forms and MS Access database (.accdb).

## Technologies Used
- **C# & .NET 8 (WinForms)**
- **MS Access Database** via System.Data.OleDb
- **QuestPDF** for professional PDF report generation
- **Serilog** for application logging

## Project Structure
- `Forms/`: UI Windows Forms & Designers.
- `Models/`: Domain entities and ViewModels.
- `Data/`: Central database connection, initialization, and repository classes.
- `Services/`: Business services (validations, transactional saves, sequential number generator, print & PDF services).
- `Helpers/`: Indian currency formatter, styling, and validation helpers.
- `Database/`: Folder containing the Access `.accdb` file.

## Requirements
To run this application, you must install the **Microsoft Access Database Engine 2016 Redistributable (32-bit/x86)** on the host machine to match the application architecture:
[Download link](https://www.microsoft.com/en-us/download/details.aspx?id=54920)

## How to Build & Run
Run the following command from the project root:
```powershell
dotnet run --configuration Release
```
On startup, the application checks if the database exists under `Database/DataEntryDesk.accdb` and automatically creates all required tables, indexes, and sequential generator records.
