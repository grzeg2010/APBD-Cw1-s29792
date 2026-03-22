# Uczelniana wypożyczalnia sprzętu IT

Aplikacja umożliwiająca wypożyczanie sprzętów komputerowych oraz śledzenie stanu wypożyczalni.

## Uruchamianie
Wymagania:
- [Dotnet 9.0](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) - wybierz **SDK** (tabelki po lewej stronie
(lub na górze w przypadku ekranu telefonu)) odpowiednie dla swojego systemu operacyjnego

Pobierz to repozytorium
```shell
git clone https://github.com/grzeg2010/APBD-Cw1-s29792.git
```
Następnie, będąc w lokalizacji tego pliku README.md uruchom w terminalu następujące polecenie
```shell
cd APBD-Cw1-s29792
dotnet run APBD-Cw1-s29792.csproj 
```

## Uzasadnienie decyzji projektowych
Logika została oddzielona od modelu domenowego zgodnie z założeniami.
Interfejs konsolowy, ponieważ na razie jest prosty, występuje w klasie Program.

Klasy dziedziczą z klas abstrakcyjnych. Klasy abstrakcyjne występują, ponieważ mamy wyraźny podział na obiekty,
które łączą wspólne cechy. Każdy jest użytkownikiem, ale nikt nie może być "czystym użytkownikiem".
Mamy wyraźny podział na studentów i pracowników uczelni.

Interfejsy zostały zastosowane dla wszystkich serwisów w celu zachowania luźnego couplingu.
Przydaje się, gdy niektóre serwisy współdziałają ze sobą.

Nieprawidłowe zachowanie aplikacji będzie ogłaszane przez Exceptions. 
Można je wyraźnie oddzielić do innych plików na każdy przypadek.

### Przykłady kohezji, couplingu i odpowiedzialności klas
#### Kohezja
Przykładem zadbania o wysoką kohezję jest serwis raportowania.  
Zawiera on metody listowania obiektów, które na pierwszy rzut oka możnaby zamieścić w tych właśnie obiektach.
Jednak w takim przypadku, te obiekty nie spełniały by jednej funkcji - obsługi powiązanych modeli.
Odpowiedzialność za filtrowanie obiektów spełniających podane wymagania spada na oddzielny serwis,
który zajmuje się tylko i wyłącznie tym.

#### Coupling
Luźny coupling widać również w serwisach.
Serwis raportowania, który wymaga danych użytkowników i sprzętów nie odnosi się do klas serwisowych tych elementów.
Odnosi się do interfejsów tych serwisów. Zmiana klas EquipmentService i UserService
nie powinny zaburzać działania RentalService.

#### Odpowiedzialności klas
Przykładem może być użycie zewnętrznych enumów w klasie Rental.
Gdy zmieniają się założenia biznesowe dotyczące maksymalnej ilości wypożyczonych sprzętów,
to nie musimy edytować klasy Rental. Wystarczy, że zaktualizujemy wartości enumów.

### Podział klas
Klasy są podzielone ze względu na:
- logikę biznesową (serwisy)
- dane i ich strukturę (modele)
- obsługę błędów/wyjątków (exceptions)

Dodatkowo dodano enums, które pozwalają łatwo zmienić pewne reguły takie jak:
- ile sprzętów w jednym momencie może wypożyczać użytkownik danego typu
- jakie są ceny bazowe (za dzień) wypożyczenia, jakie są opłaty dodatkowe za opóźniony zwrot
