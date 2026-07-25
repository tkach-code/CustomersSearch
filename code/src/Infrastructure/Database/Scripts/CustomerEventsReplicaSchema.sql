
CREATE TABLE IF NOT EXISTS "CustomerEvents" (
    "CustomerId"  uuid         NOT NULL,
    "TenantId"    uuid         NOT NULL,
    "Type"        varchar(21)  NOT NULL,
    "Name"        varchar(400) NOT NULL,
    "TradingName" varchar(200) NULL,
    "SearchText"  varchar(700) NOT NULL,
    "CreatedAt"   timestamp    NOT NULL,
    "UpdatedAt"   timestamp    NOT NULL DEFAULT (now() AT TIME ZONE 'utc'),
    "DeletedAt"   timestamp    NULL,
    "IsDeleted"   boolean      NOT NULL DEFAULT false,
    CONSTRAINT "PK_CustomerEvents" PRIMARY KEY ("CustomerId")
);

CREATE INDEX IF NOT EXISTS "IX_CustomerEvents_TenantId_IsDeleted"
    ON "CustomerEvents" ("TenantId", "IsDeleted")
    INCLUDE ("CustomerId", "Type", "Name", "TradingName", "CreatedAt");

CREATE EXTENSION IF NOT EXISTS pg_trgm;

CREATE INDEX IF NOT EXISTS "IX_CustomerEvents_SearchText_Trgm"
    ON "CustomerEvents" USING GIN ("SearchText" gin_trgm_ops);
