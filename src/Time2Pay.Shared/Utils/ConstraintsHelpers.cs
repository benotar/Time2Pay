namespace Time2Pay.Shared.Utils;

// TODO It's not finished yet
public static class ConstraintsHelpers
{
    public static string GetTableColumnValidName(string tableName, string columnName)
    {
        return $"ck_{tableName}_{columnName}_is_valid";
    }

    public static string GetEnumValidSql<TEnum>(string enumName) where TEnum : struct, Enum
    {
        return EnumHelpers.GetValuesExceptDefault<TEnum>().GetEnumInValues(enumName);
    }

    private static string GetEnumInValues<TEnum>(this TEnum[] parameters, string enumName) where TEnum : struct, Enum
    {
        var values = string.Join(", ", parameters.Select(value => $"\'{value}\'"));

        return $"{enumName} IN ({values})";
    }
}
