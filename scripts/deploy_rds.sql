CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE public."Cities" (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "State" character varying(2) NOT NULL,
    "IbgeCode" integer NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsDeleted" boolean NOT NULL,
    "DeletedAt" timestamp with time zone,
    CONSTRAINT "PK_Cities" PRIMARY KEY ("Id")
);

CREATE TABLE "Customers" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "Email" character varying(150) NOT NULL,
    "Document" character varying(20) NOT NULL,
    "CityId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsDeleted" boolean NOT NULL,
    "DeletedAt" timestamp with time zone,
    CONSTRAINT "PK_Customers" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Customers_Cities_CityId" FOREIGN KEY ("CityId") REFERENCES public."Cities" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_Cities_IbgeCode" ON public."Cities" ("IbgeCode");

CREATE INDEX "IX_Customers_CityId" ON "Customers" ("CityId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260120005959_InitialDbStructure', '10.0.2');

COMMIT;

