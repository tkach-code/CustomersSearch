
ALTER TABLE "CustomerSearch"
    ADD COLUMN IF NOT EXISTS "SearchVector" tsvector
    GENERATED ALWAYS AS (to_tsvector('simple', "SearchText")) STORED;

CREATE INDEX IF NOT EXISTS "IX_CustomerSearch_SearchVector"
    ON "CustomerSearch" USING GIN ("SearchVector");
