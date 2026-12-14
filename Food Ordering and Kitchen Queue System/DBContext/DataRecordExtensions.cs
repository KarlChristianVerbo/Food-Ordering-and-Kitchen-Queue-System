using System;
using System.Data;

namespace Food_Ordering_and_Kitchen_Queue_System.DBContext
{
    public static class DataRecordExtensions
    {
        /// <summary>Reads a column. NULL becomes the default value, and text becomes an enum when asked for.</summary>
        public static T Get<T>(this IDataRecord record, string column)
        {
            object value = record[column];
            if (value == DBNull.Value)
            {
                return default(T);
            }

            Type type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return type.IsEnum
                ? (T)Enum.Parse(type, (string)value)
                : (T)Convert.ChangeType(value, type);
        }
    }
}
