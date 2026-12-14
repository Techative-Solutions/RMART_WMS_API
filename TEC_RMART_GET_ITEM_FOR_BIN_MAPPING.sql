CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_GET_ITEM_FOR_BIN_MAPPING" (
    IN P_ITEM_CODE NVARCHAR(100)
)
LANGUAGE SQLSCRIPT
AS
BEGIN
    -- Dedicated Stored Procedure for Bin Item Lookup:
    -- Directly fetches Item Name and Item Group from SAP Live OITM and OITB tables
    SELECT 
        T0."ItemCode" AS "ITEM_CODE",
        T0."ItemName" AS "ITEM_NAME",
        IFNULL(T1."ItmsGrpNam", 'General') AS "ITEM_GROUP",
        IFNULL(T0."CodeBars", '') AS "BARCODE",
        IFNULL(T0."OnHand", 0) AS "QUANTITY"
    FROM "RMARTWMS"."OITM" T0
    LEFT JOIN "RMARTWMS"."OITB" T1 ON T0."ItmsGrpCod" = T1."ItmsGrpCod"
    WHERE UPPER(T0."ItemCode") = UPPER(:P_ITEM_CODE)
    LIMIT 1;
END;
