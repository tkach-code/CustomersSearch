
SELECT
    CASE "Type"
        WHEN 'Person' THEN 0
        WHEN 'Company' THEN 1
        WHEN 'School' THEN 2
        WHEN 'Government' THEN 3
        ELSE -1
    END AS "Type",
    "CustomerId",
    "Name",
    COALESCE("TradingName", '') AS "TradingName",
    "CreatedDate",
    "TenantId"
FROM "CustomerSearch"
WHERE "TenantId" = 'acef37ac-631b-4ed3-b846-e12a7aac4cb7'::uuid
  AND "Type" IN ('Person', 'School', 'Company', 'Government')
  AND (
        "Name" LIKE '%John Doe%' ESCAPE '\'
        OR COALESCE("TradingName", '') LIKE '%John Doe%' ESCAPE '\'
        OR "SearchText" LIKE lower('%John Doe%') ESCAPE '\'
      )
ORDER BY "CreatedDate" DESC;
