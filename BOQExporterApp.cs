using Autodesk.Revit.UI;
using System;
using System.Reflection;
using System.Windows.Media.Imaging;
using System.IO;
using System.Linq;

namespace BOQExporter
{
    public class BOQExporterApp : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            string tabName = "Kaitech Addins";
            string panelName = "Structure";
            string buttonName = "BOQExporter";

            string assemblyPath = Assembly.GetExecutingAssembly().Location;

            try
            {
                // Create Ribbon Tab
                try { application.CreateRibbonTab(tabName); } catch { }

                // Create Ribbon Panel
                RibbonPanel panel = application.GetRibbonPanels(tabName)
                                             .FirstOrDefault(p => p.Name == panelName);
                if (panel == null)
                {
                    panel = application.CreateRibbonPanel(tabName, panelName);
                }

                // Check if button already exists
                var existing = panel.GetItems()
                                    .OfType<PushButton>()
                                    .FirstOrDefault(i => i.Name == $"{buttonName}_Btn");

                if (existing == null)
                {
                    // Create PushButton
                    PushButtonData btnData = new PushButtonData(
                        $"{buttonName}_Btn",
                        buttonName,
                        assemblyPath,
                        "BOQExporter.BOQExporterCommand"
                    );

                    PushButton btn = panel.AddItem(btnData) as PushButton;

                    // Load image
                    string imgPath = @"C:\Users\yarah\Desktop\KAITECH -ASS\Graduation Project\icons8-export-excel-25.png";

                    if (File.Exists(imgPath))
                    {
                        btn.LargeImage = new BitmapImage(new Uri(imgPath));
                    }
                }
            }


            catch (Exception ex)
            {
                TaskDialog.Show("Warning", ex.Message);
                return Result.Failed;
            }

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        /// <summary>
        /// Initializes the BOQ Exporter add-in by loading required UI libraries
        /// and registering a custom assembly resolver to avoid dependency issues.
        /// Exceptions during loading are shown in a Revit TaskDialog.
        /// </summary>
        static BOQExporterApp()
        {
            try
            {
                LoadLibraries();
            }
            catch (Exception ex)
            {
                TaskDialog.Show("BOQ Exporter Warning", ex.Message);
            }
        }

        private static void LoadLibraries()
        {
            LoadLibrary("MaterialDesignThemes.Wpf.dll");
            LoadLibrary("MaterialDesignColors.dll");
        }

        private static void LoadLibrary(string assemblyName)
        {
            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
            {
                string dllName = new AssemblyName(args.Name).Name + ".dll";
                string dllPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), dllName);

                if (File.Exists(dllPath))
                    return Assembly.LoadFrom(dllPath);

                return null;
            };
        }
    }
}
