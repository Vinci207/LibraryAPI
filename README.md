# LibraryAPI

REST API do zarzadzania biblioteka.

## Technologie
- ASP.NET Core 8
- Entity Framework Core 8
- SQLite

## Uruchomienie

Otworz LibraryAPI.sln w Visual Studio i uruchom projekt
lub wykonaj polecenie dotnet run.

Baza danych oraz migracje sa stosowane automatycznie.

## Endpointy

- /authors - autorzy
- /books - ksiazki
- /books?authorId=1 - ksiazki danego autora
- /copies - egzemplarze

Kazdy zasob obsluguje operacje GET, POST, PUT i DELETE.

## Testy

W trybie Development otworz http://localhost:5182/
Testy modyfikuja dane w bazie.
