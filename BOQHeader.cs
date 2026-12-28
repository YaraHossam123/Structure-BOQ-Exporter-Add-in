using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOQExporter
{
    /// <summary>
    /// Holds basic information about a project for BOQ export.
    /// </summary>
    public class ProjectInfo
    {
        public string Name { get; set; }
        public string Owner { get; set; }
        public string Consultant { get; set; }
        public string Contractor { get; set; }
        public string Revision { get; set; }
        public DateTime Date { get; set; }
        public string LogoPath { get; set; }
        public string ExportPath { get; set; }
        public string MasterFormatPath { get; set; }

    }
}
