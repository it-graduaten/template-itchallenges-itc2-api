# template-itchallenges-itc2-api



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
