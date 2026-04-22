using CrystalDecisions.Shared;

namespace CrystalReports.Helpers
{
    public static class ReportesConexion
    {
        public static ConnectionInfo getConexion()
        {
            return new ConnectionInfo
            {
                ServerName = "TU_SERVIDOR_SQL",   // Ejemplo: "localhost" o "MI_SERVIDOR"
                DatabaseName = "mitienda",        // Nombre de tu base de datos
                UserID = "sa",                    // Usuario SQL
                Password = "tu_password",         // Contraseña SQL
                IntegratedSecurity = false        // true si usas autenticación Windows
            };
        }
    }
}