using DevExpress.Xpo;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.Diagnostics;

namespace Test_technique_Bastien_Bouquin
{
    public partial class SocieteForm : DevExpress.XtraEditors.XtraForm
    {
        Societe societe;
        UnitOfWork uow;
        GridView gridViewContact;
        public SocieteForm(Societe societe, UnitOfWork uow)
        {
            InitializeComponent();
            textNom.Text = societe.Nom;
            textAdresse.Text = societe.Adresse;
            textAdresse2.Text = societe.Adresse2;
            textCodePostal.Text = societe.CodePostal;
            textVille.Text = societe.Ville;
            textStandard.Text = societe.Standard;
            this.uow = uow;
            this.societe = societe;

            // Setting data sources for contact and infoContact
            gridContact.DataSource = societe.Contacts;
            gridViewContact = gridContact.MainView as GridView;
            gridViewContact.FocusedRowChanged += (object _, FocusedRowChangedEventArgs _) => { DisplayContactInfo(); };

            if (!gridViewContact.IsEmpty)
            {
                gridViewContact.FocusedRowHandle = 0;
                DisplayContactInfo();
            }
        }

        void DisplayContactInfo()
        {
            Contact contact = (Contact)gridViewContact.GetFocusedRow();
            if (contact == null)
            {
                gridContactInfo.Hide();
            }
            else
            {
                gridContactInfo.Show();
                gridContactInfo.DataSource = contact.InfoContacts;
            }
        }

        private void buttonValider_Click(object sender, EventArgs e)
        {
            societe.Nom = textNom.Text;
            societe.Adresse = textAdresse.Text;
            societe.Adresse2 = textAdresse2.Text;
            societe.CodePostal = textCodePostal.Text;
            societe.Ville = textVille.Text;
            societe.Standard = textStandard.Text;
            uow.CommitChanges();
            MessageBox.Show("Les modifications ont été prises en compte.");
            uow.Dispose();
            this.Close();
        }


        private void buttonAnnuler_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Êtes vous sûr de vouloir fermer le formulaire ?","Fermer le formulaire", MessageBoxButtons.OKCancel);
            if (res == DialogResult.OK)
                this.Close();
        }

        private void SocieteForm_Load(object sender, EventArgs e)
        {
        }
    }
}