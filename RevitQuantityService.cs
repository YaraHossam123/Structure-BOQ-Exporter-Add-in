using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace BOQExporter
{
    public static class RevitQuantityService
    {
        /// <summary>
        /// Collects quantities from the Revit model for selected categories.
        /// </summary>
        public static Dictionary<string, double> GetQuantities(Document doc, List<BuiltInCategory> categoriesToInclude)
        {
            // Initialize quantities dictionary with MasterFormat codes
            var quantities = new Dictionary<string, double>
            {
                { "03 21 01", 0 }, // Rebar (TON)
                { "03 31 01", 0 }, // Foundation (m3)
                { "03 31 02", 0 }, // Footings (m3)
                { "03 31 03", 0 }, // Columns (m3)
                { "03 31 04", 0 }, // Slabs (m3)
                { "05 12 01", 0 }, // Steel Columns (TON)
                { "05 12 02", 0 }, // Steel Framing (TON)
            };

            // Loop through selected categories and calculate quantities
            foreach (var category in categoriesToInclude)
            {
                switch (category)
                {
                    case BuiltInCategory.OST_StructuralFoundation:
                        quantities["03 31 01"] = GetConcreteVolume(doc, category, true);  
                        quantities["03 31 02"] = GetConcreteVolume(doc, category, false); 
                        break;

                    case BuiltInCategory.OST_StructuralColumns:
                        quantities["03 31 03"] = GetConcreteVolume(doc, category);
                        quantities["05 12 01"] = GetSteelWeight(doc, category);
                        break;

                    case BuiltInCategory.OST_Floors:
                        quantities["03 31 04"] = GetConcreteVolume(doc, category);
                        break;

                    case BuiltInCategory.OST_StructuralFraming:
                        quantities["05 12 02"] = GetSteelWeight(doc, category);
                        break;
                }
            }

            // Get Rebar weights (standalone + system)
            var weights = GetRebarWeights(doc);
            quantities["03 21 01"] = weights.standaloneWeight + weights.systemWeight;

            return quantities;
        }

        // CONCRETE 
        private static double GetConcreteVolume(Document doc, BuiltInCategory category, bool includeBlinding = false)
        {
            double volume = 0;

            var elements = new FilteredElementCollector(doc)
                .OfCategory(category)
                .WhereElementIsNotElementType();

            foreach (var e in elements)
            {
                // Use HOST_VOLUME_COMPUTED parameter for volume
                var p = e.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
                if (p == null || !p.HasValue) continue;

                double v = UnitUtils.ConvertFromInternalUnits(p.AsDouble(), UnitTypeId.CubicMeters);

                // Include a percentage for blinding if needed
                if (includeBlinding) v *= 0.05;

                volume += v;
            }

            return Math.Round(volume, 2);
        }

        // STEEL 
        private static double GetSteelWeight(Document doc, BuiltInCategory category)
        {
            double weightKg = 0;

            var elements = new FilteredElementCollector(doc)
                .OfCategory(category)
                .WhereElementIsNotElementType();

            foreach (var e in elements)
            {
                var p = e.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
                if (p == null || !p.HasValue) continue;

                double vol = UnitUtils.ConvertFromInternalUnits(p.AsDouble(), UnitTypeId.CubicMeters);

                // Steel density ~7850 kg/m³
                weightKg += vol * 7850;
            }

            return Math.Round(weightKg / 1000, 2); // Convert kg to tons
        }

        // REBAR 
        /// <summary>
        /// Returns total weight of standalone and system rebars in the model.
        /// </summary>
        public static (double standaloneWeight, double systemWeight) GetRebarWeights(Document doc)
        {
            double standaloneWeight = 0;
            double systemWeight = 0;

            // Collect all Rebars
            var rebars = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Rebar)
                .WhereElementIsNotElementType()
                .OfClass(typeof(Rebar))
                .Cast<Rebar>();

            foreach (var rebar in rebars)
            {
                double weight = CalculateWeightFromGeometry(rebar);

                // Separate system rebars from standalone
                if (rebar is RebarInSystem)
                {
                    systemWeight += weight;
                }
                else
                {
                    standaloneWeight += weight;
                }
            }

            return (standaloneWeight, systemWeight);
        }

        // Calculate weight from the solid geometry of an element
        private static double CalculateWeightFromGeometry(Element element)
        {
            double volume = 0;

            Options options = new Options { ComputeReferences = true, DetailLevel = ViewDetailLevel.Fine };
            GeometryElement geom = element.get_Geometry(options);

            if (geom != null)
            {
                foreach (GeometryObject obj in geom)
                {
                    if (obj is Solid solid && solid.Volume > 0)
                        volume += solid.Volume;
                    else if (obj is GeometryInstance instance)
                    {
                        // Recursively sum solids in instances
                        GeometryElement instanceGeom = instance.GetInstanceGeometry();
                        foreach (GeometryObject instObj in instanceGeom)
                        {
                            if (instObj is Solid instSolid && instSolid.Volume > 0)
                                volume += instSolid.Volume;
                        }
                    }
                }
            }

            return volume * 7850; // Convert volume to weight (kg)
        }
    }
}
