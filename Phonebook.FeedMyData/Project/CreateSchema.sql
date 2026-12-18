Drop the table 'TableName' in schema 'SchemaName'
IF EXISTS (SELECT *
           FROM   sys.tables
                  INNER JOIN
                  sys.schemas
                  ON sys.tables.schema_id = sys.schemas.schema_id
           WHERE  sys.schemas.name = N'phonebook'
                  AND sys.tables.name = N'Contacts')
    DROP TABLE phonebook.Contacts;
IF EXISTS (SELECT *
           FROM   sys.tables
                  INNER JOIN
                  sys.schemas
                  ON sys.tables.schema_id = sys.schemas.schema_id
           WHERE  sys.schemas.name = N'phonebook'
                  AND sys.tables.name = N'Categories')
    DROP TABLE phonebook.Categories;