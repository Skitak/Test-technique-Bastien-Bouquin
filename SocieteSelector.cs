using DevExpress.Xpo;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_technique_Bastien_Bouquin
{
    public partial class SocieteSelector : DevExpress.XtraEditors.XtraForm
    {
        public SocieteSelector()
        {
            InitializeComponent();
        }

        private void buttonAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonValider_Click(object sender, EventArgs e)
        {
            UnitOfWork uow = new();
            Societe societe = uow.Query<Societe>().FirstOrDefault(s => s.Nom == societeDropdown.Text, defaultValue: null);
            if (societe == null)
                societe = new(uow) { Nom = societeDropdown.Text };
            SocieteForm societeForm = new(societe, uow);
            societeForm.Show();
            this.Close();
        }

        private void buttonCreer_Click(object sender, EventArgs e)
        {
            UnitOfWork uow = new();
            Societe societe = new(uow);
            SocieteForm societeForm = new(societe, uow);
            societeForm.Show();
            this.Close();
        }
    }
}