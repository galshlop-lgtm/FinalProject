-- סקריפט ליצירת הטבלאות של שפיץ (SQLite)

-- טבלת המשתמשים
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    Role TEXT NOT NULL DEFAULT 'Registered'     -- Registered / Admin
);

-- טבלת המורים: כל מורה שייך לרשימה של משתמש אחד
CREATE TABLE IF NOT EXISTS Teachers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    UserId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Subject TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users (Id)
);

-- טבלת השיעורים: כל שיעור נקבע עם מורה אחד
CREATE TABLE IF NOT EXISTS Lessons (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    TeacherId INTEGER NOT NULL,
    StartsAt INTEGER NOT NULL,                  -- הספרייה sqlite-net-pcl שומרת DateTime כמספר (Ticks)
    Status TEXT NOT NULL DEFAULT 'Pending',     -- Pending / Confirmed / Cancelled
    FOREIGN KEY (TeacherId) REFERENCES Teachers (Id)
);
