using System;
using System.Collections.Generic;
using System.Data;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    /// <summary>
    /// Runs SQL commands. The parameters are given as an object, for example
    /// new { OrderId = 5 }, and are always sent as SQL parameters.
    /// </summary>
    public interface IDbSession
    {
        List<T> Query<T>(string sql, Func<IDataRecord, T> map, object parameters = null);
        T Scalar<T>(string sql, object parameters = null);
        int Execute(string sql, object parameters = null);
    }

    public interface IDatabase : IDbSession
    {
        /// <summary>Runs several commands as one: all of them are saved, or none of them.</summary>
        void InTransaction(Action<IDbSession> work);
    }
}
