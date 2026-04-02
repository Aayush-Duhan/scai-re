using System;
using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Identifiers;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Redshift.Queries;

public class RedshiftObjectDefinitionQueries : IObjectDefinitionQueries
{
	public IEnumerable<ParameterizedQuery> GetDatabaseDefinitionQuery(ObjectSelector objectSelector)
	{
		QueryUtils.ValidateRequiredObjectName(objectSelector);
		yield return new ParameterizedQuery("SELECT 'CREATE DATABASE ' || @DBEX_databaseName || ';' AS ddl;", new Dictionary<string, object> { ["DBEX_databaseName"] = objectSelector.ObjectName });
	}

	public IEnumerable<ParameterizedQuery> GetSchemaDefinitionQuery(ObjectSelector objectSelector)
	{
		QueryUtils.ValidateRequiredObjectName(objectSelector);
		yield return new ParameterizedQuery("SELECT 'CREATE SCHEMA IF NOT EXISTS ' || schemas.nspname || ' AUTHORIZATION ' ||  users.usename || ';' AS ddl\nFROM pg_namespace schemas\nLEFT JOIN pg_user users\n    ON schemas.nspowner = users.usesysid\nWHERE schemas.nspname = @SHEX_schemaName;", new Dictionary<string, object> { ["SHEX_schemaName"] = objectSelector.ObjectName });
	}

	public IEnumerable<ParameterizedQuery> GetTableDefinitionQuery(ObjectSelector objectSelector)
	{
		QueryUtils.ValidateRequiredObjectNameAndSchema(objectSelector);
		yield return new ParameterizedQuery("WITH base_tables AS (\n    SELECT\n        c.oid::BIGINT AS table_id,\n        QUOTE_IDENT(n.nspname) AS schemaname,\n        QUOTE_IDENT(c.relname) AS tablename\n    FROM pg_namespace n\n    INNER JOIN pg_class c ON n.oid = c.relnamespace\n    WHERE c.relkind = 'r'\n),\ncolumn_details AS (\n    SELECT\n        c.table_id,\n        c.schemaname,\n        c.tablename,\n        100000000 + a.attnum AS seq,\n        CASE WHEN a.attnum > 1 THEN ',' ELSE '' END || QUOTE_IDENT(a.attname) || ' ' ||\n        CASE\n            WHEN STRPOS(UPPER(format_type(a.atttypid, a.atttypmod)), 'CHARACTER VARYING') > 0 THEN\n                REPLACE(UPPER(format_type(a.atttypid, a.atttypmod)), 'CHARACTER VARYING', 'VARCHAR')\n            WHEN STRPOS(UPPER(format_type(a.atttypid, a.atttypmod)), 'CHARACTER') > 0 THEN\n                REPLACE(UPPER(format_type(a.atttypid, a.atttypmod)), 'CHARACTER', 'CHAR')\n            ELSE\n                UPPER(format_type(a.atttypid, a.atttypmod))\n        END || ' ' ||\n        CASE WHEN a.attnotnull THEN 'NOT NULL' ELSE '' END || ' ' ||\n        CASE WHEN a.atthasdef THEN 'DEFAULT ' || adef.adsrc ELSE '' END || ' ' ||\n        CASE\n            WHEN format_encoding((a.attencodingtype)::INTEGER) = 'none' THEN 'ENCODE RAW'\n            ELSE 'ENCODE ' || format_encoding((a.attencodingtype)::INTEGER)\n        END AS ddl\n    FROM base_tables c\n    INNER JOIN pg_attribute a ON c.table_id = a.attrelid\n    LEFT JOIN pg_attrdef adef ON a.attrelid = adef.adrelid AND a.attnum = adef.adnum\n    WHERE a.attnum > 0\n),\nconstraints AS (\n    SELECT\n        c.table_id,\n        c.schemaname,\n        c.tablename,\n        200000000 + MOD(CAST(con.oid AS INT), 100000000) AS seq,\n        '\\t,' || pg_get_constraintdef(con.oid) AS ddl\n    FROM pg_constraint con\n    INNER JOIN base_tables c ON c.table_id = con.conrelid\n    WHERE con.contype != 'f'\n),\ntable_comments AS (\n    SELECT\n        c.table_id,\n        c.schemaname,\n        c.tablename,\n        700000000 AS seq, -- Sequence after CREATE TABLE statement\n        'COMMENT ON TABLE ' || c.schemaname || '.' || c.tablename || ' IS ' || QUOTE_LITERAL(d.description) || ';' AS ddl\n    FROM base_tables c\n    JOIN pg_description d ON c.table_id = d.objoid\n    WHERE d.objsubid = 0 AND d.description IS NOT NULL\n),\ncolumn_comments AS (\n    SELECT\n        c.table_id,\n        c.schemaname,\n        c.tablename,\n        800000000 + a.attnum AS seq, -- Sequence after table comment, ordered by column\n        'COMMENT ON COLUMN ' || c.schemaname || '.' || c.tablename || '.' || a.attname || ' IS ' || QUOTE_LITERAL(d.description) || ';' AS ddl\n    FROM base_tables c\n    JOIN pg_attribute a ON c.table_id = a.attrelid\n    JOIN pg_description d ON a.attrelid = d.objoid AND a.attnum = d.objsubid\n    WHERE a.attnum > 0 AND d.description IS NOT NULL\n),\nddl_blocks AS (\n    SELECT table_id, schemaname, tablename, 2 AS seq, 'CREATE TABLE IF NOT EXISTS ' || schemaname || '.' || tablename AS ddl FROM base_tables\n    UNION ALL\n    SELECT table_id, schemaname, tablename, 5, '(' AS ddl FROM base_tables\n    UNION ALL\n    SELECT * FROM column_details\n    UNION ALL\n    SELECT * FROM constraints\n    UNION ALL\n    SELECT table_id, schemaname, tablename, 299999999, ')' AS ddl FROM base_tables\n    UNION ALL\n    SELECT table_id, schemaname, tablename, 600000000, ';' AS ddl FROM base_tables\n    UNION ALL\n    SELECT * FROM table_comments\n    UNION ALL\n    SELECT * FROM column_comments\n)\nSELECT ddl\nFROM ddl_blocks\nWHERE schemaname = @SHEX_schemaName\n  AND tablename = @TBEX_tableName\n  AND ddl NOT LIKE 'ALTER TABLE %'\nORDER BY table_id, schemaname, tablename, seq;", new Dictionary<string, object>
		{
			["SHEX_schemaName"] = objectSelector.ParentSchema,
			["TBEX_tableName"] = objectSelector.ObjectName
		});
	}

	public IEnumerable<ParameterizedQuery> GetViewDefinitionQuery(ObjectSelector objectSelector)
	{
		QueryUtils.ValidateRequiredObjectNameAndSchema(objectSelector);
		string value = RedshiftIdentifiers.UnquoteIdentifierPart(objectSelector.ParentSchema);
		string value2 = RedshiftIdentifiers.UnquoteIdentifierPart(objectSelector.ObjectName);
		yield return new ParameterizedQuery("WITH base_objects AS (\n    SELECT\n        c.oid,\n        n.nspname,\n        c.relname,\n        c.relnatts,\n        c.relkind,\n        pg_get_viewdef(c.oid, TRUE) as view_definition\n    FROM pg_catalog.pg_class c\n    JOIN pg_catalog.pg_namespace n ON c.relnamespace = n.oid\n    WHERE n.nspname = @SHEX_schemaName\n    AND c.relname = @VWEX_viewName\n    AND c.relkind = 'v'\n    AND n.nspname NOT IN ('information_schema', 'pg_catalog', 'pg_internal')\n),\ncomments AS (\n    SELECT\n        d.objoid,\n        d.objsubid,\n        d.description,\n        a.attname\n    FROM pg_catalog.pg_description d\n    LEFT JOIN pg_catalog.pg_attribute a\n        ON d.objoid = a.attrelid\n        AND d.objsubid = a.attnum\n    WHERE d.description IS NOT NULL\n)\nSELECT CASE\n    WHEN b.relnatts > 0 AND b.view_definition NOT ILIKE 'CREATE MATERIALIZED View%'\n    THEN 'CREATE VIEW ' || QUOTE_IDENT(b.nspname) || '.' || QUOTE_IDENT(b.relname) || ' AS\\n' || COALESCE(b.view_definition, '')\n    ELSE COALESCE(b.view_definition, '')\n    END || '\\n' AS ddl\nFROM base_objects b\nUNION ALL\nSELECT 'COMMENT ON VIEW ' || QUOTE_IDENT(b.nspname) || '.' || QUOTE_IDENT(b.relname) ||\n       ' IS ' || QUOTE_LITERAL(c.description) || ';'\nFROM base_objects b\nJOIN comments c ON b.oid = c.objoid AND c.objsubid = 0\nUNION ALL\nSELECT 'COMMENT ON COLUMN ' || QUOTE_IDENT(b.nspname) || '.' || QUOTE_IDENT(b.relname) ||\n       '.' || QUOTE_IDENT(c.attname) || ' IS ' || QUOTE_LITERAL(c.description) || ';'\nFROM base_objects b\nJOIN comments c ON b.oid = c.objoid AND c.objsubid > 0;", new Dictionary<string, object>
		{
			["SHEX_schemaName"] = value,
			["VWEX_viewName"] = value2
		});
	}

	public IEnumerable<ParameterizedQuery> GetMaterializedViewDefinitionQueries(ObjectSelector objectSelector)
	{
		QueryUtils.ValidateRequiredObjectNameAndSchema(objectSelector);
		string value = RedshiftIdentifiers.QuoteIdentifierPart(objectSelector.ParentSchema);
		string value2 = RedshiftIdentifiers.QuoteIdentifierPart(objectSelector.ObjectName);
		string query = $"SHOW VIEW {value}.{value2};";
		yield return new ParameterizedQuery(query);
		string value3 = RedshiftIdentifiers.UnquoteIdentifierPart(objectSelector.ParentSchema);
		string value4 = RedshiftIdentifiers.UnquoteIdentifierPart(objectSelector.ObjectName);
		yield return new ParameterizedQuery("WITH base_objects AS (\n    SELECT\n        c.oid,\n        n.nspname,\n        c.relname\n    FROM pg_catalog.pg_class c\n    JOIN pg_catalog.pg_namespace n ON c.relnamespace = n.oid\n    WHERE c.relkind = 'v'\n    AND n.nspname = @SHEX_schemaName\n    AND c.relname = @VWEX_viewName\n),\ndescriptions AS (\n    SELECT\n        2 AS sort_key_1,\n        0 AS sort_key_2,\n        'COMMENT ON VIEW ' || QUOTE_IDENT(b.nspname) || '.' || QUOTE_IDENT(b.relname) ||\n        ' IS ' || QUOTE_LITERAL(d.description) || ';' AS ddl\n    FROM base_objects b\n    JOIN pg_catalog.pg_description d ON b.oid = d.objoid\n    WHERE d.objsubid = 0\n    AND d.description IS NOT NULL\n    UNION ALL\n    SELECT\n        3 AS sort_key_1,\n        a.attnum AS sort_key_2,\n        'COMMENT ON COLUMN ' || QUOTE_IDENT(b.nspname) || '.' || QUOTE_IDENT(b.relname) || '.' ||\n        QUOTE_IDENT(a.attname) || ' IS ' || QUOTE_LITERAL(d.description) || ';' AS ddl\n    FROM base_objects b\n    JOIN pg_catalog.pg_attribute a ON b.oid = a.attrelid\n    JOIN pg_catalog.pg_description d ON a.attrelid = d.objoid AND a.attnum = d.objsubid\n    WHERE a.attnum > 0\n    AND NOT a.attisdropped\n    AND d.description IS NOT NULL\n)\nSELECT ddl\nFROM descriptions\nORDER BY sort_key_1, sort_key_2;", new Dictionary<string, object>
		{
			["SHEX_schemaName"] = value3,
			["VWEX_viewName"] = value4
		});
	}

	public IEnumerable<ParameterizedQuery> GetProcedureDefinitionQuery(ObjectSelector objectSelector)
	{
		QueryUtils.ValidateRequiredObjectNameAndSchema(objectSelector);
		string value = RedshiftIdentifiers.QuoteIdentifierPart(objectSelector.ParentSchema);
		string identifierPart = ((objectSelector.Parameters.Length != 0) ? (objectSelector.ObjectName + "(" + string.Join(",", objectSelector.Parameters) + ")") : (objectSelector.ObjectName + "()"));
		string value2 = RedshiftIdentifiers.QuoteIdentifierPart(identifierPart);
		string query = $"SHOW PROCEDURE {value}.{value2};";
		yield return new ParameterizedQuery(query);
	}

	public IEnumerable<ParameterizedQuery> GetFunctionDefinitionQuery(ObjectSelector objectSelector)
	{
		yield break;
	}

	public IEnumerable<ParameterizedQuery> GetSequenceDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetTableTypeDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<ParameterizedQuery> GetTriggerDefinitionQuery(ObjectSelector objectSelector)
	{
		throw new NotImplementedException();
	}
}
