
CREATE EXTENSION IF NOT EXISTS pg_trgm;

CREATE INDEX IF NOT EXISTS "IX_CustomerSearch_SearchText_Trgm"
    ON "CustomerSearch" USING GIN ("SearchText" gin_trgm_ops);
