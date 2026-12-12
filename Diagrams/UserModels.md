# מודלים והרשאות משתמשים

```mermaid
classDiagram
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
    class AppSession {
        +int? UserId
        +string? DisplayName
        +UserRole Role
        +bool IsAdmin
        +SignIn(User authenticatedUser)
        +SignOut()
    }
    class UserRole {
        <<enumeration>>
        Guest
        Registered
        Admin
    }
    class AuthResult {
        +bool IsSuccess
        +string? ErrorMessage
    }
```

`User` מייצג רשומה בטבלת `Users`. השדה `Username` ייחודי. `PasswordHash` מיועד לגיבוב מומלח של הסיסמה.

`AppSession` שומר בזיכרון את מזהה המשתמש המחובר, שמו ותפקידו. מצב אורח מייצג שימוש באפליקציה ללא חשבון מחובר. `AuthResult` מעביר את תוצאת האימות למסך.

סקריפט [יצירת הטבלה](../Queries/CreateMyProjectDB.sql) מיועד ל־SQLite. הוא יוצר את הטבלה ואת האינדקס הייחודי וניתן להריץ אותו שוב על אותו מסד.
