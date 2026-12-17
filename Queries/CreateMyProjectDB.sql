-- יש להפעיל אכיפת מפתחות זרים בכל חיבור SQLite.
PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    Username TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL,
    -- UserRole: Guest = 0, Registered = 1, Admin = 2
    Role INTEGER NOT NULL DEFAULT 1 CHECK (Role IN (0, 1, 2))
);

CREATE UNIQUE INDEX IF NOT EXISTS Users_Username ON Users (Username);

CREATE TABLE IF NOT EXISTS Teachers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    UserId INTEGER NOT NULL REFERENCES Users (Id) ON DELETE CASCADE,
    Name TEXT NOT NULL,
    Subject TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS Teachers_UserId ON Teachers (UserId);

CREATE TABLE IF NOT EXISTS Lessons (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    TeacherId INTEGER NOT NULL REFERENCES Teachers (Id) ON DELETE CASCADE,
    -- sqlite-net-pcl stores DateTime as .NET ticks by default.
    StartsAt INTEGER NOT NULL,
    -- LessonStatus: Pending = 0, Confirmed = 1, Cancelled = 2
    Status INTEGER NOT NULL DEFAULT 0 CHECK (Status IN (0, 1, 2))
);

CREATE INDEX IF NOT EXISTS Lessons_TeacherId ON Lessons (TeacherId);
CREATE INDEX IF NOT EXISTS Lessons_StartsAt ON Lessons (StartsAt);

COMMIT;
