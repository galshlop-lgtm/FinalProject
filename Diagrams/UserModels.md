# מודלים ומסד נתונים של יומן הקריאה

יומן הקריאה מאפשר למשתמשים לארגן ספרים ברשימות אישיות ולסמן אילו ספרים כבר קראו.

## תרשים מחלקות

```mermaid
classDiagram
    User "1" -- "0..*" ReadingList : owns
    ReadingList "1" -- "0..*" Book : contains
    User --> UserRole
    AppSession --> UserRole
    AppSession ..> User : SignIn
    class User {
        +int Id
        +string Username
        +string FullName
        +string Email
        +string PasswordHash
        +UserRole Role
    }
    class UserRole {
        <<enumeration>>
        Guest
        Registered
        Admin
    }
    class ReadingList {
        +int Id
        +int UserId
        +string Name
    }
    class Book {
        +int Id
        +int ReadingListId
        +string Title
        +string Author
        +bool IsRead
    }
    class AppSession {
        +int? UserId
        +string? DisplayName
        +UserRole Role
        +bool IsAdmin
        +SignIn(User authenticatedUser)
        +SignOut()
    }
    class AuthResult {
        +bool IsSuccess
        +string? ErrorMessage
    }
```

## תרשים טבלאות

```mermaid
erDiagram
    USERS ||--o{ READING_LISTS : owns
    READING_LISTS ||--o{ BOOKS : contains
    USERS {
        integer Id PK
        text Username UK
        text FullName
        text Email
        text PasswordHash
        integer Role
    }
    READING_LISTS {
        integer Id PK
        integer UserId FK
        text Name
    }
    BOOKS {
        integer Id PK
        integer ReadingListId FK
        text Title
        text Author
        boolean IsRead
    }
```

כל רשימת קריאה שייכת למשתמש אחד. כל רשומת ספר שייכת לרשימה אחת וכוללת שם ספר, שם מחבר וסימון קריאה. סקריפט ה־SQL מגדיר מחיקה מדורגת. כאשר אכיפת המפתחות הזרים פעילה, מחיקת משתמש מוחקת את הרשימות שלו ומחיקת רשימה מוחקת את רשומות הספרים שלה. יש להפעיל `PRAGMA foreign_keys = ON` בכל חיבור SQLite.

טבלת `Users` מיועדת לחשבונות רשומים ולמנהלים. מצב אורח מיוצג בזיכרון באמצעות `AppSession`, שמחזיק את מזהה המשתמש, שמו ותפקידו לאחר התחברות. `AuthResult` מחזיר לשכבת התצוגה את תוצאת האימות.

[סקריפט יצירת הטבלאות ב־SQLite](../Queries/CreateMyProjectDB.sql)
