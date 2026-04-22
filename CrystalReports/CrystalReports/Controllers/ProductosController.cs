using CrystalReports.Models;
using System.IO;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Table = CrystalDecisions.CrystalReports.Engine.Table;
using CrystalReports.Helpers;

namespace CrystalReports.Controllers
{
    public class ProductosController : Controller
    {
        mitiendaEntities contexto = new mitiendaEntities();

        public ActionResult ReporteSimple()
        {
            return View();
        }

        public ActionResult ReporteParametrizado()
        {
            return View();
        }

        public ActionResult VerReporte()
        {
            var reporte = new ReportClass
            {
                FileName = Server.MapPath("~/Rpts/RptSimple.rpt")
            };

            // conexión para el reporte
            ConnectionInfo coninfo = ReportesConexion.getConexion(); // asegúrate que ReportesConexion sea una clase estática con este método
            foreach (Table item in reporte.Database.Tables)
            {
                TableLogOnInfo logoninfo = item.LogOnInfo;
                logoninfo.ConnectionInfo = coninfo;
                item.ApplyLogOnInfo(logoninfo);
            }

            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();

            Stream stream = reporte.ExportToStream(ExportFormatType.PortableDocFormat);
            return new FileStreamResult(stream, "application/pdf");
        }

        public ActionResult VerReporteParam(string parametro)
        {
            var reporte = new ReportClass
            {
                FileName = Server.MapPath("~/Rpts/RptParam.rpt")
            };

            // estableciendo un parámetro al reporte
            reporte.SetParameterValue("paramCategorias", parametro);

            // conexión para el reporte
            ConnectionInfo coninfo = ReportesConexion.getConexion();
            foreach (Table item in reporte.Database.Tables)
            {
                TableLogOnInfo logoninfo = item.LogOnInfo;
                logoninfo.ConnectionInfo = coninfo;
                item.ApplyLogOnInfo(logoninfo);
            }

            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();

            Stream stream = reporte.ExportToStream(ExportFormatType.PortableDocFormat);
            return new FileStreamResult(stream, "application/pdf");
        }
    }
}
