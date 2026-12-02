namespace OI.Glue.Models.Common;

public sealed record PagedResult<T>(IEnumerable<T> Data, long TotalRecordSize);