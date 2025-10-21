using DevExpress.Xpo;
using System;
using System.ComponentModel.DataAnnotations;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Test_technique_Bastien_Bouquin
{
    public class Contact : XPObject
    {
        public Contact() : base() { }
        public Contact(Session session) : base(session) { }

        [RegularExpression("^(👦Mr|👧Mme|autre)$", ErrorMessage = "Veuillez choisir dans la liste proposée.")]
        public string Civilite { get => fCivilite; set => SetPropertyValue(nameof(Civilite), ref fCivilite, value); }
        string fCivilite;

        [RegularExpression(@"^([a-zA-Z.'éèêàÉÈÊÀ\s-]{2,})$", ErrorMessage = "Veuillez entrer au moins 2 caractères.")]
        public string Nom { get => fNom; set => SetPropertyValue(nameof(Nom), ref fNom, value); }
        string fNom;

        [RegularExpression(@"^([a-zA-Z.'éèêàÉÈÊÀ\s-]{2,})$", ErrorMessage = "Veuillez entrer au moins 2 caractères.")]
        public string Prenom { get => fPrenom; set => SetPropertyValue(nameof(Prenom), ref fPrenom, value); }
        string fPrenom;

        [RegularExpression(@"^([a-zA-Z.'éèêàÉÈÊÀ\s-]{3,})$", ErrorMessage = "Veuillez entrer au moins 3 caractères.")]
        public string Fonction { get => fFonction; set => SetPropertyValue(nameof(Fonction), ref fFonction, value); }
        string fFonction;

        [DevExpress.Xpo.Association]
        public Societe Societe
        {
            get { return fSociete; }
            set { SetPropertyValue(nameof(Societe), ref fSociete, value); }
        }
        Societe fSociete;

        [DevExpress.Xpo.Association, Aggregated]
        public XPCollection<InfoContact> InfoContacts
        {
            get { return GetCollection<InfoContact>(nameof(InfoContacts)); }
        }
        public override string ToString()
        {
            return $"{Nom} {Prenom}: {Fonction}";
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
        }
    }

}