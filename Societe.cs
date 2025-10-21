using DevExpress.Xpo;
using System;
using System.ComponentModel.DataAnnotations;

namespace Test_technique_Bastien_Bouquin
{
    public class Societe : XPObject
    {
        public Societe() : base() { }
        public Societe(Session session) : base(session) { }

        [RegularExpression(@"^([0-9a-zA-Z.éèêàÉÈÊÀ'\s-]{3,})$", ErrorMessage = "Veuillez entrer au moins 3 caractères.")]
        public string Nom { get => fNom; set => SetPropertyValue(nameof(Nom), ref fNom, value); }
        string fNom;

        [RegularExpression(@"^([0-9a-zA-Z.éèêàÉÈÊÀ'\s-]{3,})$", ErrorMessage = "Veuillez entrer au moins 3 caractères.")]
        public string Adresse { get => fAdresse; set => SetPropertyValue(nameof(Adresse), ref fAdresse, value); }
        string fAdresse;

        public string Adresse2 { get => fAdresse2; set => SetPropertyValue(nameof(Adresse2), ref fAdresse2, value); }
        string fAdresse2;
        
        [RegularExpression("^([0-9]{5})$", ErrorMessage = "Code postal non valide.")]
        public string CodePostal { get => fCodePostal; set => SetPropertyValue(nameof(CodePostal), ref fCodePostal, value); }
        string fCodePostal;

        [RegularExpression(@"^([0-9a-zA-ZéèêàÉÈÊÀ.'\s-]{3,})$", ErrorMessage = "Veuillez entrer au moins 3 caractères.")]
        public string Ville { get => fVille; set => SetPropertyValue(nameof(Ville), ref fVille, value); }
        string fVille;

        [RegularExpression("^([0-9]{10})$", ErrorMessage = "Numéro non valide.")]
        public string Standard { get => fStandard; set => SetPropertyValue(nameof(Standard), ref fStandard, value); }
        string fStandard;

        [DevExpress.Xpo.Association, Aggregated]
        public XPCollection<Contact> Contacts
        {
            get { return GetCollection<Contact>(nameof(Contacts)); }
        }
        public override string ToString()
        {
            return $"{Nom}: {Standard}";
        }

        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place here your initialization code.
        }
    }

}