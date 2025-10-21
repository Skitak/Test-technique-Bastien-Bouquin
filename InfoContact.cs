using DevExpress.Xpo;
using System;
using System.ComponentModel.DataAnnotations;

namespace Test_technique_Bastien_Bouquin
{
    public class InfoContact : XPObject
    {
        public InfoContact() : base() { }
        public InfoContact(Session session) : base(session) { }

        [RegularExpression(@"^([0-9a-zA-ZéèêàÉÈÊÀ@.'\s-]{2,})$", ErrorMessage = "Veuillez entrer au moins 2 caractères.")]
        public string TypeInfo { get => fTypeInfo; set => SetPropertyValue(nameof(TypeInfo), ref fTypeInfo, value); }
        string fTypeInfo;

        [RegularExpression(@"^([0-9a-zA-ZéèêàÉÈÊÀ@.'\s-]+)$", ErrorMessage = "Veuillez entrer au moins 1 caractère.")]
        public string Info { get => fInfo; set => SetPropertyValue(nameof(Info), ref fInfo, value); }
        string fInfo;

        [DevExpress.Xpo.Association]
        public Contact Contact
        {
            get { return fContact; }
            set { SetPropertyValue(nameof(Contact), ref fContact, value); }
        }
        Contact fContact;
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place here your initialization code.
        }
    }

}