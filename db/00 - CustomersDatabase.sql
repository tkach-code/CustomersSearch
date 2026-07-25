
CREATE TABLE IF NOT EXISTS "Customers" (
    "Id"            uuid            NOT NULL DEFAULT gen_random_uuid(),
    "Created"       timestamp       NOT NULL,
    "Modified"      timestamp       NULL,
    "TenantId"      uuid            NOT NULL,
    "Status"        varchar(25)     NOT NULL,
    "Type"          varchar(21)     NOT NULL,
    CONSTRAINT "PK_Customers" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "PersonDetails" (
    "CustomerId"                   uuid         NOT NULL,
    "FirstName"                    varchar(200) NOT NULL,
    "MiddleName"                   varchar(200) NULL,
    "LastName"                      varchar(200) NOT NULL,
    "DateOfBirth"                  date         NULL,
    "CountryOfResidence"           varchar(3)   NULL,
    "EmailAddress"                 varchar(254) NULL,
    "Telephone"                    varchar(50)  NULL,
    "NationalIdentificationNumber" varchar(50)  NULL,
    CONSTRAINT "PK_PersonDetails" PRIMARY KEY ("CustomerId"),
    CONSTRAINT "FK_PersonDetails_Customer_CustomerId"
        FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id")
);

CREATE TABLE IF NOT EXISTS "SchoolDetails" (
    "CustomerId"           uuid         NOT NULL,
    "Name"                 varchar(200) NOT NULL,
    "StudentsNumber"       integer      NOT NULL,
    "Country"              varchar(3)   NOT NULL,
    "City"                 varchar(100) NOT NULL,
    "FoundedYear"          integer      NOT NULL,
    "AccreditationStatus"  varchar(50)  NOT NULL,
    "Website"              varchar(200) NULL,
    CONSTRAINT "PK_SchoolDetails" PRIMARY KEY ("CustomerId"),
    CONSTRAINT "FK_SchoolDetails_Customer_CustomerId"
        FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id")
);

CREATE TABLE IF NOT EXISTS "GovernmentDetails" (
    "CustomerId"         uuid         NOT NULL,
    "Name"               varchar(200) NOT NULL,
    "Country"            varchar(3)   NOT NULL,
    "Department"         varchar(200) NOT NULL,
    "City"               varchar(100) NOT NULL,
    "Region"             varchar(100) NOT NULL,
    "EstablishedYear"    integer      NOT NULL,
    "JurisdictionLevel"  varchar(50)  NOT NULL,
    "Website"            varchar(200) NULL,
    CONSTRAINT "PK_GovernmentDetails" PRIMARY KEY ("CustomerId"),
    CONSTRAINT "FK_GovernmentDetails_Customer_CustomerId"
        FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id")
);

CREATE TABLE IF NOT EXISTS "CompanyDetails" (
    "CustomerId"            uuid           NOT NULL,
    "RegisteredName"        varchar(200)   NOT NULL,
    "TradingName"           varchar(200)   NOT NULL,
    "AnnualRevenue"         numeric(18, 2) NOT NULL,
    "RegistrationNumber"    varchar(200)   NOT NULL,
    "CountryOfRegistration" varchar(3)     NOT NULL,
    "Email"                 varchar(200)   NULL,
    "Telephone"             varchar(200)   NULL,
    CONSTRAINT "PK_CompanyDetails" PRIMARY KEY ("CustomerId"),
    CONSTRAINT "FK_CompanyDetails_Customer_CustomerId"
        FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id")
);

CREATE INDEX IF NOT EXISTS "IX_Customers_TenantId_Type"
    ON "Customers" ("TenantId", "Type");
