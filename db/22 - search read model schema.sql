
CREATE TABLE IF NOT EXISTS "CustomerSearch" (
    "CustomerId"    uuid         NOT NULL,
    "TenantId" uuid         NOT NULL,
    "Type"          varchar(21)  NOT NULL,
    "Name"          varchar(400) NOT NULL,
    "TradingName"   varchar(200) NULL,
    "CreatedDate"   timestamp    NOT NULL,
    "SearchText"    varchar(700) NOT NULL,
    "LastSyncedUtc" timestamp    NOT NULL DEFAULT (now() AT TIME ZONE 'utc'),
    CONSTRAINT "PK_CustomerSearch" PRIMARY KEY ("CustomerId")
);

CREATE INDEX IF NOT EXISTS "IX_CustomerSearch_TenantId_Type"
    ON "CustomerSearch" ("TenantId", "Type")
    INCLUDE ("CustomerId", "Name", "TradingName", "CreatedDate");

CREATE INDEX IF NOT EXISTS "IX_CustomerSearch_TenantId_CreatedDate"
    ON "CustomerSearch" ("TenantId", "CreatedDate" DESC)
    INCLUDE ("CustomerId", "Type", "Name", "TradingName");
