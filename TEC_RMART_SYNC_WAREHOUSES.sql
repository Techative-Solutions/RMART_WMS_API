CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_SYNC_WAREHOUSES" ()
LANGUAGE SQLSCRIPT
AS
BEGIN
    -- 1. Wipe existing warehouses to eliminate duplicates
    DELETE FROM "RMART_WMS"."WAREHOUSE";

    -- 2. Pull fresh warehouses from SAP Live DB (OWHS)
    INSERT INTO "RMART_WMS"."WAREHOUSE"
    (
        "WAREHOUSE_CODE",
        "WAREHOUSE_NAME",
        "CITY",
        "STATE",
        "IS_DELETED",
        "CREATED_AT",
        "UPDATED_AT"
    )
    SELECT 
        T0."WhsCode",
        T0."WhsName",
        IFNULL(T0."City", ''),
        IFNULL(T0."State", ''),
        FALSE,
        CURRENT_TIMESTAMP,
        CURRENT_TIMESTAMP
    FROM "RMARTWMS"."OWHS" T0
    WHERE IFNULL(T0."Inactive", 'N') = 'N';
END;
