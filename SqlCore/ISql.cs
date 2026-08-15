using System.Collections.Generic;
using System;
using TCore;

namespace TCore.SqlCore;

public interface ISql
{
    public bool InTransaction { get; }

    public ISqlTransaction? Transaction { get; }

    public ISqlCommand CreateCommand();
    public ISqlReader CreateReader();

    public int ExecuteNonQuery(
        string commandText,
        CustomizeCommandDelegate? customizeParams = null,
        TableAliases? aliases = null);

    public int ExecuteNonQuery(
        SqlCommandTextInit commandText,
        CustomizeCommandDelegate? customizeParams = null);

    public T ExecuteDelegatedQuery<T>(
        Guid crids,
        string query,
        ISqlReader.DelegateReader<T> delegateReader,
        TableAliases? aliases = null,
        CustomizeCommandDelegate? customizeDelegate = null) where T : new();

    public T ExecuteDelegatedQuery<T>(
        Guid crids,
        SqlCommandTextInit commandText,
        ISqlReader.DelegateReader<T> delegateReader,
        CustomizeCommandDelegate? customizeDelegate = null) where T : new();

    public T ExecuteMultiSetDelegatedQuery<T>(
        Guid crids,
        string sQuery,
        ISqlReader.DelegateMultiSetReader<T> delegateReader,
        TableAliases? aliases = null,
        CustomizeCommandDelegate? customizeDelegate = null) where T : new();

    public T ExecuteMultiSetDelegatedQuery<T>(
        Guid crids,
        SqlCommandTextInit commandText,
        ISqlReader.DelegateMultiSetReader<T> delegateReader,
        CustomizeCommandDelegate? customizeDelegate = null) where T : new();

    public ISqlReader ExecuteQuery(
        Guid crids,
        string query,
        TableAliases? aliases = null,
        CustomizeCommandDelegate? customizeDelegate = null);

    public ISqlReader ExecuteQuery(
        Guid crids,
        SqlCommandTextInit commandText,
        CustomizeCommandDelegate? customizeDelegate = null);

    public string SExecuteScalar(
        SqlCommandTextInit cmdText, CustomizeCommandDelegate? customizeParams = null);

    public int NExecuteScalar(
        SqlCommandTextInit cmdText, CustomizeCommandDelegate? customizeParams = null);

    public T TExecuteScalar<T>(
        SqlCommandTextInit cmdText, CustomizeCommandDelegate? customizeParams = null);

    public DateTime DttmExecuteScalar(SqlCommandTextInit cmdText, CustomizeCommandDelegate? customizeParams = null);

    public void BeginExclusiveTransaction();
    public void BeginTransaction();
    public void Rollback();
    public void Commit();
    public void Close();
}
