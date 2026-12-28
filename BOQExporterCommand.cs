using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using BOQExporter;
using Microsoft.Win32;
using System;

namespace BOQExporter
{
    [Transaction(TransactionMode.Manual)]
    public class BOQExporterCommand : IExternalCommand
    {
        public Result Execute( ExternalCommandData commandData,  ref string message,  ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // Create and show the BOQ Exporter window
            BOQExporterWindow window = new BOQExporterWindow(uidoc);
            window.ShowDialog();

            return Result.Succeeded;

        }
    }
}
