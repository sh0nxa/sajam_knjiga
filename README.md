# Sajam knjiga

Projekat iz predmeta Osnove informacionih sistema i softverskog inženjerstva (2026/2027).
Aplikacija je namijenjena referentu sajma knjiga: vodi evidenciju o posjetiocima, autorima, knjigama, izdavačima i kupovinama.

Rađeno u C#-u (.NET 8), sa WPF grafičkim interfejsom. Konzolna aplikacija iz prve kontrolne tačke je i dalje tu i koristi iste podatke.

## Kako pokrenuti
1. Otvorite `SajamKnjiga.sln` u Visual Studio-u.
2. Ctrl+F5 i to je to, pokreće se WPF aplikacija.

Za konzolnu aplikaciju: desni klik na `SajamKnjiga.ConsoleApp` → Set as Startup Project.

WPF radi samo na Windowsu. Ako na računaru imate samo noviju verziju .NET-a, obje aplikacije će se svejedno pokrenuti.

## Šta aplikacija može
- prikaz posjetilaca, autora i knjiga u tabelama
- dodavanje, izmjena i brisanje posjetilaca, autora i knjiga, uz provjeru unosa
- pretraga tabele u otvorenom tabu
- pregled izdavača (File → Open → Izdavači)

Izdavači i kupovine se za sada uređuju samo kroz konzolu.

### Pretraga
Riječi se razdvajaju zarezom, a velika i mala slova su svejedno. Prazan upit prikazuje sve.

| Tab | Upit |
|---|---|
| Posetioci | `prezime` ili `prezime, ime` ili `broj karte, ime, prezime` |
| Autori | `prezime` ili `prezime, ime` |
| Knjige | dio naziva ili dio ISBN-a |

## Šta se gdje nalazi
- `SajamKnjiga.Core` – "mozak" aplikacije:
  - `Models` – Posetilac, Autor, Knjiga, Izdavac, Kupovina, Adresa
  - `Serialization` i `Storage` – čitanje i pisanje CSV fajlova
  - `DAO` – po jedan DAO za svaki entitet, plus dva za veze (knjiga–autor i lista želja)
  - `Services` – po jedan servis za svaki entitet, paze na pravila (npr. šta smije da se obriše)
  - `Controllers` – veza između prozora i servisa
  - `Observer` – obavještava prozor kad se podaci promijene
- `SajamKnjiga.WPF` – grafički interfejs:
  - `DTO` – podaci za prikaz i provjera unosa
  - `View` – dijalozi i forme
- `SajamKnjiga.ConsoleApp` – konzolni meniji iz prve kontrolne tačke
- `Data` – CSV fajlovi sa podacima (separator je `|`)

Kad korisnik nešto promijeni, poziv ide ovako: prozor → kontroler → servis → DAO → CSV fajl. Zatim Observer javi glavnom prozoru da osvježi tabele.

Dio koda je urađen po uzoru na primjere sa vježbi (CRUDExample, MVCExample, ValidationExample). To je naznačeno i komentarima u kodu.

## Podaci
Svi podaci se čuvaju u folderu `Data`, u korijenu repozitorijuma.
Ubacio sam i testne podatke da ne krećete od nule: 5 posjetilaca, 4 autora, 3 izdavača, 6 knjiga, 8 kupovina i par stavki na listama želja.

## Podjela posla
Projekat radim sam.

| Član tima | Kontrolna tačka 1 | Kontrolna tačka 2 |
|---|---|---|
| Djordje Gusic | sve: model, serijalizacija i konzolni CRUD za sve entitete | sve: WPF aplikacija, MVC, Observer i DTO |