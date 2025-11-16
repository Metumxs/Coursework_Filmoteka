CREATE TABLE "Genre" (
    "GenreId" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Name" VARCHAR(255) NOT NULL UNIQUE
);

CREATE TABLE "Director" (
    "DirectorId" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "FullName" VARCHAR(255) NOT NULL UNIQUE
);

CREATE TABLE "Actor" (
    "ActorId" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "FullName" VARCHAR(255) NOT NULL UNIQUE
);

CREATE TABLE "Movie" (
    "MovieId" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Title" VARCHAR(255) NOT NULL,
    "OriginalTitle" VARCHAR(255) NULL,
    "ReleaseYear" INTEGER NULL,
    "DurationMinutes" INTEGER NULL,
    "Description" TEXT NULL,
    "PosterUrl" VARCHAR(1024) NULL,
    "ViewDate" DATE NULL,
    "PersonalRating" INTEGER NULL,
    "PersonalComment" TEXT NULL,

    -- Реалізація бізнес-правил (з 2.3.1)
    CONSTRAINT "CK_Movie_ReleaseYear" CHECK ("ReleaseYear" > 1888),
    CONSTRAINT "CK_Movie_DurationMinutes" CHECK ("DurationMinutes" > 0),
    CONSTRAINT "CK_Movie_ViewDate" CHECK ("ViewDate" <= CURRENT_DATE),
    CONSTRAINT "CK_Movie_PersonalRating" CHECK ("PersonalRating" >= 1 AND "PersonalRating" <= 10),
    CONSTRAINT "UQ_Movie_Title_Year" UNIQUE ("Title", "ReleaseYear")
);

CREATE TABLE "MovieGenre" (
    "MovieId" INTEGER NOT NULL,
    "GenreId" INTEGER NOT NULL,
    PRIMARY KEY ("MovieId", "GenreId"),

    -- Зовнішні ключі
    CONSTRAINT "FK_MovieGenre_Movie" FOREIGN KEY ("MovieId") REFERENCES "Movie" ("MovieId"),
    CONSTRAINT "FK_MovieGenre_Genre" FOREIGN KEY ("GenreId") REFERENCES "Genre" ("GenreId")
);

CREATE TABLE "MovieDirector" (
    "MovieId" INTEGER NOT NULL,
    "DirectorId" INTEGER NOT NULL,
    PRIMARY KEY ("MovieId", "DirectorId"),

    -- Зовнішні ключі
    CONSTRAINT "FK_MovieDirector_Movie" FOREIGN KEY ("MovieId") REFERENCES "Movie" ("MovieId"),
    CONSTRAINT "FK_MovieDirector_Director" FOREIGN KEY ("DirectorId") REFERENCES "Director" ("DirectorId")
);

CREATE TABLE "MovieActor" (
    "MovieId" INTEGER NOT NULL,
    "ActorId" INTEGER NOT NULL,
    PRIMARY KEY ("MovieId", "ActorId"),

    -- Зовнішні ключі
    CONSTRAINT "FK_MovieActor_Movie" FOREIGN KEY ("MovieId") REFERENCES "Movie" ("MovieId"),
    CONSTRAINT "FK_MovieActor_Actor" FOREIGN KEY ("ActorId") REFERENCES "Actor" ("ActorId")
);

