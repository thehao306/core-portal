using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace TSFramework.Core.Utils
{
    public static class EDataTable
    {
        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            var props =
                TypeDescriptor.GetProperties(typeof(T));
            var table = new DataTable();
            for (var i = 0; i < props.Count; i++)
            {
                var prop = props[i];
                table.Columns.Add(prop.Name, prop.PropertyType);
            }

            var values = new object[props.Count];
            foreach (var item in data)
            {
                for (var i = 0; i < values.Length; i++) values[i] = props[i].GetValue(item);
                table.Rows.Add(values);
            }

            return table;
        }

        public static DataTable ToDataTableWithTypes<T>(this IList<T> data)
        {
            var table = new DataTable();
            // tạo cột đúng kiểu dữ liệu
            PropertyInfo[] props = (typeof(T)).GetProperties();
            foreach (PropertyInfo pi in props)
            {
                Type ColumnType = pi.PropertyType;
                if ((ColumnType.IsGenericType))
                {
                    ColumnType = ColumnType.GetGenericArguments()[0];
                }
                table.Columns.Add(pi.Name, ColumnType);
            }

            // lấy giá trị đúng kiểu dữ liệu (chỉ kiểu dữ liệu của hệ thống)
            foreach (T item in data)
            {
                DataRow dr = table.NewRow();
                foreach (PropertyInfo pi in props)
                {
                    if (pi.GetValue(item, null) != null)
                    {
                        dr[pi.Name] = pi.GetValue(item);
                    }
                    else
                    {
                        switch (pi.PropertyType.Name)
                        {
                            case "Boolean": dr[pi.Name] = false; break;
                            case "Char": dr[pi.Name] = '\x0000'; break;
                            case "String": dr[pi.Name] = ""; break;
                            case "Int32": dr[pi.Name] = 0; break;
                            case "Int64": dr[pi.Name] = 0; break;
                            case "Single": dr[pi.Name] = 0.0; break;
                            case "Double": dr[pi.Name] = 0.0; break;
                            case "Decimal": dr[pi.Name] = 0.0; break;
                            case "Byte": dr[pi.Name] = 0; break;
                            default: dr[pi.Name] = pi.GetValue(item, null); break;
                        }
                    }
                }
                table.Rows.Add(dr);
            }
            return table;
        }

        public static DataTable ToPivotTable<T, TColumn, TRow, TData>(
            this IEnumerable<T> source,
            Func<T, TColumn> columnSelector,
            Expression<Func<T, TRow>> rowSelector,
            Func<IEnumerable<T>, TData> dataSelector)
        {
            var table = new DataTable();
            var rowName = ((MemberExpression)rowSelector.Body).Member.Name;
            table.Columns.Add(new DataColumn(rowName));
            var columns = source.Select(columnSelector).Distinct();

            var enumerable = columns.ToList();
            foreach (var column in enumerable)
                table.Columns.Add(new DataColumn(column.ToString()));

            var rows = source.GroupBy(rowSelector.Compile())
                .Select(rowGroup => new
                {
                    rowGroup.Key,
                    Values = enumerable.GroupJoin(
                        rowGroup,
                        c => c,
                        columnSelector,
                        (c, columnGroup) => dataSelector(columnGroup))
                });

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Key);
                dataRow.ItemArray = items.ToArray();
                table.Rows.Add(dataRow);
            }

            return table;
        }
    }
}