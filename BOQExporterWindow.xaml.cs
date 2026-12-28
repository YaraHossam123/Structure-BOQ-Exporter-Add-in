using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace BOQExporter
{
    public partial class BOQExporterWindow : Window
    {
        private UIDocument _uidoc;
        private Document _doc;

        // Parameterless constructor for designer support
        public BOQExporterWindow()
        {
            InitializeComponent();

            // Skip runtime-only initialization when in designer
            if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
            }
        }

        // Runtime constructor used in Revit
        public BOQExporterWindow(UIDocument uidoc) : this()
        {
            _uidoc = uidoc;
            _doc = uidoc.Document;
        }


        private void BrowseLogo_Click(object sender, RoutedEventArgs e)
        {
            // Let user select an image file for the project logo
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dlg.ShowDialog() == true)
            {
                txtLogoPath.Text = dlg.FileName;
            }
        }

        private void BrowseExport_Click(object sender, RoutedEventArgs e)
        {
            // Let user select the export path for the Excel BOQ
            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx"
            };
            if (dlg.ShowDialog() == true)
            {
                txtExportPath.Text = dlg.FileName;
            }
        }

        private void BrowseMasterFormat_Click(object sender, RoutedEventArgs e)
        {
            // Let user select the MasterFormat Excel template
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx"
            };
            if (dlg.ShowDialog() == true)
            {
                txtMasterFormatPath.Text = dlg.FileName;
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            // Required: Export path
            if (string.IsNullOrWhiteSpace(txtExportPath.Text))
            {
                MessageBox.Show("Please select an export path.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Prepare project info
            var project = new ProjectInfo
            {
                Name = string.IsNullOrWhiteSpace(txtProjectName.Text) ? "Untitled Project" : txtProjectName.Text,
                Owner = txtOwner.Text ?? string.Empty,
                Consultant = txtConsultant.Text ?? string.Empty,
                Contractor = txtContractor.Text ?? string.Empty,
                Revision = string.IsNullOrWhiteSpace(txtRevision.Text) ? "N/A" : txtRevision.Text,
                Date = dpDate.SelectedDate ?? DateTime.Today,
                LogoPath = File.Exists(txtLogoPath.Text) ? txtLogoPath.Text : string.Empty,
                ExportPath = txtExportPath.Text,
                MasterFormatPath = File.Exists(txtMasterFormatPath.Text) ? txtMasterFormatPath.Text : string.Empty
            };

            // Build selected categories list
            var selectedCategories = new List<BuiltInCategory>();
            if (chkFoundations.IsChecked == true) selectedCategories.Add(BuiltInCategory.OST_StructuralFoundation);
            if (chkColumns.IsChecked == true) selectedCategories.Add(BuiltInCategory.OST_StructuralColumns);
            if (chkFloors.IsChecked == true) selectedCategories.Add(BuiltInCategory.OST_Floors);
            if (chkFraming.IsChecked == true) selectedCategories.Add(BuiltInCategory.OST_StructuralFraming);
            if (chkWalls.IsChecked == true) selectedCategories.Add(BuiltInCategory.OST_Walls);

            selectedCategories.Add(BuiltInCategory.OST_Rebar); // always include Rebar

            // Get quantities
            var quantities = RevitQuantityService.GetQuantities(_doc, selectedCategories);

            // Export to Excel
            try
            {
                ExcelBOQWriter.WriteQuantities(project.ExportPath, project, quantities);
                MessageBox.Show("BOQ export completed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export BOQ.\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
