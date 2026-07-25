DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_publication WHERE pubname = 'CustomerEventsPublication') THEN
        CREATE PUBLICATION "CustomerEventsPublication" FOR TABLE "CustomerEvents";
    END IF;
END
$$;
