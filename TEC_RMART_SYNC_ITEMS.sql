CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_SYNC_ITEMS" ()
LANGUAGE SQLSCRIPT
AS
BEGIN
    -- 1. Wipe existing items to eliminate duplicates
    DELETE FROM "RMART_WMS"."ITEM";

    -- 2. Pull fresh items from SAP Live DB (OITM)
    INSERT INTO "RMART_WMS"."ITEM"
    (
        "ITEM_CODE",
        "ITEM_DESCRIPTION",
        "EAN_BARCODE",
        "OPEN_QUANTITY",
        "WAREHOUSE_ID",
        "IS_DELETED",
        "CREATED_AT",
        "UPDATED_AT"
    )
    SELECT 
        T0."ItemCode",
        T0."ItemName",
        IFNULL(T0."CodeBars", ''),
        IFNULL(T0."OnHand", 0),
        1,
        FALSE,
        CURRENT_TIMESTAMP,
        CURRENT_TIMESTAMP
    FROM "RMARTWMS"."OITM" T0
    WHERE IFNULL(T0."frozenFor", 'N') = 'N';
END;
