
WITH source_data AS (
    SELECT
        c."Id" AS "CustomerId",
        c."TenantId",
        c."Type",
        COALESCE(p."FirstName", '') || ' ' || COALESCE(p."LastName", '') AS "Name",
        ''::varchar(200) AS "TradingName",
        c."Created" AS "CreatedDate"
    FROM "Customers" AS c
    LEFT JOIN "PersonDetails" AS p ON p."CustomerId" = c."Id"
    WHERE c."Type" = 'Person'

    UNION ALL

    SELECT
        c."Id",
        c."TenantId",
        c."Type",
        e."Name",
        ''::varchar(200),
        c."Created"
    FROM "Customers" AS c
    LEFT JOIN "SchoolDetails" AS e ON e."CustomerId" = c."Id"
    WHERE c."Type" = 'School'

    UNION ALL

    SELECT
        c."Id",
        c."TenantId",
        c."Type",
        l."RegisteredName",
        l."TradingName",
        c."Created"
    FROM "Customers" AS c
    LEFT JOIN "CompanyDetails" AS l ON l."CustomerId" = c."Id"
    WHERE c."Type" = 'Company'

    UNION ALL

    SELECT
        c."Id",
        c."TenantId",
        c."Type",
        g."Name",
        g."Department",
        c."Created"
    FROM "Customers" AS c
    LEFT JOIN "GovernmentDetails" AS g ON g."CustomerId" = c."Id"
    WHERE c."Type" = 'Government'
),
normalized AS (
    SELECT
        sd."CustomerId",
        sd."TenantId",
        sd."Type",
        btrim(COALESCE(sd."Name", '')) AS "Name",
        NULLIF(btrim(COALESCE(sd."TradingName", '')), '') AS "TradingName",
        sd."CreatedDate",
        lower(btrim(COALESCE(sd."Name", '') || ' ' || COALESCE(sd."TradingName", ''))) AS "SearchText"
    FROM source_data AS sd
)
MERGE INTO "CustomerSearch" AS tgt
USING normalized AS src
ON tgt."CustomerId" = src."CustomerId"
WHEN MATCHED THEN
    UPDATE SET
        "TenantId" = src."TenantId",
        "Type" = src."Type",
        "Name" = src."Name",
        "TradingName" = src."TradingName",
        "CreatedDate" = src."CreatedDate",
        "SearchText" = src."SearchText",
        "LastSyncedUtc" = (now() AT TIME ZONE 'utc')
WHEN NOT MATCHED THEN
    INSERT (
        "CustomerId", "TenantId", "Type", "Name", "TradingName",
        "CreatedDate", "SearchText", "LastSyncedUtc"
    )
    VALUES (
        src."CustomerId", src."TenantId", src."Type", src."Name", src."TradingName",
        src."CreatedDate", src."SearchText", (now() AT TIME ZONE 'utc')
    )
WHEN NOT MATCHED BY SOURCE THEN
    DELETE;

SELECT COUNT(*) AS "CustomerSearchRows"
FROM "CustomerSearch";
