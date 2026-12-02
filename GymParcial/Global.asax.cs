using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using GymParcial.Data;

namespace GymParcial
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            InicializarBaseDeDatosConReintentos();
        }

        private static void InicializarBaseDeDatosConReintentos()
        {
            const int intentosMaximos = 3;
            for (int intento = 1; intento <= intentosMaximos; intento++)
            {
                try
                {
                    using (var context = new GymDbContext())
                    {
                        SeedData.Initialize(context);
                    }
                    return;
                }
                catch (Exception) when (intento < intentosMaximos)
                {
                    // Si una sesión anterior de LocalDB se cerró de golpe, el archivo .mdf puede
                    // quedar registrado como adjunto (error 1832) e impedir un nuevo adjuntado.
                    // Se libera esa referencia y se reintenta antes de fallar definitivamente.
                    IntentarLiberarBaseDeDatos();
                    System.Threading.Thread.Sleep(1500);
                }
            }
        }

        private static void IntentarLiberarBaseDeDatos()
        {
            try
            {
                using (var conexion = new System.Data.SqlClient.SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True"))
                {
                    conexion.Open();
                    using (var comando = conexion.CreateCommand())
                    {
                        comando.CommandText =
                            "IF DB_ID('GymDB') IS NOT NULL " +
                            "BEGIN " +
                            "  ALTER DATABASE [GymDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                            "  EXEC sp_detach_db 'GymDB'; " +
                            "END";
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Si no se puede liberar, el siguiente intento reportará el error real.
            }
        }
    }
}
