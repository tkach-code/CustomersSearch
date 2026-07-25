SELECT 'Customers' AS "TableName", COUNT(*) AS "RowCount" FROM "Customers"
UNION ALL
SELECT 'PersonDetails', COUNT(*) FROM "PersonDetails"
UNION ALL
SELECT 'SchoolDetails', COUNT(*) FROM "SchoolDetails"
UNION ALL
SELECT 'GovernmentDetails', COUNT(*) FROM "GovernmentDetails"
UNION ALL
SELECT 'CompanyDetails', COUNT(*) FROM "CompanyDetails"
ORDER BY "TableName";

SELECT
    "Type",
    COUNT(*) AS "CustomerCount"
FROM "Customers"
GROUP BY "Type"
ORDER BY "Type";

SELECT
    "TenantId",
    COUNT(*) AS "CustomerCount"
FROM "Customers"
GROUP BY "TenantId"
ORDER BY "CustomerCount" DESC;

SELECT
    "Status",
    COUNT(*) AS "CustomerCount"
FROM "Customers"
GROUP BY "Status"
ORDER BY "Status";

SELECT
    COUNT(*) AS "PersonCount",
    COUNT("MiddleName") AS "WithMiddleName",
    COUNT("DateOfBirth") AS "WithDateOfBirth",
    COUNT("EmailAddress") AS "WithEmail",
    COUNT("Telephone") AS "WithTelephone"
FROM "PersonDetails";

SELECT
    "CountryOfResidence",
    COUNT(*) AS "PersonCount"
FROM "PersonDetails"
GROUP BY "CountryOfResidence"
ORDER BY "PersonCount" DESC;

SELECT
    COUNT(*) AS "SchoolCount",
    SUM("StudentsNumber"::bigint) AS "TotalStudents",
    AVG("StudentsNumber"::double precision) AS "AvgStudents",
    MIN("StudentsNumber") AS "MinStudents",
    MAX("StudentsNumber") AS "MaxStudents",
    MIN("FoundedYear") AS "MinFoundedYear",
    MAX("FoundedYear") AS "MaxFoundedYear"
FROM "SchoolDetails";

SELECT
    "Country",
    COUNT(*) AS "SchoolCount"
FROM "SchoolDetails"
GROUP BY "Country"
ORDER BY "SchoolCount" DESC;

SELECT
    "AccreditationStatus",
    COUNT(*) AS "SchoolCount"
FROM "SchoolDetails"
GROUP BY "AccreditationStatus"
ORDER BY "SchoolCount" DESC;

SELECT
    COUNT(*) AS "GovernmentCount",
    MIN("EstablishedYear") AS "MinEstablishedYear",
    MAX("EstablishedYear") AS "MaxEstablishedYear"
FROM "GovernmentDetails";

SELECT
    "Country",
    COUNT(*) AS "GovernmentCount"
FROM "GovernmentDetails"
GROUP BY "Country"
ORDER BY "GovernmentCount" DESC;

SELECT
    "Department",
    COUNT(*) AS "GovernmentCount"
FROM "GovernmentDetails"
GROUP BY "Department"
ORDER BY "GovernmentCount" DESC;

SELECT
    "JurisdictionLevel",
    COUNT(*) AS "GovernmentCount"
FROM "GovernmentDetails"
GROUP BY "JurisdictionLevel"
ORDER BY "GovernmentCount" DESC;

SELECT
    COUNT(*) AS "CompanyCount",
    SUM("AnnualRevenue") AS "TotalAnnualRevenue",
    AVG("AnnualRevenue") AS "AvgAnnualRevenue",
    MIN("AnnualRevenue") AS "MinAnnualRevenue",
    MAX("AnnualRevenue") AS "MaxAnnualRevenue"
FROM "CompanyDetails";

SELECT
    "CountryOfRegistration",
    COUNT(*) AS "CompanyCount"
FROM "CompanyDetails"
GROUP BY "CountryOfRegistration"
ORDER BY "CompanyCount" DESC;
