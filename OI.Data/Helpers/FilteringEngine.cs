
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using OI.Common.Extensions.Comparison;
using OI.Glue.Models;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

[assembly:InternalsVisibleTo("OI.Data.Tests")]

namespace OI.Data.Helpers;

/// <summary>
/// Class FilteringEngine.
/// </summary>
internal static class FilteringEngine
{
    public const string AND_LOGICAL_OPERATOR = "and";
    public const string OR_LOGICAL_OPERATOR = "or";
    public const string EQUALS_COMPARISON = "equals";
    public const string NOT_EQUALS_COMPARISON = "notEquals";
    public const string STARTS_WITH_COMPARISON = "startsWith";
    public const string CONTAINS_COMPARISON = "contains";
    public const string NOT_CONTAINS_COMPARISON = "notContains";
    public const string ENDS_WITH_COMPARISON = "endsWith";


    /// <summary>
    /// Builds the filter query asynchronous.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dbSet">The database set.</param>
    /// <param name="filterCriteria">The filter criteria.</param>
    /// <param name="cancellationToken">The cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
    /// <returns>Task&lt;IQueryable&lt;T&gt;&gt;.</returns>
    public static Task<IQueryable<T>> BuildFilterQueryAsync<T>(this DbSet<T> dbSet,
        Dictionary<string, IFilterMetaData[]> filterCriteria = null!,
        CancellationToken cancellationToken = default) where T : class
    {
        return dbSet.AsQueryable().BuildFilterQueryAsync(filterCriteria, cancellationToken);
        //Task task = Task.Run(() =>
        //{
        //    IQueryable<T> query = dbSet.AsQueryable();


        //    filterCriteria ??= new Dictionary<string, IFilterMetaData[]>();
        //    LambdaExpression filterExpression = BuildLambdaExpression<T>(filterCriteria);


        //    MethodInfo whereMethodRef = typeof(Queryable).GetMethods()
        //        .First(m => m.Name == "Where" && m.IsGenericMethodDefinition && m.GetParameters().Length == 2);

        //    MethodInfo whereMethod = whereMethodRef.MakeGenericMethod(typeof(T));

        //    MethodCallExpression whereCallExpression = Expression.Call(
        //        whereMethod,
        //        query.Expression,
        //        filterExpression);

        //    finalQuery = query.Provider.CreateQuery<T>(whereCallExpression);
        //    return Task.CompletedTask;
        //}, cancellationToken);
        //Task.WaitAll(task);
        //return Task.FromResult(finalQuery);
    }

    public static Task<IQueryable<T>> BuildFilterQueryAsync<T>(this IQueryable<T> query,
        Dictionary<string, IFilterMetaData[]> filterCriteria = null!,
        CancellationToken cancellationToken = default) where T : class
    {
        IQueryable<T> finalQuery = query.AsQueryable();
        Task task = Task.Run(() =>
        {
            IQueryable<T> queryable = query.AsQueryable();


            filterCriteria ??= new Dictionary<string, IFilterMetaData[]>();
            LambdaExpression filterExpression = BuildLambdaExpression<T>(filterCriteria);


            MethodInfo whereMethodRef = typeof(Queryable).GetMethods()
                .First(m => m.Name == "Where" && m.IsGenericMethodDefinition && m.GetParameters().Length == 2);

            MethodInfo whereMethod = whereMethodRef.MakeGenericMethod(typeof(T));

            MethodCallExpression whereCallExpression = Expression.Call(
                whereMethod,
                queryable.Expression,
                filterExpression);

            finalQuery = queryable.Provider.CreateQuery<T>(whereCallExpression);
            return Task.CompletedTask;
        }, cancellationToken);
        Task.WaitAll(task);
        return Task.FromResult(finalQuery);
    }

    /// <summary>
    /// Builds the lambda expression used in a where clause on a collection like a List&lt;T&gt;>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="filters">The filters.</param>
    /// <returns>Func&lt;T, System.Boolean&gt;.</returns>
    public static Func<T, bool> BuildLambdaExpressionForCollections<T>(Dictionary<string, IFilterMetaData[]> filters)
    {
        LambdaExpression filterExpression = BuildLambdaExpression<T>(filters);
        return (Func<T, bool>)filterExpression.Compile();
    }

    /// <summary>
    /// Builds the lambda expression used in a where clause.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="filters">The filters.</param>
    /// <returns>Func&lt;T, System.Boolean&gt;.</returns>
    private static LambdaExpression BuildLambdaExpression<T>(Dictionary<string, IFilterMetaData[]> filters)
    {
        Type dataType = typeof(T);
        ParameterExpression pe = Expression.Parameter(dataType, dataType.Name[..1]);
        Expression e1 = BuildExpressions(pe, filters);

        Type func = typeof(Func<T, bool>);
        if (e1.IsEmpty())
        {
            e1 = Expression.Constant(true);
        }

        LambdaExpression predicate = Expression.Lambda(func, e1, pe);
        return predicate;
    }

    /// <summary>
    /// Builds the expressions.
    /// </summary>
    /// <param name="pe">The pe.</param>
    /// <param name="filters">The filters.</param>
    /// <returns>Expression.</returns>
    private static Expression BuildExpressions(ParameterExpression pe, Dictionary<string, IFilterMetaData[]> filters)
    {
        Expression returnValue = null!;
        foreach (string propertyName in filters.Keys)
        {
            IFilterMetaData[] propertyFilters = filters[propertyName];
            Expression propertyExpression = null!;
            foreach (IFilterMetaData propertyFilter in propertyFilters)
            {
                if ((propertyFilter.LogicalOperator ?? string.Empty).IsEmpty() ||
                    (propertyFilter.MatchMode ?? string.Empty).IsEmpty() ||
                    (propertyFilter.SearchValue ?? string.Empty).IsEmpty())
                {
                    continue;
                }

                Expression nodeExpression = BuildPropertyExpression(pe, propertyName, propertyFilter.MatchMode!,
                    propertyFilter.SearchValue!);

                if (propertyExpression == null)
                {
                    propertyExpression = nodeExpression;
                }
                else
                {
                    switch (propertyFilter.LogicalOperator)
                    {
                        case AND_LOGICAL_OPERATOR:
                            propertyExpression = Expression.And(nodeExpression, propertyExpression);
                            break;
                        case OR_LOGICAL_OPERATOR:
                            propertyExpression = Expression.Or(nodeExpression, propertyExpression);
                            break;
                    }
                }
            }

            if (propertyExpression == null)
            {
                continue;
            }

            returnValue = returnValue != null ? Expression.And(propertyExpression, returnValue) : propertyExpression;
        }

        return returnValue;
    }

    /// <summary>
    /// Builds the property expression.
    /// </summary>
    /// <param name="pe">The pe.</param>
    /// <param name="incomingProperty">The incoming property.</param>
    /// <param name="comparisonOperation">The comparison operation.</param>
    /// <param name="compareValue">The compare value.</param>
    /// <returns>Expression.</returns>
    private static Expression BuildPropertyExpression(Expression pe, string incomingProperty,
        string comparisonOperation, object compareValue)
    {
#pragma warning disable IDE0059
        Expression returnValue = null!;

        returnValue = BuildValueExpression(pe, incomingProperty, comparisonOperation, compareValue);

        return returnValue;
    }

    /// <summary>
    /// Builds the value expression.
    /// </summary>
    /// <param name="workingExpression">The working expression.</param>
    /// <param name="propertyName">Name of the property.</param>
    /// <param name="comparisonOperation">The comparison operation.</param>
    /// <param name="compareValue">The compare value.</param>
    /// <returns>Expression.</returns>
    private static Expression BuildValueExpression(Expression workingExpression, string propertyName,
        string comparisonOperation, object compareValue)
    {
        workingExpression = Expression.Property(workingExpression, propertyName);
        Expression valueExpression = BuildValueExpression(compareValue, ref workingExpression);
        Expression returnValue = BuildComparisonExpression(comparisonOperation, workingExpression, valueExpression);
        return returnValue;
    }

    /// <summary>
    /// Builds the value expression.
    /// </summary>
    /// <param name="compareValue">The compare value.</param>
    /// <param name="workingExpression">The working expression.</param>
    /// <returns>Expression.</returns>
    //private static Expression BuildValueExpression(object compareValue, ref Expression workingExpression)
    //{
    //    Expression valueExpression;
    //    if (workingExpression.Type == typeof(decimal))
    //    {
    //        valueExpression =
    //            Expression.Constant(decimal.Parse(compareValue.ToString() ??
    //                                              throw new InvalidOperationException())); // this will be the value
    //    }
    //    else if (workingExpression.Type == typeof(DateTime))
    //    {
    //        valueExpression =
    //            Expression.Constant(DateTime.Parse(compareValue.ToString() ??
    //                                               throw new InvalidOperationException())); // this will be the value
    //    }
    //    else if (workingExpression.Type == typeof(int))
    //    {
    //        valueExpression =
    //            Expression.Constant(int.Parse(compareValue.ToString() ??
    //                                          throw new InvalidOperationException())); // this will be the value
    //    }
    //    else if (workingExpression.Type == typeof(string))
    //    {
    //        valueExpression =
    //            Expression.Constant(compareValue.ToString(),
    //                typeof(string)); //Expression.Constant(0); // this will be the value
    //    }
    //    else if (workingExpression.Type == typeof(bool))
    //    {
    //        if (bool.TryParse((string?)compareValue, out bool value) == false)
    //        {
    //            value = false;
    //        }

    //        valueExpression = Expression.Constant(value);
    //    }
    //    else
    //    {
    //        valueExpression = Expression.Constant(compareValue); // this will be the value
    //    }

    //    return valueExpression;
    //}

    /// <summary>
    /// Builds the comparison expression.
    /// </summary>
    /// <param name="comparisonOperation">The comparison operation.</param>
    /// <param name="workingExpression">The working expression.</param>
    /// <param name="valueExpression">The value expression.</param>
    /// <returns>Expression.</returns>
    /// <exception cref="Exception">Malformed comparison</exception>
    /// <exception cref="ArgumentOutOfRangeException">comparisonOperation - null</exception>
    //private static Expression BuildComparisonExpression(string comparisonOperation, Expression workingExpression,
    //    Expression valueExpression)
    //{
    //    Expression returnValue;
    //    Expression left;
    //    MethodInfo method;
    //    switch (comparisonOperation.Trim())
    //    {
    //        case "":
    //            throw new Exception("Malformed comparison");
    //        case EQUALS_COMPARISON:
    //            returnValue = Expression.Equal(workingExpression, valueExpression);
    //            break;
    //        case NOT_EQUALS_COMPARISON:
    //            returnValue = Expression.NotEqual(workingExpression, valueExpression);
    //            break;
    //        case STARTS_WITH_COMPARISON:
    //            if (valueExpression.Type == typeof(string))
    //            {
    //                left = workingExpression;
    //                method = typeof(string).GetMethods().First(m => m.Name == "StartsWith");
    //                workingExpression = Expression.Call(left,
    //                    method,
    //                    valueExpression);
    //                returnValue = workingExpression;
    //            }
    //            else
    //            {
    //                returnValue = Expression.Constant(true);
    //            }

    //            break;
    //        case CONTAINS_COMPARISON:
    //            if (valueExpression.Type == typeof(string))
    //            {
    //                left = workingExpression;
    //                method = typeof(string).GetMethods().First(m => m.Name == "Contains");
    //                workingExpression = Expression.Call(left,
    //                    method,
    //                    valueExpression);
    //                returnValue = workingExpression;
    //            }
    //            else
    //            {
    //                returnValue = Expression.Constant(true);
    //            }

    //            break;
    //        case NOT_CONTAINS_COMPARISON:
    //            if (valueExpression.Type == typeof(string))
    //            {
    //                left = workingExpression;
    //                method = typeof(string).GetMethods().First(m => m.Name == "Contains");
    //                workingExpression = Expression.Call(left,
    //                    method,
    //                    valueExpression);
    //                returnValue = Expression.Not(workingExpression);
    //            }
    //            else
    //            {
    //                returnValue = Expression.Constant(true);
    //            }

    //            break;
    //        case ENDS_WITH_COMPARISON:
    //            if (valueExpression.Type == typeof(string))
    //            {
    //                left = workingExpression;
    //                method = typeof(string).GetMethods().First(m => m.Name == "EndsWith");
    //                workingExpression = Expression.Call(left,
    //                    method,
    //                    valueExpression);
    //                returnValue = workingExpression;
    //            }
    //            else
    //            {
    //                returnValue = Expression.Constant(true);
    //            }

    //            break;
    //        default:
    //            throw new ArgumentOutOfRangeException(nameof(comparisonOperation), comparisonOperation, null);
    //    }

    //    return returnValue;
    //}

    private static Expression BuildValueExpression(object compareValue, ref Expression workingExpression)
    {
        Expression valueExpression;
        if (workingExpression.Type == typeof(decimal))
        {
            valueExpression =
                Expression.Constant(decimal.Parse(compareValue.ToString() ??
                                                  throw new InvalidOperationException(), CultureInfo.InvariantCulture));
        }
        else if (IsDateTime(workingExpression.Type)) // DateTime and DateTime?
        {
            if (compareValue is DateTime dateValue)
            {
                valueExpression = Expression.Constant(dateValue);
            }
            else
            {
                string text = compareValue?.ToString() ?? throw new InvalidOperationException();

                if (TryParsePartialDate(text, out PartialDate? partial) && partial is not null)
                {
                    // Complete date => ordinary DateTime constant.
                    // Incomplete date => PartialDate constant (handled in BuildComparisonExpression).
                    valueExpression = partial is { Year: not null, Month: not null, Day: not null }
                        ? Expression.Constant(new DateTime(partial.Year.Value, partial.Month.Value, partial.Day.Value))
                        : Expression.Constant(partial);
                }
                else
                {
                    // Text with a time part, month names, etc.
                    valueExpression = Expression.Constant(
                        DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.None));
                }
            }
        }
        else if (workingExpression.Type == typeof(int))
        {
            valueExpression =
                Expression.Constant(int.Parse(compareValue.ToString() ??
                                              throw new InvalidOperationException()));
        }
        else if (workingExpression.Type == typeof(string))
        {
            valueExpression = Expression.Constant(compareValue.ToString(), typeof(string));
        }
        else if (workingExpression.Type == typeof(bool))
        {
            if (bool.TryParse((string?)compareValue, out bool value) == false)
            {
                value = false;
            }

            valueExpression = Expression.Constant(value);
        }
        else
        {
            valueExpression = Expression.Constant(compareValue);
        }

        return valueExpression;
    }

    private static Expression BuildComparisonExpression(string comparisonOperation,
        Expression workingExpression, Expression valueExpression)
    {
        Expression returnValue;
        MethodInfo method;
        bool isDate = IsDateTime(workingExpression.Type);

        switch (comparisonOperation.Trim())
        {
            case "":
                throw new Exception("Malformed comparison");

            case EQUALS_COMPARISON:
                if (isDate && valueExpression is ConstantExpression { Value: PartialDate pdEq })
                {
                    returnValue = BuildPartialDateMatch(workingExpression, pdEq);
                    break;
                }

                NormalizeForEquality(ref workingExpression, ref valueExpression);
                returnValue = Expression.Equal(workingExpression, valueExpression);
                break;

            case NOT_EQUALS_COMPARISON:
                if (isDate && valueExpression is ConstantExpression { Value: PartialDate pdNe })
                {
                    returnValue = Expression.Not(BuildPartialDateMatch(workingExpression, pdNe));
                    break;
                }

                NormalizeForEquality(ref workingExpression, ref valueExpression);
                returnValue = Expression.NotEqual(workingExpression, valueExpression);
                break;

            case STARTS_WITH_COMPARISON:
                if (isDate)
                {
                    returnValue = BuildDateMatch(workingExpression, valueExpression)
                                  ?? Expression.Constant(true);
                }
                else if (valueExpression.Type == typeof(string))
                {
                    method = typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!;
                    returnValue = Expression.Call(workingExpression, method, valueExpression);
                }
                else
                {
                    returnValue = Expression.Constant(true);
                }

                break;

            case CONTAINS_COMPARISON:
                if (isDate)
                {
                    returnValue = BuildDateMatch(workingExpression, valueExpression)
                                  ?? Expression.Constant(true);
                }
                else if (valueExpression.Type == typeof(string))
                {
                    method = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
                    returnValue = Expression.Call(workingExpression, method, valueExpression);
                }
                else
                {
                    returnValue = Expression.Constant(true);
                }

                break;

            case NOT_CONTAINS_COMPARISON:
                if (isDate)
                {
                    Expression? match = BuildDateMatch(workingExpression, valueExpression);
                    returnValue = match != null ? Expression.Not(match) : Expression.Constant(true);
                }
                else if (valueExpression.Type == typeof(string))
                {
                    method = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
                    returnValue = Expression.Not(Expression.Call(workingExpression, method, valueExpression));
                }
                else
                {
                    returnValue = Expression.Constant(true);
                }

                break;

            case ENDS_WITH_COMPARISON:
                if (isDate)
                {
                    returnValue = BuildDateMatch(workingExpression, valueExpression)
                                  ?? Expression.Constant(true);
                }
                else if (valueExpression.Type == typeof(string))
                {
                    method = typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) })!;
                    returnValue = Expression.Call(workingExpression, method, valueExpression);
                }
                else
                {
                    returnValue = Expression.Constant(true);
                }

                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(comparisonOperation), comparisonOperation, null);
        }

        return returnValue;
    }

    private sealed record PartialDate(int? Year, int? Month, int? Day);

    // Returns false when the text isn't a numeric partial date (has a time, month name, etc.)
    // so the caller can fall back to DateTime.Parse.

    //************************************************************************************************
    //    Numeric partial dates
    //
    //These are parsed by TryParsePartialDate. Order is month-first, except that a leading 4-digit number is read as year-first.
    //Input examples	Parsed as	Matches
    //2006	Year	Any date in 2006
    //2006/, /2006, //2006	Year	Any date in 2006
    //11/2006, 11-2006, 11 2006, 11//2006	Month + year	Any day in November 2006
    //2006/11, 2006-11	Year + month	Any day in November 2006
    //11/15, 11-15, 11.15, 11 15, 11/15/	Month + day	November 15 of any year
    //11, 11/	Month only	Any day in November, any year
    //15, /15	Day only	The 15th of any month and year
    ///15/2006, 15/2006*	Day + year	The 15th of any month in 2006
    //2006//15	Year + day	The 15th of any month in 2006
    //
    //*Careful: 15/2006 is read as month 15 + year 2006 and throws. Use /15/2006 for day + year.
    //
    //Full dates
    //
    //A full date becomes a normal DateTime at midnight.
    //
    //Input examples	Parsed as
    //11/15/2006, 11-15-2006, 11.15.2006, 11 15 2006	Month/day/year
    //2006-11-15, 2006/11/15, 2006.11.15	Year/month/day
    //11/15/06	Two-digit year, expanded by the .NET invariant calendar (00 to 29 become 2000 to 2029, 30 to 99 become 1930 to 1999)
    //Fallback to DateTime.Parse (invariant culture)
    //
    //Anything with a : or non-numeric text goes to DateTime.Parse. The result is a full DateTime, not a partial:
    //
    //2006-11-15T10:30:00
    //11/15/2006 3:30 PM
    //Nov 15, 2006
    //November 15, 2006
    //Nov 15, which fills in the current year
    //November 2006, which becomes November 1, 2006
    //Ambiguities and limits to document
    //A bare number is read as a year if it has 4 digits, a month if it is 1 to 12, and otherwise a day (13 to 31). Anything else, such as 0 or 99, throws.
    //Two-part values with no 4-digit part are always month/day. 11/26 means November 26, not November 2026. Use 11/2026 or 2026/11 for month + year.
    //Day-first formats such as 15/11/2006 are not supported. They throw because 15 is read as a month.
    //Invalid values throw FormatException: month 13, day 32, 2/30, 2/29 in a non-leap year when a year is given, and year 0. 2/29 with no year is accepted.
    //Unparseable text throws FormatException from DateTime.Parse.
    //More than 3 parts (such as 1/2/3/4) falls through to DateTime.Parse, which will most likely throw.
    //************************************************************************************************
    private static bool TryParsePartialDate(string input, out PartialDate? result)
    {
        result = null;
        string text = input.Trim();
        if (text.Length == 0 || text.Contains(':')) return false;

        // "11 / 15", "11-15", "11.15", "11 2006" => "11/15", "11/2006"
        text = Regex.Replace(text, @"\s*([/\-.])\s*", "$1");
        text = Regex.Replace(text, @"[\-.\s]+", "/");

        string[] parts = text.Split('/');
        if (parts.Length > 3 || parts.Any(p => p.Length > 0 && !p.All(char.IsDigit)))
            return false;

        string[] slots = new string[3]; // [0]=year, [1]=month, [2]=day
        switch (parts.Length)
        {
            case 3:
                if (parts[0].Length == 4)
                {
                    slots[0] = parts[0];
                    slots[1] = parts[1];
                    slots[2] = parts[2];
                } // y/m/d
                else
                {
                    slots[1] = parts[0];
                    slots[2] = parts[1];
                    slots[0] = parts[2];
                } // m/d/y

                break;
            case 2:
                if (parts[0].Length == 4)
                {
                    slots[0] = parts[0];
                    slots[1] = parts[1];
                } // y/m
                else if (parts[1].Length == 4)
                {
                    if (int.TryParse(parts[0], out int n) && n is >= 1 and <= 12)
                    {
                        slots[1] = parts[0]; //month
                    }
                    else
                    {
                        slots[2] = parts[0];//day
                    }
                    slots[0] = parts[1];
                } // m/y
                else
                {
                    slots[1] = parts[0];
                    slots[2] = parts[1];
                } // m/d

                break;
            case 1:
                if (parts[0].Length == 4) slots[0] = parts[0]; // year
                else if (int.TryParse(parts[0], out int n) && n is >= 1 and <= 12) slots[1] = parts[0]; // month
                else slots[2] = parts[0]; // day
                break;
        }

        int? Num(string s) => string.IsNullOrEmpty(s) ? null : int.Parse(s, CultureInfo.InvariantCulture);

        int? year = Num(slots[0]);
        int? month = Num(slots[1]);
        int? day = Num(slots[2]);

        if (year is null && month is null && day is null) return false;

        if (year is < 100) year = CultureInfo.InvariantCulture.Calendar.ToFourDigitYear(year.Value);
        if (year is < 1 or > 9999) throw new FormatException($"Invalid year in '{input}'.");
        if (month is < 1 or > 12) throw new FormatException($"Invalid month in '{input}'.");
        if (day is < 1 or > 31) throw new FormatException($"Invalid day in '{input}'.");

        if (month.HasValue && day.HasValue &&
            day > DateTime.DaysInMonth(year ?? 2000, month.Value))
            throw new FormatException($"'{input}' is not a valid date.");

        result = new PartialDate(year, month, day);
        return true;
    }

// Used by BuildComparisonExpression (not by BuildValueExpression)
    private static Expression BuildPartialDateMatch(Expression left, PartialDate p)
    {
        if (p.Year is int y && p.Day is null)
        {
            DateTime start = new DateTime(y, p.Month ?? 1, 1);
            DateTime end = p.Month.HasValue ? start.AddMonths(1) : start.AddYears(1);
            return BuildDateRange(left, start, end);
        }

        bool nullable = Nullable.GetUnderlyingType(left.Type) != null;
        Expression date = nullable ? Expression.Property(left, "Value") : left;

        List<Expression> conditions = new List<Expression>();
        if (p.Year.HasValue)
            conditions.Add(Expression.Equal(Expression.Property(date, "Year"), Expression.Constant(p.Year.Value)));
        if (p.Month.HasValue)
            conditions.Add(Expression.Equal(Expression.Property(date, "Month"), Expression.Constant(p.Month.Value)));
        if (p.Day.HasValue)
            conditions.Add(Expression.Equal(Expression.Property(date, "Day"), Expression.Constant(p.Day.Value)));

        Expression body = conditions.Aggregate(Expression.AndAlso);
        return nullable ? Expression.AndAlso(Expression.Property(left, "HasValue"), body) : body;
    }

    private static bool IsDateTime(Type t) => (Nullable.GetUnderlyingType(t) ?? t) == typeof(DateTime);

    // Lifts nullable mismatches and parses string constants into DateTime for equals/notEquals
    private static void NormalizeForEquality(ref Expression left, ref Expression right)
    {
        if (left.Type == right.Type) return;

        // DateTime vs DateTime? in either direction
        if (Nullable.GetUnderlyingType(left.Type) == right.Type)
        {
            right = Expression.Convert(right, left.Type);
            return;
        }

        if (Nullable.GetUnderlyingType(right.Type) == left.Type)
        {
            left = Expression.Convert(left, right.Type);
            return;
        }

        // DateTime property vs string constant
        if (IsDateTime(left.Type) && right is ConstantExpression { Value: string s })
        {
            if (!DateTime.TryParse(s, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out DateTime dt))
                throw new FormatException($"Cannot parse '{s}' as a DateTime.");

            right = Expression.Constant(dt, left.Type);
        }
    }

    // Whole-unit range: left >= start AND left < end
    private static Expression BuildDateRange(Expression left, DateTime start, DateTime end) =>
        Expression.AndAlso(
            Expression.GreaterThanOrEqual(left, Expression.Constant(start, left.Type)),
            Expression.LessThan(left, Expression.Constant(end, left.Type)));

    private static Expression? BuildDateMatch(Expression left, Expression value)
    {
        switch (value)
        {
            case ConstantExpression { Value: PartialDate partial }:
                return BuildPartialDateMatch(left, partial);
            case ConstantExpression { Value: DateTime parsed }:
                // Midnight => the whole day; otherwise that exact moment
                return parsed.TimeOfDay == TimeSpan.Zero
                    ? BuildDateRange(left, parsed, parsed.AddDays(1))
                    : Expression.Equal(left, Expression.Constant(parsed, left.Type));
            default:
                return null;
        }
    }


}