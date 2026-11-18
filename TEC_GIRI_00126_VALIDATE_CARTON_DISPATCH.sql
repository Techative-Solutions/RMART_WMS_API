CREATE OR REPLACE PROCEDURE TEC_RMART_00126_VALIDATE_CARTON_DISPATCH (
    IN CartonBarcode NVARCHAR(100),
    OUT IsValid INTEGER,
    OUT ResponseMessage NVARCHAR(255)
)
LANGUAGE SQLSCRIPT
SQL SECURITY INVOKER
AS
BEGIN
    DECLARE ClosedItem NVARCHAR(100) := '';

    -- Check if this specific carton has any item where PUTAWAY_PICK.ISCLOSED = 'Y'
    SELECT IFNULL(MAX(D.item_code), '')
      INTO ClosedItem
      FROM DISPATCH D
      JOIN PUTAWAY_PICK P 
        ON (TO_VARCHAR(D.outward_header_id) = TO_VARCHAR(P.STOCKENTRY) OR TO_VARCHAR(D.doc_entry) = TO_VARCHAR(P.STOCKENTRY))
       AND TO_VARCHAR(D.line_no) = TO_VARCHAR(P.LINENO)
     WHERE D.carton_barcode = :CartonBarcode
       AND D.STATUS = 2
       AND UPPER(COALESCE(P.ISCLOSED, 'N')) = 'Y';

    IF :ClosedItem <> '' THEN
        IsValid := 0;
        ResponseMessage := 'This carton has closed picklist item [' || :ClosedItem || '] in SAP so it is not considered as finished. Please remove the closed item from the box.';
    ELSE
        IsValid := 1;
        ResponseMessage := 'Valid';
    END IF;
END;

