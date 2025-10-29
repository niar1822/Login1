using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Runtime.InteropServices;
using System.Runtime.ConstrainedExecution;

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

using System.IO;
using System.Security.Principal;

namespace PSC08
{
    public partial class frmRPT000: Form
    {
        string _rutaDelReporte;
        string _tituloReporte;

        public frmRPT000(string rutaDelReporte, string tituloReporte)
        {
            InitializeComponent();
            _rutaDelReporte = rutaDelReporte;
            _tituloReporte = tituloReporte;
        }


        private void frmRPT000_Load(object sender, EventArgs e)
        {
            this.Text = _tituloReporte;
            this.KeyPreview = true;

            ReportDocument CrReport = new ReportDocument();
            CrReport.Load(_rutaDelReporte);

            crview.ReportSource = CrReport;
            crview.ToolPanelView = 0;
            crview.ShowLogo = false;
            crview.Visible = true;
            crview.Refresh();
        }

        private void frmRPT000_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
