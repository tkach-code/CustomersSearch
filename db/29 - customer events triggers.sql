
CREATE OR REPLACE FUNCTION "FN_SyncCustomerEvents_Person"() RETURNS trigger AS $$
DECLARE
    v_tenant_id uuid;
    v_type varchar(21);
    v_created timestamp;
    v_name varchar(400);
BEGIN
    SELECT c."TenantId", c."Type", c."Created" INTO v_tenant_id, v_type, v_created
    FROM "Customers" AS c WHERE c."Id" = NEW."CustomerId";

    v_name := btrim(COALESCE(NEW."FirstName", '') || ' ' || COALESCE(NEW."LastName", ''));

    INSERT INTO "CustomerEvents" (
        "CustomerId", "TenantId", "Type", "Name", "TradingName",
        "SearchText", "CreatedAt", "UpdatedAt", "DeletedAt", "IsDeleted"
    )
    VALUES (
        NEW."CustomerId", v_tenant_id, v_type, v_name, NULL,
        lower(v_name), v_created, (now() AT TIME ZONE 'utc'), NULL, false
    )
    ON CONFLICT ("CustomerId") DO UPDATE SET
        "TenantId" = EXCLUDED."TenantId",
        "Type" = EXCLUDED."Type",
        "Name" = EXCLUDED."Name",
        "TradingName" = EXCLUDED."TradingName",
        "SearchText" = EXCLUDED."SearchText",
        "UpdatedAt" = (now() AT TIME ZONE 'utc'),
        "IsDeleted" = false,
        "DeletedAt" = NULL;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER "TRG_PersonDetails_SyncCustomerEvents"
    AFTER INSERT OR UPDATE ON "PersonDetails"
    FOR EACH ROW EXECUTE FUNCTION "FN_SyncCustomerEvents_Person"();

CREATE OR REPLACE FUNCTION "FN_SyncCustomerEvents_Company"() RETURNS trigger AS $$
DECLARE
    v_tenant_id uuid;
    v_type varchar(21);
    v_created timestamp;
    v_name varchar(400);
    v_trading_name varchar(200);
BEGIN
    SELECT c."TenantId", c."Type", c."Created" INTO v_tenant_id, v_type, v_created
    FROM "Customers" AS c WHERE c."Id" = NEW."CustomerId";

    v_name := btrim(COALESCE(NEW."RegisteredName", ''));
    v_trading_name := NULLIF(btrim(COALESCE(NEW."TradingName", '')), '');

    INSERT INTO "CustomerEvents" (
        "CustomerId", "TenantId", "Type", "Name", "TradingName",
        "SearchText", "CreatedAt", "UpdatedAt", "DeletedAt", "IsDeleted"
    )
    VALUES (
        NEW."CustomerId", v_tenant_id, v_type, v_name, v_trading_name,
        lower(btrim(v_name || ' ' || COALESCE(v_trading_name, ''))),
        v_created, (now() AT TIME ZONE 'utc'), NULL, false
    )
    ON CONFLICT ("CustomerId") DO UPDATE SET
        "TenantId" = EXCLUDED."TenantId",
        "Type" = EXCLUDED."Type",
        "Name" = EXCLUDED."Name",
        "TradingName" = EXCLUDED."TradingName",
        "SearchText" = EXCLUDED."SearchText",
        "UpdatedAt" = (now() AT TIME ZONE 'utc'),
        "IsDeleted" = false,
        "DeletedAt" = NULL;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER "TRG_CompanyDetails_SyncCustomerEvents"
    AFTER INSERT OR UPDATE ON "CompanyDetails"
    FOR EACH ROW EXECUTE FUNCTION "FN_SyncCustomerEvents_Company"();

CREATE OR REPLACE FUNCTION "FN_SyncCustomerEvents_School"() RETURNS trigger AS $$
DECLARE
    v_tenant_id uuid;
    v_type varchar(21);
    v_created timestamp;
    v_name varchar(400);
BEGIN
    SELECT c."TenantId", c."Type", c."Created" INTO v_tenant_id, v_type, v_created
    FROM "Customers" AS c WHERE c."Id" = NEW."CustomerId";

    v_name := btrim(COALESCE(NEW."Name", ''));

    INSERT INTO "CustomerEvents" (
        "CustomerId", "TenantId", "Type", "Name", "TradingName",
        "SearchText", "CreatedAt", "UpdatedAt", "DeletedAt", "IsDeleted"
    )
    VALUES (
        NEW."CustomerId", v_tenant_id, v_type, v_name, NULL,
        lower(v_name), v_created, (now() AT TIME ZONE 'utc'), NULL, false
    )
    ON CONFLICT ("CustomerId") DO UPDATE SET
        "TenantId" = EXCLUDED."TenantId",
        "Type" = EXCLUDED."Type",
        "Name" = EXCLUDED."Name",
        "TradingName" = EXCLUDED."TradingName",
        "SearchText" = EXCLUDED."SearchText",
        "UpdatedAt" = (now() AT TIME ZONE 'utc'),
        "IsDeleted" = false,
        "DeletedAt" = NULL;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER "TRG_SchoolDetails_SyncCustomerEvents"
    AFTER INSERT OR UPDATE ON "SchoolDetails"
    FOR EACH ROW EXECUTE FUNCTION "FN_SyncCustomerEvents_School"();

CREATE OR REPLACE FUNCTION "FN_SyncCustomerEvents_Government"() RETURNS trigger AS $$
DECLARE
    v_tenant_id uuid;
    v_type varchar(21);
    v_created timestamp;
    v_name varchar(400);
    v_trading_name varchar(200);
BEGIN
    SELECT c."TenantId", c."Type", c."Created" INTO v_tenant_id, v_type, v_created
    FROM "Customers" AS c WHERE c."Id" = NEW."CustomerId";

    v_name := btrim(COALESCE(NEW."Name", ''));
    v_trading_name := NULLIF(btrim(COALESCE(NEW."Department", '')), '');

    INSERT INTO "CustomerEvents" (
        "CustomerId", "TenantId", "Type", "Name", "TradingName",
        "SearchText", "CreatedAt", "UpdatedAt", "DeletedAt", "IsDeleted"
    )
    VALUES (
        NEW."CustomerId", v_tenant_id, v_type, v_name, v_trading_name,
        lower(btrim(v_name || ' ' || COALESCE(v_trading_name, ''))),
        v_created, (now() AT TIME ZONE 'utc'), NULL, false
    )
    ON CONFLICT ("CustomerId") DO UPDATE SET
        "TenantId" = EXCLUDED."TenantId",
        "Type" = EXCLUDED."Type",
        "Name" = EXCLUDED."Name",
        "TradingName" = EXCLUDED."TradingName",
        "SearchText" = EXCLUDED."SearchText",
        "UpdatedAt" = (now() AT TIME ZONE 'utc'),
        "IsDeleted" = false,
        "DeletedAt" = NULL;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER "TRG_GovernmentDetails_SyncCustomerEvents"
    AFTER INSERT OR UPDATE ON "GovernmentDetails"
    FOR EACH ROW EXECUTE FUNCTION "FN_SyncCustomerEvents_Government"();

CREATE OR REPLACE FUNCTION "FN_SyncCustomerEvents_SoftDelete"() RETURNS trigger AS $$
BEGIN
    UPDATE "CustomerEvents"
    SET "IsDeleted" = true,
        "DeletedAt" = (now() AT TIME ZONE 'utc'),
        "UpdatedAt" = (now() AT TIME ZONE 'utc')
    WHERE "CustomerId" = OLD."Id";

    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER "TRG_Customers_SyncCustomerEventsDelete"
    AFTER DELETE ON "Customers"
    FOR EACH ROW EXECUTE FUNCTION "FN_SyncCustomerEvents_SoftDelete"();
