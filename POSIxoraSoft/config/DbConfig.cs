using System;
using System.Configuration;

namespace POSIxoraSoft.dbConfig
{
    public sealed class DbConfig
    {
        public const string PosConnectionName = "firebird-POSIxoraSoft-db";

        //permite instanciarlos en otras clases
        private static readonly Lazy<DbConfig> _instance =
            new Lazy<DbConfig>(() => new DbConfig());

        public static DbConfig Instance => _instance.Value;

        public string PosConnectionString { get; }

        //lógica singleton
        private DbConfig()
        {
            var cs = ConfigurationManager.ConnectionStrings[PosConnectionName];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión '" + PosConnectionName + "' en App.config.");
            }

            PosConnectionString = cs.ConnectionString;
        }
    }
}