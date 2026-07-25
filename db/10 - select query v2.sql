
SELECT
    0 AS "Type",
    c."Id" AS "CustomerId",
    COALESCE(p."FirstName", '') || ' ' || COALESCE(p."LastName", '') AS "Name",
    '' AS "TradingName",
    c."Created" AS "CreatedDate",
    c."TenantId"
FROM "Customers" AS c
LEFT JOIN "PersonDetails" AS p ON c."Id" = p."CustomerId"
WHERE c."Type" = 'Person'
  AND c."TenantId" = 'acef37ac-631b-4ed3-b846-e12a7aac4cb7'::uuid
  AND EXISTS (
      SELECT 1
      FROM "PersonDetails" AS p_match
      WHERE p_match."CustomerId" = c."Id"
        AND (COALESCE(p_match."FirstName", '') || ' ' || COALESCE(p_match."LastName", '')) LIKE '%John Doe%' ESCAPE '\'
  )

UNION ALL

SELECT
    2 AS "Type",
    c0."Id" AS "CustomerId",
    e."Name",
    '' AS "TradingName",
    c0."Created" AS "CreatedDate",
    c0."TenantId"
FROM "Customers" AS c0
LEFT JOIN "SchoolDetails" AS e ON c0."Id" = e."CustomerId"
WHERE c0."Type" = 'School'
  AND c0."TenantId" = 'acef37ac-631b-4ed3-b846-e12a7aac4cb7'::uuid
  AND e."Name" LIKE '%John Doe%' ESCAPE '\'

UNION ALL

SELECT
    1 AS "Type",
    c1."Id" AS "CustomerId",
    l."RegisteredName" AS "Name",
    l."TradingName",
    c1."Created" AS "CreatedDate",
    c1."TenantId"
FROM "Customers" AS c1
LEFT JOIN "CompanyDetails" AS l ON c1."Id" = l."CustomerId"
WHERE c1."Type" = 'Company'
  AND c1."TenantId" = 'acef37ac-631b-4ed3-b846-e12a7aac4cb7'::uuid
  AND (
        l."RegisteredName" LIKE '%John Doe%' ESCAPE '\'
        OR COALESCE(l."TradingName", '') LIKE '%John Doe%' ESCAPE '\'
      )

UNION ALL

SELECT
    3 AS "Type",
    c2."Id" AS "CustomerId",
    g."Name",
    g."Department" AS "TradingName",
    c2."Created" AS "CreatedDate",
    c2."TenantId"
FROM "Customers" AS c2
LEFT JOIN "GovernmentDetails" AS g ON c2."Id" = g."CustomerId"
WHERE c2."Type" = 'Government'
  AND c2."TenantId" = 'acef37ac-631b-4ed3-b846-e12a7aac4cb7'::uuid
  AND (
        g."Name" LIKE '%John Doe%' ESCAPE '\'
        OR g."Department" LIKE '%John Doe%' ESCAPE '\'
      );
