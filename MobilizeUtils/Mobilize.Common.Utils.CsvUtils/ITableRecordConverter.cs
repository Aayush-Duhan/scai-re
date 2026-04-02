namespace Mobilize.Common.Utils.CsvUtils;

public interface ITableRecordConverter<T>
{
	bool UseHeader { get; set; }

	string[] ColumnNames { get; set; }

	string[] ObjectToStringArray(T obj);

	T StringArrayToObject(string[] value);
}
