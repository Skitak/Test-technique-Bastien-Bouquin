namespace Test_technique_Bastien_Bouquin
{
    partial class SocieteSelector
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SocieteSelector));
            societeDropdown = new DevExpress.XtraEditors.LookUpEdit();
            xpCollection2 = new DevExpress.Xpo.XPCollection(components);
            unitOfWork2 = new DevExpress.Xpo.UnitOfWork(components);
            xpCollection1 = new DevExpress.Xpo.XPCollection(components);
            unitOfWork1 = new DevExpress.Xpo.UnitOfWork(components);
            buttonCreer = new DevExpress.XtraEditors.SimpleButton();
            buttonValider = new DevExpress.XtraEditors.SimpleButton();
            buttonAnnuler = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)societeDropdown.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)xpCollection2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitOfWork2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)xpCollection1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitOfWork1).BeginInit();
            SuspendLayout();
            // 
            // societeDropdown
            // 
            societeDropdown.Location = new Point(12, 12);
            societeDropdown.Name = "societeDropdown";
            societeDropdown.Properties.AcceptEditorTextAsNewValue = DevExpress.Utils.DefaultBoolean.True;
            societeDropdown.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            societeDropdown.Properties.CascadingMember = "Nom";
            societeDropdown.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nom", "Nom", 5, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default) });
            societeDropdown.Properties.DataSource = xpCollection2;
            societeDropdown.Properties.DisplayMember = "Nom";
            societeDropdown.Properties.DropDownRows = 5;
            societeDropdown.Properties.EditValueType = DevExpress.XtraEditors.Repository.LookUpEditValueType.Value;
            societeDropdown.Properties.KeyMember = "Nom";
            societeDropdown.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.StartsWith;
            societeDropdown.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoSuggest;
            societeDropdown.Properties.ShowFooter = false;
            societeDropdown.Properties.ShowHeader = false;
            societeDropdown.Properties.ValueMember = "Nom";
            societeDropdown.Size = new Size(289, 28);
            societeDropdown.TabIndex = 1;
            // 
            // xpCollection2
            // 
            xpCollection2.DisplayableProperties = "Nom;Adresse;Adresse2;CodePostal;Ville;Standard";
            xpCollection2.ObjectType = typeof(Societe);
            xpCollection2.Session = unitOfWork2;
            xpCollection2.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] { new DevExpress.Xpo.SortProperty("[Nom]", DevExpress.Xpo.DB.SortingDirection.Ascending) });
            // 
            // xpCollection1
            // 
            xpCollection1.DisplayableProperties = "Nom;Adresse;Adresse2;CodePostal;Ville;Standard";
            xpCollection1.ObjectType = typeof(Societe);
            xpCollection1.Session = unitOfWork1;
            xpCollection1.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] { new DevExpress.Xpo.SortProperty("[Nom]", DevExpress.Xpo.DB.SortingDirection.Ascending) });
            // 
            // buttonCreer
            // 
            buttonCreer.ImageOptions.Image = (Image)resources.GetObject("buttonCreer.ImageOptions.Image");
            buttonCreer.Location = new Point(307, 11);
            buttonCreer.Name = "buttonCreer";
            buttonCreer.Size = new Size(28, 30);
            buttonCreer.TabIndex = 2;
            buttonCreer.Click += buttonCreer_Click;
            // 
            // buttonValider
            // 
            buttonValider.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("buttonValider.ImageOptions.SvgImage");
            buttonValider.Location = new Point(12, 46);
            buttonValider.Name = "buttonValider";
            buttonValider.Size = new Size(156, 38);
            buttonValider.TabIndex = 3;
            buttonValider.Text = "Valider";
            buttonValider.Click += buttonValider_Click;
            // 
            // buttonAnnuler
            // 
            buttonAnnuler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("buttonAnnuler.ImageOptions.SvgImage");
            buttonAnnuler.Location = new Point(179, 46);
            buttonAnnuler.Name = "buttonAnnuler";
            buttonAnnuler.Size = new Size(156, 38);
            buttonAnnuler.TabIndex = 4;
            buttonAnnuler.Text = "Annuler";
            buttonAnnuler.Click += buttonAnnuler_Click;
            // 
            // SocieteSelector
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(346, 89);
            Controls.Add(buttonAnnuler);
            Controls.Add(buttonValider);
            Controls.Add(buttonCreer);
            Controls.Add(societeDropdown);
            Name = "SocieteSelector";
            SizeGripStyle = SizeGripStyle.Show;
            Text = "SocieteSelector";
            ((System.ComponentModel.ISupportInitialize)societeDropdown.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)xpCollection2).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitOfWork2).EndInit();
            ((System.ComponentModel.ISupportInitialize)xpCollection1).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitOfWork1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit societeDropdown;
        private DevExpress.Xpo.XPCollection xpCollection1;
        private DevExpress.Xpo.UnitOfWork unitOfWork1;
        private DevExpress.Xpo.XPCollection xpCollection2;
        private DevExpress.Xpo.UnitOfWork unitOfWork2;
        private DevExpress.XtraEditors.SimpleButton buttonCreer;
        private DevExpress.XtraEditors.SimpleButton buttonValider;
        private DevExpress.XtraEditors.SimpleButton buttonAnnuler;
    }
}