# שפיץ — מחלקות המודל ומסד הנתונים

לכל משתמש בשפיץ רשימת מורים אישית. כל רשומת מורה שייכת למשתמש אחד, וכל שיעור נקבע עם מורה אחד. אפשר להוסיף מורה לרשימה גם לפני שקובעים איתו שיעור.

## תרשים מחלקות UML

```mermaid
classDiagram
    class User {
        +int Id
        +string Username
        +string PasswordHash
        +string FullName
        +string Email
        +UserRole Role
        +bool IsAdmin
    }
    class Teacher {
        +int Id
        +int UserId
        +string Name
        +string Subject
    }
    class Lesson {
        +int Id
        +int TeacherId
        +DateTime StartsAt
        +LessonStatus Status
    }
    class AppSession {
        <<static>>
        +User? CurrentUser$
        +UserRole CurrentRole$
        +bool IsAdmin$
    }
    class AuthResult {
        +bool IsSuccess
        +string ErrorMessage
        +User? AuthenticatedUser
    }
    class UserRole {
        <<enumeration>>
        Guest = 0
        Registered = 1
        Admin = 2
    }
    class LessonStatus {
        <<enumeration>>
        Pending = 0
        Confirmed = 1
        Cancelled = 2
    }
    User "1" -- "0..*" Teacher : UserId
    Teacher "1" -- "0..*" Lesson : TeacherId
    User --> UserRole : Role
    Lesson --> LessonStatus : Status
    AppSession --> "0..1" User : CurrentUser
    AppSession --> UserRole : CurrentRole
    AuthResult --> "0..1" User : AuthenticatedUser
```

המאפיין `User.IsAdmin` מחושב לפי התפקיד ומסומן ב־`[Ignore]`. המחלקה `AppSession` שומרת בזיכרון את המשתמש המחובר ומחזירה הרשאת אורח כשאין משתמש מחובר. המחלקה `AuthResult` מחזירה את תוצאת האימות, את המשתמש במקרה של הצלחה או הודעה במקרה של שגיאה.

## תרשים טבלאות SQLite

```mermaid
erDiagram
    Users ||--o{ Teachers : UserId
    Teachers ||--o{ Lessons : TeacherId
    Users {
        INTEGER Id PK
        TEXT Username UK
        TEXT PasswordHash
        TEXT FullName
        TEXT Email
        INTEGER Role
    }
    Teachers {
        INTEGER Id PK
        INTEGER UserId FK
        TEXT Name
        TEXT Subject
    }
    Lessons {
        INTEGER Id PK
        INTEGER TeacherId FK
        INTEGER StartsAt
        INTEGER Status
    }
```

השדה `Teachers.UserId` מפנה אל `Users.Id` והשדה `Lessons.TeacherId` מפנה אל `Teachers.Id`. כך אפשר למצוא את השיעורים של כל משתמש דרך רשימת המורים שלו. מועד השיעור נשמר ביחידות זמן של ‎.NET‎ ‏(`Ticks`). ברירת המחדל לחשבון חדש היא משתמש רשום ולשיעור חדש היא המתנה לאישור.

כשאכיפת המפתחות הזרים פעילה, מחיקת מורה מהרשימה מוחקת את השיעורים המקושרים אליו. מחיקת משתמש מוחקת את רשומות המורים שלו ואת השיעורים שלהם.

[מחלקות המודל](../FinalProjectGS/MauiApps/FinalAppGS/Models/) · [סקריפט יצירת הטבלאות](../Queries/CreateMyProjectDB.sql)
