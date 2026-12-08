# Sportclub API

## Opdracht

De API ondersteunt het beheer van een sportclub, met onder andere sporten, leden, teams, coaches en trainingen. De opdracht bestaat uit drie delen:

1. **Code doornemen en refactoren**: bestudeer de bestaande code en refactor die met Repositories, een UnitOfWork en Mapster.
2. **Endpoints aanpassen of toevoegen**: wijzig bestaande endpoints en/of voeg nieuwe endpoints toe.
3. **Endpoints testen**: schrijf tests voor de bestaande endpoints en de endpoints die je aanpast of toevoegt.

De opdracht start met deel 1. De komende 2 weken wordt ze stapsgewijs uitgebreid met deel 2 en deel 3. Hieronder staat per deel wat er van je verwacht wordt. Hieronder vind je een overzicht met alle delen en wat je kan verwachten per onderdeel. Details over deel 2 en 3 zullen via canvas volgende weken gedeeld worden. 

### Deel 1: bestaande code doornemen en refactoren

- Bestudeer de bestaande controllers, modellen en `SportclubAPIContext`. Breng in kaart hoe gegevens worden opgehaald en opgeslagen en waar validatie en bedrijfsregels worden uitgevoerd.
- Refactor de gegevensverwerking met **Repositories**, een **UnitOfWork** en **Mapster**. Repositories verzorgen de toegang tot gegevens, de UnitOfWork brengt de repositories samen en coördineert het opslaan van wijzigingen, en Mapster verzorgt de mapping tussen entiteiten en DTO's.
- Laat controllers niet rechtstreeks met `SportclubAPIContext` werken. Houd de verantwoordelijkheden van controllers, repositories en mapping duidelijk gescheiden.
- Behoud bij deze refactoring het bestaande gedrag van de API, zoals de validatieregels, responsegegevens en HTTP-statuscodes.

### Deel 2: bestaande endpoints aanpassen en/of nieuwe endpoints toevoegen

- Breid de bestaande functionaliteit voor de API uit door endpoints aan te passen en/of nieuwe endpoints toe te voegen.
- Leg per endpoint het HTTP-werkwoord, de route, de verwachte invoer en de response vast. Gebruik DTO's voor de gegevens die de API ontvangt en terugstuurt, en map deze met Mapster.
- Valideer invoer en controleer relevante relaties en bedrijfsregels. Geef bij succes en bij fouten passende HTTP-statuscodes en responses terug, bijvoorbeeld voor ongeldige invoer, ontbrekende gegevens of een conflict.
- Pas, wanneer een wijziging dat vereist, ook het datamodel, de databaseconfiguratie en de EF Core-migraties aan.

### Deel 3: endpoints testen

- Maak Unit-tests voor de bestaande endpoints en neem ook gewijzigde of nieuwe endpoints uit deel 2 mee.
- Test per endpoint relevante succesvolle scenario's en foutscenario's, zoals ongeldige invoer, een niet-bestaand ID of een situatie die volgens de bedrijfsregels niet is toegestaan.
- Controleer niet alleen de HTTP-statuscode, maar ook de responsegegevens en — waar van toepassing — of de gegevens correct zijn opgeslagen of gewijzigd.
- Zorg dat tests onafhankelijk en herhaalbaar uitgevoerd kunnen worden, met geïsoleerde testgegevens.

## ERD Schema 
```mermaid
erDiagram
    direction TB
    Sport ||..o{ Team : "wordt beoefend door"
    Coach ||..o{ Team : "is vaste coach van"
    Lid ||--o{ Teamlidmaatschap : "heeft"
    Team ||--o{ Teamlidmaatschap : "heeft"
    Team ||..o{ Training : "traint tijdens"
    Coach ||..o{ Training : "geeft"
    Faciliteit ||..o{ Training : "biedt plaats aan"
    Lid ||--o{ Trainingsdeelname : "schrijft zich in via"
    Training ||--o{ Trainingsdeelname : "heeft"
    Lidmaatschapsformule ||..o{ Lid : "is huidige formule van"
    Lid ||..o{ Betaling : "doet"
    Lidmaatschapsformule ||..o{ Betaling : "is betaalde formule van"

    Sport {
        int Id PK
        string Naam
        string Beschrijving "optioneel"
    }

    Coach {
        int Id PK
        string Naam
        string Email
    }

    Team {
        int Id PK
        string Naam
        int SportId FK
        int CoachId FK
    }

    Teamlidmaatschap {
        int LidId PK, FK
        int TeamId PK, FK
        DateOnly LidSinds
    }

    Lid {
        int Id PK
        string Naam
        string Email
        int FormuleId FK
        DateOnly GeldigVanaf
        DateOnly GeldigTot
    }

    Faciliteit {
        int Id PK
        string Naam
        string Locatie
        int Capaciteit
    }

    Training {
        int Id PK
        int TeamId FK
        int CoachId FK
        int FaciliteitId FK
        DateTime Start
        DateTime Einde
        int Capaciteit
        Trainingsstatus Status
    }

    Trainingsdeelname {
        int TrainingId PK, FK
        int LidId PK, FK
        DateTime IngeschrevenOp
        Inschrijfstatus Inschrijfstatus
        Aanwezigheidsstatus Aanwezigheidsstatus
    }

    Lidmaatschapsformule {
        int Id PK
        string Naam
        decimal Prijs
        int DuurInMaanden
    }

    Betaling {
        int Id PK
        int LidId FK
        int FormuleId FK
        decimal Bedrag
        DateTime BetaaldOp
        string Referentie UK
    }
```
