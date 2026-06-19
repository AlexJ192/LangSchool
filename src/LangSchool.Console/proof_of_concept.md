# Proof of concept

### **Rad sa neprimitivnim tipovima u generičkim tabelama**
Implementirana je generička klasa `GenericTable<T>`‚ koja pomoću refleksije dinamički prikazuje bilo koji primitivni tip podataka u obliku tabele. 

Podržani su svi primitivni tipovi podataka: 

* `int`, 
* `long`, 
* `short`, 
* `double`,
* `float`, 
* `string`, 
* `bool`, 
* `DateTime` i 
* `DateOnly`.



Međutim, kada neki objekat u sebi sadrži druge objekte (kao što objekat `Course` ima svojstvo `Teacher`, koje je objekat klase `Teacher`) nailazi se na problem, jer će refleksija to svojstvo prepoznati, ali neće znati da ga prikaže, odnosno pozvaće `ToString()` metodu, koja će ispisati nešto slično `LangSchool.Domain.Teacher`, što korisniku ništa neće značiti. 

Ovaj problem će se pojavljivati u svim entitetima u kojima se često pojavljuju neprimitivni tipovi, koji predstavljaju drugu klasu (kompoziciju).


Problem rada sa neprimitivnim tipovima se može rešiti na više načina:

1. **Odabirom najvažnijeg polja za prikaz**

Ovaj pristup bi podrazumevao da se umesto prikazivanja celog objekta, refleksijom pronađe identifikaciono polje tog objekta ili ime. Na primer, ukoliko bi u pitanju bio predavač, za taj objekat bi bilo odabrano njegovo ime i prezime za prikaz pozivom `GetProperty("Name")`, umesto obične `ToString()` metode.

2. **Dodavanjem oznake za atribut**

Ovaj pristup bi uključivao definisanje posebne oznake iznad tipa. Na primeru predavača, iznad `public Teacher Teacher {get; set;}` može se dodati atribut `[TableDisplayProperty("FullName")]` koja bi generičkoj tabeli implicirala da umesto celog predavača prikaže samo njegovo puno ime.

3. **Rekurzivnim prikazom**

Poslednji pristup bi podrazumevao da umesto pokušaja da složeni objekat ugradimo u jednu ćeliju tabele, rekurzivno pozovemo istu generičku tabelu za složeni tip i prikažemo njegove podatke odvojeno. Ovaj prikaz predstavlja najdetaljnije rešenje, ali nekad bi mogao da napravi tabelu prevelikom.

Kako u projektu ne posedujemo klase koje sadrže neprimitivne tipove, biće implementirana demo klasa Kursa koja će služiti za demonstraciju rada sa složenim tipovima.
U okviru demonstracije, implementiran je atribut `[TableDisplayProperty("PropertyName")]` koji se postavlja iznad polja koje predstavlja složeni tip. 
Biće implementirana metoda `IsComplexType()` koja će proveravati da li je tip složen. Nakon toga biće implementirana metoda `GetComplexDisplayValue()` koja će za složeni tip dohvatiti vrednost za prikaz naveden unutar oznake `[TableDisplayProperty("PropertyName")]`. Ukoliko ne pronađe atribut, pokušaće da nađe Ime ili Id.
Refleksija potom čita ovaj atribut i umesto `ToString()` prikazuje traženo polje složenog tipa.
Primer je realizovan preko klasa `DemoCourse` i `DemoTeache` i pokreće se unutar direktorovog konzolnog menija.

### Rad sa neprimitivnim tipovima u generičkim formama
Prilokom stvaranja novog entiteta ili menjanja postojećeg, nailaskom na složeni tip, generička forma bi trebala prikazati sve entitete tog tipa u svrhu lakšeg odabira. Na primer, prilikom kreiranja kursa, korisnik bi trebao da izabere predavača iz liste svih predavača. Eventualno, ukoliko entitet ne postoji, korisnik bi trebao da ima mogućnost da ga kreira.
