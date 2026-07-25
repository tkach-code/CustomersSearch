
DROP TABLE IF EXISTS tmp_seed_config;
DROP TABLE IF EXISTS tmp_person;
DROP TABLE IF EXISTS tmp_school;
DROP TABLE IF EXISTS tmp_government;
DROP TABLE IF EXISTS tmp_company;

CREATE TEMP TABLE tmp_seed_config (
    rows_per_type integer NOT NULL,
    tenant_id uuid NOT NULL,
    status varchar(25) NOT NULL,
    john_doe_person_count integer NOT NULL,
    john_doe_school_count integer NOT NULL,
    john_doe_government_count integer NOT NULL,
    john_doe_company_count integer NOT NULL
);

INSERT INTO tmp_seed_config VALUES (
    300000,
    'acef37ac-631b-4ed3-b846-e12a7aac4cb7',
    'Active',
    5,
    5,
    5,
    5
);

CREATE TEMP TABLE tmp_person (
    seq integer PRIMARY KEY,
    customer_id uuid NOT NULL,
    created timestamp NOT NULL
);

CREATE TEMP TABLE tmp_school (
    seq integer PRIMARY KEY,
    customer_id uuid NOT NULL,
    created timestamp NOT NULL
);

CREATE TEMP TABLE tmp_government (
    seq integer PRIMARY KEY,
    customer_id uuid NOT NULL,
    created timestamp NOT NULL
);

CREATE TEMP TABLE tmp_company (
    seq integer PRIMARY KEY,
    customer_id uuid NOT NULL,
    created timestamp NOT NULL
);

INSERT INTO tmp_person (seq, customer_id, created)
SELECT
    g,
    gen_random_uuid(),
    (now() AT TIME ZONE 'utc') - (g || ' minutes')::interval
FROM tmp_seed_config AS cfg
CROSS JOIN LATERAL generate_series(1, cfg.rows_per_type) AS g;

INSERT INTO tmp_school (seq, customer_id, created)
SELECT
    g,
    gen_random_uuid(),
    (now() AT TIME ZONE 'utc') - ((g + cfg.rows_per_type) || ' minutes')::interval
FROM tmp_seed_config AS cfg
CROSS JOIN LATERAL generate_series(1, cfg.rows_per_type) AS g;

INSERT INTO tmp_government (seq, customer_id, created)
SELECT
    g,
    gen_random_uuid(),
    (now() AT TIME ZONE 'utc') - ((g + (cfg.rows_per_type * 2)) || ' minutes')::interval
FROM tmp_seed_config AS cfg
CROSS JOIN LATERAL generate_series(1, cfg.rows_per_type) AS g;

INSERT INTO tmp_company (seq, customer_id, created)
SELECT
    g,
    gen_random_uuid(),
    (now() AT TIME ZONE 'utc') - ((g + (cfg.rows_per_type * 3)) || ' minutes')::interval
FROM tmp_seed_config AS cfg
CROSS JOIN LATERAL generate_series(1, cfg.rows_per_type) AS g;

INSERT INTO "Customers" ("Id", "Created", "Modified", "TenantId", "Status", "Type")
SELECT r.customer_id, r.created, r.created, cfg.tenant_id, cfg.status, 'Person'
FROM tmp_person AS r
CROSS JOIN tmp_seed_config AS cfg
UNION ALL
SELECT e.customer_id, e.created, e.created, cfg.tenant_id, cfg.status, 'School'
FROM tmp_school AS e
CROSS JOIN tmp_seed_config AS cfg
UNION ALL
SELECT g.customer_id, g.created, g.created, cfg.tenant_id, cfg.status, 'Government'
FROM tmp_government AS g
CROSS JOIN tmp_seed_config AS cfg
UNION ALL
SELECT c.customer_id, c.created, c.created, cfg.tenant_id, cfg.status, 'Company'
FROM tmp_company AS c
CROSS JOIN tmp_seed_config AS cfg;

INSERT INTO "PersonDetails" (
    "CustomerId", "FirstName", "MiddleName", "LastName", "DateOfBirth",
    "CountryOfResidence", "EmailAddress", "Telephone", "NationalIdentificationNumber"
)
SELECT
    r.customer_id,
    CASE
        WHEN r.seq <= cfg.john_doe_person_count THEN 'John'
        WHEN r.seq % 20 = 0 THEN 'James'
        WHEN r.seq % 20 = 1 THEN 'Olivia'
        WHEN r.seq % 20 = 2 THEN 'Noah'
        WHEN r.seq % 20 = 3 THEN 'Emma'
        WHEN r.seq % 20 = 4 THEN 'Liam'
        WHEN r.seq % 20 = 5 THEN 'Ava'
        WHEN r.seq % 20 = 6 THEN 'Elijah'
        WHEN r.seq % 20 = 7 THEN 'Sophia'
        WHEN r.seq % 20 = 8 THEN 'Lucas'
        WHEN r.seq % 20 = 9 THEN 'Mia'
        WHEN r.seq % 20 = 10 THEN 'Benjamin'
        WHEN r.seq % 20 = 11 THEN 'Amelia'
        WHEN r.seq % 20 = 12 THEN 'Mason'
        WHEN r.seq % 20 = 13 THEN 'Harper'
        WHEN r.seq % 20 = 14 THEN 'Ethan'
        WHEN r.seq % 20 = 15 THEN 'Evelyn'
        WHEN r.seq % 20 = 16 THEN 'Alexander'
        WHEN r.seq % 20 = 17 THEN 'Isabella'
        WHEN r.seq % 20 = 18 THEN 'Henry'
        ELSE 'Charlotte'
    END,
    CASE
        WHEN r.seq % 4 = 0 THEN 'Michael'
        WHEN r.seq % 4 = 1 THEN 'Lee'
        ELSE NULL
    END,
    CASE
        WHEN r.seq <= cfg.john_doe_person_count THEN 'Doe'
        WHEN r.seq % 20 = 0 THEN 'Smith'
        WHEN r.seq % 20 = 1 THEN 'Johnson'
        WHEN r.seq % 20 = 2 THEN 'Williams'
        WHEN r.seq % 20 = 3 THEN 'Brown'
        WHEN r.seq % 20 = 4 THEN 'Jones'
        WHEN r.seq % 20 = 5 THEN 'Garcia'
        WHEN r.seq % 20 = 6 THEN 'Miller'
        WHEN r.seq % 20 = 7 THEN 'Davis'
        WHEN r.seq % 20 = 8 THEN 'Rodriguez'
        WHEN r.seq % 20 = 9 THEN 'Martinez'
        WHEN r.seq % 20 = 10 THEN 'Hernandez'
        WHEN r.seq % 20 = 11 THEN 'Lopez'
        WHEN r.seq % 20 = 12 THEN 'Gonzalez'
        WHEN r.seq % 20 = 13 THEN 'Wilson'
        WHEN r.seq % 20 = 14 THEN 'Anderson'
        WHEN r.seq % 20 = 15 THEN 'Thomas'
        WHEN r.seq % 20 = 16 THEN 'Taylor'
        WHEN r.seq % 20 = 17 THEN 'Moore'
        WHEN r.seq % 20 = 18 THEN 'Jackson'
        ELSE 'Martin'
    END,
    ((now() AT TIME ZONE 'utc')::date - ((18 * 365) + (r.seq % (62 * 365)))),
    'GBR',
    'person' || lpad(r.seq::text, 6, '0') || '@example.test',
    '+4400001' || lpad(r.seq::text, 6, '0'),
    'RNIN' || lpad(r.seq::text, 6, '0')
FROM tmp_person AS r
CROSS JOIN tmp_seed_config AS cfg;

INSERT INTO "SchoolDetails" (
    "CustomerId", "Name", "StudentsNumber",
    "Country", "City", "FoundedYear", "AccreditationStatus", "Website"
)
SELECT
    e.customer_id,
    CASE
        WHEN e.seq <= cfg.john_doe_school_count THEN 'John Doe Academy ' || lpad(e.seq::text, 6, '0')
        WHEN e.seq % 5 = 0 THEN 'North Star College ' || lpad(e.seq::text, 6, '0')
        WHEN e.seq % 5 = 1 THEN 'River Peak School ' || lpad(e.seq::text, 6, '0')
        WHEN e.seq % 5 = 2 THEN 'Golden Lane Institute ' || lpad(e.seq::text, 6, '0')
        WHEN e.seq % 5 = 3 THEN 'Blue Harbor University ' || lpad(e.seq::text, 6, '0')
        ELSE 'Elm Street Campus ' || lpad(e.seq::text, 6, '0')
    END,
    100 + (e.seq * 7),
    CASE
        WHEN e.seq % 4 = 0 THEN 'GBR'
        WHEN e.seq % 4 = 1 THEN 'USA'
        WHEN e.seq % 4 = 2 THEN 'DEU'
        ELSE 'FRA'
    END,
    CASE
        WHEN e.seq % 5 = 0 THEN 'London'
        WHEN e.seq % 5 = 1 THEN 'Manchester'
        WHEN e.seq % 5 = 2 THEN 'Birmingham'
        WHEN e.seq % 5 = 3 THEN 'Edinburgh'
        ELSE 'Bristol'
    END,
    1950 + (e.seq % 70),
    CASE
        WHEN e.seq % 3 = 0 THEN 'Accredited'
        WHEN e.seq % 3 = 1 THEN 'Provisional'
        ELSE 'Pending'
    END,
    'https://edu-' || lpad(e.seq::text, 6, '0') || '.example.test'
FROM tmp_school AS e
CROSS JOIN tmp_seed_config AS cfg;

INSERT INTO "GovernmentDetails" (
    "CustomerId", "Name", "Country", "Department",
    "City", "Region", "EstablishedYear", "JurisdictionLevel", "Website"
)
SELECT
    g.customer_id,
    CASE
        WHEN g.seq <= cfg.john_doe_government_count THEN 'John Doe Ministry ' || lpad(g.seq::text, 6, '0')
        WHEN g.seq % 5 = 0 THEN 'Department of Finance ' || lpad(g.seq::text, 6, '0')
        WHEN g.seq % 5 = 1 THEN 'Ministry of Health ' || lpad(g.seq::text, 6, '0')
        WHEN g.seq % 5 = 2 THEN 'Department of Education ' || lpad(g.seq::text, 6, '0')
        WHEN g.seq % 5 = 3 THEN 'Ministry of Transport ' || lpad(g.seq::text, 6, '0')
        ELSE 'Home Office Agency ' || lpad(g.seq::text, 6, '0')
    END,
    CASE
        WHEN g.seq % 4 = 0 THEN 'GBR'
        WHEN g.seq % 4 = 1 THEN 'USA'
        WHEN g.seq % 4 = 2 THEN 'DEU'
        ELSE 'FRA'
    END,
    CASE
        WHEN g.seq <= cfg.john_doe_government_count THEN 'John Doe Department'
        WHEN g.seq % 5 = 0 THEN 'Treasury'
        WHEN g.seq % 5 = 1 THEN 'Public Health'
        WHEN g.seq % 5 = 2 THEN 'Schools'
        WHEN g.seq % 5 = 3 THEN 'Infrastructure'
        ELSE 'Immigration'
    END,
    CASE
        WHEN g.seq % 5 = 0 THEN 'London'
        WHEN g.seq % 5 = 1 THEN 'Washington'
        WHEN g.seq % 5 = 2 THEN 'Berlin'
        WHEN g.seq % 5 = 3 THEN 'Paris'
        ELSE 'Edinburgh'
    END,
    CASE
        WHEN g.seq % 4 = 0 THEN 'England'
        WHEN g.seq % 4 = 1 THEN 'District of Columbia'
        WHEN g.seq % 4 = 2 THEN 'Brandenburg'
        ELSE 'Ile-de-France'
    END,
    1800 + (g.seq % 200),
    CASE
        WHEN g.seq % 3 = 0 THEN 'National'
        WHEN g.seq % 3 = 1 THEN 'Regional'
        ELSE 'Local'
    END,
    'https://gov-' || lpad(g.seq::text, 6, '0') || '.example.test'
FROM tmp_government AS g
CROSS JOIN tmp_seed_config AS cfg;

INSERT INTO "CompanyDetails" (
    "CustomerId", "RegisteredName", "TradingName", "AnnualRevenue",
    "RegistrationNumber", "CountryOfRegistration", "Email", "Telephone"
)
SELECT
    c.customer_id,
    CASE
        WHEN c.seq <= cfg.john_doe_company_count THEN 'John Doe Holdings ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 5 = 0 THEN 'Atlas Manufacturing ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 5 = 1 THEN 'Beacon Logistics ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 5 = 2 THEN 'Crescent Finance ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 5 = 3 THEN 'Delta Ventures ' || lpad(c.seq::text, 6, '0')
        ELSE 'Evergreen Group ' || lpad(c.seq::text, 6, '0')
    END,
    CASE
        WHEN c.seq <= cfg.john_doe_company_count THEN 'John Doe Trading ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 4 = 0 THEN 'Atlas Trade ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 4 = 1 THEN 'Beacon Commerce ' || lpad(c.seq::text, 6, '0')
        WHEN c.seq % 4 = 2 THEN 'Crescent Markets ' || lpad(c.seq::text, 6, '0')
        ELSE 'Evergreen Sales ' || lpad(c.seq::text, 6, '0')
    END,
    (50000 + (c.seq * 251))::numeric(18, 2),
    'REG' || lpad(c.seq::text, 6, '0'),
    'GBR',
    'company' || lpad(c.seq::text, 6, '0') || '@example.test',
    '+4400003' || lpad(c.seq::text, 6, '0')
FROM tmp_company AS c
CROSS JOIN tmp_seed_config AS cfg;

SELECT
    cfg.tenant_id AS "TenantId",
    cfg.rows_per_type AS "RowsPerType",
    cfg.john_doe_person_count AS "JohnDoePersonCount",
    cfg.john_doe_school_count AS "JohnDoeSchoolCount",
    cfg.john_doe_government_count AS "JohnDoeGovernmentCount",
    cfg.john_doe_company_count AS "JohnDoeCompanyCount",
    (cfg.rows_per_type * 4) AS "InsertedCustomers",
    cfg.rows_per_type AS "InsertedPersonDetails",
    cfg.rows_per_type AS "InsertedSchoolDetails",
    cfg.rows_per_type AS "InsertedGovernmentDetails",
    cfg.rows_per_type AS "InsertedCompanyDetails"
FROM tmp_seed_config AS cfg;
