using DevExpress.Spreadsheet;
using DevExpress.Xpo;
using DevExpress.XtraSpreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Test_technique_Bastien_Bouquin
{
    public partial class MainView : DevExpress.XtraEditors.XtraForm
    {
        public MainView()
        {
            InitializeComponent();
        }

        private void buttonNouveauContact_Click(object sender, EventArgs e)
        {
            SocieteSelector societeSelector = new();
            societeSelector.Show();
        }

        private void buttonRafraichir_Click(object sender, EventArgs e)
        {
            (infoContactXPBindingSource.DataSource as XPCollection).Reload();
        }

    }
}
