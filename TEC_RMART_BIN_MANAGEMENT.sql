-- ========================================================================
-- RMART WMS - BIN MASTER & 3-LAYER HIERARCHY (AISLE - BAY - SHELF)
-- ========================================================================

-- 1. Create BIN_MASTER Table
DO
BEGIN
    DECLARE v_count INT;
    SELECT COUNT(*) INTO v_count FROM TABLES WHERE SCHEMA_NAME = 'RMART_WMS' AND TABLE_NAME = 'BIN_MASTER';
    IF :v_count = 0 THEN
        EXEC 'CREATE TABLE "RMART_WMS"."BIN_MASTER" (
            "ID" BIGINT GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) PRIMARY KEY,
            "BIN_CODE" NVARCHAR(50) NOT NULL,
            "AISLE" NVARCHAR(20) NOT NULL,
            "BAY" NVARCHAR(20) NOT NULL,
            "SHELF" NVARCHAR(20) NOT NULL,
            "ITEM_CODE" NVARCHAR(100),
            "ITEM_NAME" NVARCHAR(250),
            "ITEM_GROUP" NVARCHAR(100),
            "QUANTITY" DECIMAL(18,2) DEFAULT 0,
            "UOM" NVARCHAR(20) DEFAULT ''NOS'',
            "BARCODE" NVARCHAR(100),
            "WAREHOUSE_ID" INT DEFAULT 1,
            "IS_OCCUPIED" BOOLEAN DEFAULT FALSE,
            "IS_DELETED" BOOLEAN DEFAULT FALSE,
            "CREATED_AT" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
            "UPDATED_AT" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        )';
    END IF;
END;

-- ========================================================================
-- 2. Stored Procedure: TEC_RMART_SYNC_BINS
-- Wipes and syncs live bin data from SAP DB ("@TEC_OBIN") + OITM / OITB
-- Cross-joins distinct Aisles & Bays with standard Shelves (S01..S05)
-- to establish the complete physical bin storage grid (both occupied & available)
-- ========================================================================
CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_SYNC_BINS" ()
LANGUAGE SQLSCRIPT
AS
BEGIN
    -- 1. Wipe existing table to avoid duplicate entries
    DELETE FROM "RMART_WMS"."BIN_MASTER";

    -- 2. Build complete physical bin grid (Aisles x Bays x Shelves S01..S05)
    -- Left join @TEC_OBIN so mapped bins are IS_OCCUPIED = TRUE, and empty slots are IS_OCCUPIED = FALSE
    INSERT INTO "RMART_WMS"."BIN_MASTER"
    (
        "BIN_CODE",
        "AISLE",
        "BAY",
        "SHELF",
        "ITEM_CODE",
        "ITEM_NAME",
        "ITEM_GROUP",
        "QUANTITY",
        "UOM",
        "BARCODE",
        "WAREHOUSE_ID",
        "IS_OCCUPIED",
        "IS_DELETED",
        "CREATED_AT",
        "UPDATED_AT"
    )
    SELECT 
        GRID."BIN_CODE",
        GRID."AISLE",
        GRID."BAY",
        GRID."SHELF",
        IFNULL(T0."U_ItemCode", '') AS "ITEM_CODE",
        IFNULL(T1."ItemName", IFNULL(T0."Name", '')) AS "ITEM_NAME",
        IFNULL(T2."ItmsGrpNam", 'General') AS "ITEM_GROUP",
        IFNULL(T1."OnHand", 0) AS "QUANTITY",
        IFNULL(T1."SalUnitMsr", 'NOS') AS "UOM",
        IFNULL(T1."CodeBars", '') AS "BARCODE",
        1 AS "WAREHOUSE_ID",
        CASE WHEN IFNULL(T0."U_ItemCode", '') <> '' THEN TRUE ELSE FALSE END AS "IS_OCCUPIED",
        FALSE,
        CURRENT_TIMESTAMP,
        CURRENT_TIMESTAMP
    FROM 
    (
        -- Complete Grid: All distinct Aisles & Bays combined with shelves S01..S05
        SELECT 
            DISTINCT
            BAYS."AISLE",
            BAYS."BAY",
            SHELVES."SHELF",
            BAYS."AISLE" || BAYS."BAY" || SHELVES."SHELF" AS "BIN_CODE"
        FROM 
        (
            SELECT DISTINCT 
                CASE WHEN LENGTH(T."U_BIN") >= 3 THEN SUBSTRING(T."U_BIN", 1, 3) ELSE T."U_BIN" END AS "AISLE",
                CASE WHEN LENGTH(T."U_BIN") >= 6 THEN SUBSTRING(T."U_BIN", 4, 3) ELSE 'B01' END AS "BAY"
            FROM "RMARTWMS"."@TEC_OBIN" T
            WHERE IFNULL(T."U_BIN", '') <> ''
        ) BAYS
        CROSS JOIN 
        (
            SELECT 'S01' AS "SHELF" FROM DUMMY
            UNION ALL SELECT 'S02' FROM DUMMY
            UNION ALL SELECT 'S03' FROM DUMMY
            UNION ALL SELECT 'S04' FROM DUMMY
            UNION ALL SELECT 'S05' FROM DUMMY
        ) SHELVES

        UNION

        -- Include any custom bin codes from @TEC_OBIN that might not follow S01..S05
        SELECT DISTINCT
            CASE WHEN LENGTH(T."U_BIN") >= 3 THEN SUBSTRING(T."U_BIN", 1, 3) ELSE T."U_BIN" END AS "AISLE",
            CASE WHEN LENGTH(T."U_BIN") >= 6 THEN SUBSTRING(T."U_BIN", 4, 3) ELSE 'B01' END AS "BAY",
            CASE WHEN LENGTH(T."U_BIN") >= 9 THEN SUBSTRING(T."U_BIN", 7, 3) ELSE 'S01' END AS "SHELF",
            T."U_BIN" AS "BIN_CODE"
        FROM "RMARTWMS"."@TEC_OBIN" T
        WHERE IFNULL(T."U_BIN", '') <> ''
    ) GRID
    LEFT JOIN "RMARTWMS"."@TEC_OBIN" T0 ON GRID."BIN_CODE" = T0."U_BIN"
    LEFT JOIN "RMARTWMS"."OITM" T1 ON T0."U_ItemCode" = T1."ItemCode"
    LEFT JOIN "RMARTWMS"."OITB" T2 ON T1."ItmsGrpCod" = T2."ItmsGrpCod"
    ORDER BY GRID."AISLE", GRID."BAY", GRID."SHELF";
END;

-- ========================================================================
-- 3. Stored Procedure: TEC_RMART_GET_ALL_BINS
-- Returns bins with full item details, group, and quantity
-- ========================================================================
CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_GET_ALL_BINS" (
    IN P_WAREHOUSE_ID INT,
    IN P_SEARCH NVARCHAR(100),
    IN P_AISLE NVARCHAR(20)
)
LANGUAGE SQLSCRIPT
AS
BEGIN
    SELECT 
        T0."ID",
        T0."BIN_CODE",
        T0."AISLE",
        T0."BAY",
        T0."SHELF",
        T0."ITEM_CODE",
        T0."ITEM_NAME",
        T0."ITEM_GROUP",
        T0."QUANTITY",
        T0."UOM",
        T0."BARCODE",
        T0."WAREHOUSE_ID",
        T0."IS_OCCUPIED",
        T0."CREATED_AT",
        T0."UPDATED_AT"
    FROM "RMART_WMS"."BIN_MASTER" T0
    WHERE T0."IS_DELETED" = FALSE
      AND (:P_WAREHOUSE_ID = 0 OR T0."WAREHOUSE_ID" = :P_WAREHOUSE_ID)
      AND (:P_AISLE = '' OR T0."AISLE" = :P_AISLE)
      AND (
          :P_SEARCH = '' 
          OR UPPER(T0."BIN_CODE") LIKE UPPER('%' || :P_SEARCH || '%')
          OR UPPER(T0."ITEM_CODE") LIKE UPPER('%' || :P_SEARCH || '%')
          OR UPPER(T0."ITEM_NAME") LIKE UPPER('%' || :P_SEARCH || '%')
          OR UPPER(T0."ITEM_GROUP") LIKE UPPER('%' || :P_SEARCH || '%')
      )
    ORDER BY T0."AISLE", T0."BAY", T0."SHELF";
END;

-- ========================================================================
-- 4. Stored Procedure: TEC_RMART_GET_BIN_METRICS
-- Computes Total, Occupied, Available, and Occupancy % directly at SP level
-- ========================================================================
CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_GET_BIN_METRICS" (
    IN P_WAREHOUSE_ID INT
)
LANGUAGE SQLSCRIPT
AS
BEGIN
    SELECT 
        COUNT(*) AS "TOTAL_BINS",
        SUM(CASE WHEN "IS_OCCUPIED" = TRUE THEN 1 ELSE 0 END) AS "OCCUPIED_BINS",
        SUM(CASE WHEN "IS_OCCUPIED" = FALSE THEN 1 ELSE 0 END) AS "AVAILABLE_BINS",
        CASE 
            WHEN COUNT(*) > 0 THEN ROUND((SUM(CASE WHEN "IS_OCCUPIED" = TRUE THEN 1 ELSE 0 END) * 100.0) / COUNT(*), 1)
            ELSE 0.0
        END AS "OCCUPANCY_RATE"
    FROM "RMART_WMS"."BIN_MASTER"
    WHERE "IS_DELETED" = FALSE
      AND (:P_WAREHOUSE_ID = 0 OR "WAREHOUSE_ID" = :P_WAREHOUSE_ID);
END;

-- ========================================================================
-- 4. Stored Procedure: TEC_RMART_SAVE_BIN_MAPPING
-- Create or Update Bin and Item Mapping
-- ========================================================================
CREATE OR REPLACE PROCEDURE "RMART_WMS"."TEC_RMART_SAVE_BIN_MAPPING" (
    IN P_BIN_CODE NVARCHAR(50),
    IN P_AISLE NVARCHAR(20),
    IN P_BAY NVARCHAR(20),
    IN P_SHELF NVARCHAR(20),
    IN P_ITEM_CODE NVARCHAR(100),
    IN P_ITEM_NAME NVARCHAR(250),
    IN P_ITEM_GROUP NVARCHAR(100),
    IN P_QUANTITY DECIMAL(18,2),
    IN P_WAREHOUSE_ID INT
)
LANGUAGE SQLSCRIPT
AS
BEGIN
    -- Update existing bin
    UPDATE "RMART_WMS"."BIN_MASTER"
    SET "ITEM_CODE" = :P_ITEM_CODE,
        "ITEM_NAME" = :P_ITEM_NAME,
        "ITEM_GROUP" = :P_ITEM_GROUP,
        "QUANTITY" = :P_QUANTITY,
        "IS_OCCUPIED" = CASE WHEN :P_ITEM_CODE <> '' THEN TRUE ELSE FALSE END,
        "UPDATED_AT" = CURRENT_TIMESTAMP
    WHERE "BIN_CODE" = :P_BIN_CODE;

    -- If not found, insert fresh
    IF ::ROWCOUNT = 0 THEN
        INSERT INTO "RMART_WMS"."BIN_MASTER"
        (
            "BIN_CODE", "AISLE", "BAY", "SHELF", 
            "ITEM_CODE", "ITEM_NAME", "ITEM_GROUP", "QUANTITY",
            "WAREHOUSE_ID", "IS_OCCUPIED", "IS_DELETED", "CREATED_AT", "UPDATED_AT"
        )
        VALUES (
            :P_BIN_CODE, :P_AISLE, :P_BAY, :P_SHELF,
            :P_ITEM_CODE, :P_ITEM_NAME, :P_ITEM_GROUP, :P_QUANTITY,
            :P_WAREHOUSE_ID,
            CASE WHEN :P_ITEM_CODE <> '' THEN TRUE ELSE FALSE END,
            FALSE, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP
        );
    END IF;
END;
