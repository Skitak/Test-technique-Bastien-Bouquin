namespace Test_technique_Bastien_Bouquin
{
    partial class SocieteForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SocieteForm));
            labelNom = new DevExpress.XtraEditors.LabelControl();
            labelAdresse = new DevExpress.XtraEditors.LabelControl();
            labelCodePostal = new DevExpress.XtraEditors.LabelControl();
            textNom = new DevExpress.XtraEditors.TextEdit();
            textAdresse = new DevExpress.XtraEditors.TextEdit();
            textCodePostal = new DevExpress.XtraEditors.TextEdit();
            textVille = new DevExpress.XtraEditors.TextEdit();
            textAdresse2 = new DevExpress.XtraEditors.TextEdit();
            textStandard = new DevExpress.XtraEditors.TextEdit();
            labelVille = new DevExpress.XtraEditors.LabelControl();
            labelAdresse2 = new DevExpress.XtraEditors.LabelControl();
            labelStandard = new DevExpress.XtraEditors.LabelControl();
            buttonValider = new DevExpress.XtraEditors.SimpleButton();
            buttonAnnuler = new DevExpress.XtraEditors.SimpleButton();
            stackPanel1 = new DevExpress.Utils.Layout.StackPanel();
            groupControl1 = new DevExpress.XtraEditors.GroupControl();
            gridContact = new DevExpress.XtraGrid.GridControl();
            BindingSourceContact = new DevExpress.Xpo.XPBindingSource(components);
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            colCivilite = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemComboBox1 = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            colNom = new DevExpress.XtraGrid.Columns.GridColumn();
            colPrenom = new DevExpress.XtraGrid.Columns.GridColumn();
            colFonction = new DevExpress.XtraGrid.Columns.GridColumn();
            groupControl2 = new DevExpress.XtraEditors.GroupControl();
            gridContactInfo = new DevExpress.XtraGrid.GridControl();
            BindingSourceContactInfo = new DevExpress.Xpo.XPBindingSource(components);
            gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTypeInfo = new DevExpress.XtraGrid.Columns.GridColumn();
            colInfo = new DevExpress.XtraGrid.Columns.GridColumn();
            behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(components);
            ((System.ComponentModel.ISupportInitialize)textNom.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textAdresse.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textCodePostal.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textVille.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textAdresse2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textStandard.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)stackPanel1).BeginInit();
            stackPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)groupControl1).BeginInit();
            groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridContact).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BindingSourceContact).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupControl2).BeginInit();
            groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridContactInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BindingSourceContactInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)behaviorManager1).BeginInit();
            SuspendLayout();
            // 
            // labelNom
            // 
            labelNom.Location = new Point(76, 54);
            labelNom.Name = "labelNom";
            labelNom.Size = new Size(22, 13);
            labelNom.TabIndex = 0;
            labelNom.Text = "Nom";
            // 
            // labelAdresse
            // 
            labelAdresse.Location = new Point(76, 88);
            labelAdresse.Name = "labelAdresse";
            labelAdresse.Size = new Size(38, 13);
            labelAdresse.TabIndex = 1;
            labelAdresse.Text = "Adresse";
            // 
            // labelCodePostal
            // 
            labelCodePostal.Location = new Point(76, 122);
            labelCodePostal.Name = "labelCodePostal";
            labelCodePostal.Size = new Size(57, 13);
            labelCodePostal.TabIndex = 2;
            labelCodePostal.Text = "Code Postal";
            // 
            // textNom
            // 
            textNom.Location = new Point(205, 51);
            textNom.Name = "textNom";
            textNom.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            textNom.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            textNom.Properties.MaskSettings.Set("mask", ".+");
            textNom.Properties.MaskSettings.Set("allowBlankInput", false);
            textNom.Properties.MaxLength = 100;
            textNom.Properties.NullText = "Nom Entreprise";
            textNom.Properties.ValidateOnEnterKey = true;
            textNom.Size = new Size(239, 28);
            textNom.TabIndex = 3;
            // 
            // textAdresse
            // 
            textAdresse.Location = new Point(205, 85);
            textAdresse.Name = "textAdresse";
            textAdresse.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            textAdresse.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            textAdresse.Properties.MaskSettings.Set("mask", ".+");
            textAdresse.Properties.MaskSettings.Set("allowBlankInput", false);
            textAdresse.Properties.NullText = "1 Nom de rue";
            textAdresse.Size = new Size(239, 28);
            textAdresse.TabIndex = 4;
            // 
            // textCodePostal
            // 
            textCodePostal.Location = new Point(205, 119);
            textCodePostal.Name = "textCodePostal";
            textCodePostal.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            textCodePostal.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            textCodePostal.Properties.MaskSettings.Set("mask", "\\d\\d\\d\\d\\d");
            textCodePostal.Properties.MaskSettings.Set("allowBlankInput", false);
            textCodePostal.Properties.NullText = "75016";
            textCodePostal.Size = new Size(239, 28);
            textCodePostal.TabIndex = 5;
            // 
            // textVille
            // 
            textVille.Location = new Point(697, 119);
            textVille.Name = "textVille";
            textVille.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            textVille.Properties.MaskSettings.Set("mask", ".+");
            textVille.Properties.MaskSettings.Set("allowBlankInput", false);
            textVille.Properties.NullText = "Paris";
            textVille.Size = new Size(239, 28);
            textVille.TabIndex = 11;
            // 
            // textAdresse2
            // 
            textAdresse2.Location = new Point(697, 85);
            textAdresse2.Name = "textAdresse2";
            textAdresse2.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            textAdresse2.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            textAdresse2.Properties.MaskSettings.Set("mask", ".+");
            textAdresse2.Properties.MaskSettings.Set("allowBlankInput", true);
            textAdresse2.Size = new Size(239, 28);
            textAdresse2.TabIndex = 10;
            // 
            // textStandard
            // 
            textStandard.Location = new Point(697, 51);
            textStandard.Name = "textStandard";
            textStandard.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            textStandard.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            textStandard.Properties.MaskSettings.Set("mask", "[0-9]{10}");
            textStandard.Properties.MaskSettings.Set("culture", "fr-FR");
            textStandard.Properties.MaskSettings.Set("allowBlankInput", false);
            textStandard.Properties.NullText = "0100110011";
            textStandard.Properties.UseMaskAsDisplayFormat = true;
            textStandard.Size = new Size(239, 28);
            textStandard.TabIndex = 9;
            // 
            // labelVille
            // 
            labelVille.Location = new Point(568, 122);
            labelVille.Name = "labelVille";
            labelVille.Size = new Size(19, 13);
            labelVille.TabIndex = 8;
            labelVille.Text = "Ville";
            // 
            // labelAdresse2
            // 
            labelAdresse2.Location = new Point(568, 88);
            labelAdresse2.Name = "labelAdresse2";
            labelAdresse2.Size = new Size(47, 13);
            labelAdresse2.TabIndex = 7;
            labelAdresse2.Text = "Adresse 2";
            // 
            // labelStandard
            // 
            labelStandard.Location = new Point(568, 54);
            labelStandard.Name = "labelStandard";
            labelStandard.Size = new Size(107, 13);
            labelStandard.TabIndex = 6;
            labelStandard.Text = "Standard téléphonique";
            // 
            // buttonValider
            // 
            buttonValider.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("buttonValider.ImageOptions.SvgImage");
            buttonValider.Location = new Point(643, 407);
            buttonValider.Name = "buttonValider";
            buttonValider.Size = new Size(149, 34);
            buttonValider.TabIndex = 12;
            buttonValider.Text = "Valider";
            buttonValider.Click += buttonValider_Click;
            // 
            // buttonAnnuler
            // 
            buttonAnnuler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("buttonAnnuler.ImageOptions.SvgImage");
            buttonAnnuler.Location = new Point(802, 407);
            buttonAnnuler.Name = "buttonAnnuler";
            buttonAnnuler.Size = new Size(149, 34);
            buttonAnnuler.TabIndex = 13;
            buttonAnnuler.Text = "Annuler";
            buttonAnnuler.Click += buttonAnnuler_Click;
            // 
            // stackPanel1
            // 
            stackPanel1.AutoSize = true;
            stackPanel1.Controls.Add(groupControl1);
            stackPanel1.Controls.Add(groupControl2);
            stackPanel1.ImeMode = ImeMode.Off;
            stackPanel1.Location = new Point(35, 166);
            stackPanel1.Name = "stackPanel1";
            stackPanel1.Size = new Size(932, 235);
            stackPanel1.TabIndex = 14;
            stackPanel1.UseSkinIndents = true;
            // 
            // groupControl1
            // 
            groupControl1.Controls.Add(gridContact);
            groupControl1.Location = new Point(17, 4);
            groupControl1.Name = "groupControl1";
            groupControl1.Size = new Size(508, 226);
            groupControl1.TabIndex = 15;
            groupControl1.Text = "Contact";
            // 
            // gridContact
            // 
            gridContact.DataSource = BindingSourceContact;
            gridContact.Dock = DockStyle.Fill;
            gridContact.Location = new Point(2, 29);
            gridContact.MainView = gridView1;
            gridContact.Name = "gridContact";
            gridContact.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemComboBox1 });
            gridContact.Size = new Size(504, 195);
            gridContact.TabIndex = 0;
            gridContact.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // BindingSourceContact
            // 
            BindingSourceContact.ObjectType = typeof(Contact);
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colCivilite, colNom, colPrenom, colFonction });
            gridView1.GridControl = gridContact;
            gridView1.Name = "gridView1";
            gridView1.OptionsCustomization.AllowGroup = false;
            gridView1.OptionsDetail.EnableMasterViewMode = false;
            gridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            // 
            // colCivilite
            // 
            colCivilite.Caption = "Civilité";
            colCivilite.ColumnEdit = repositoryItemComboBox1;
            colCivilite.FieldName = "Civilite";
            colCivilite.Name = "colCivilite";
            colCivilite.Visible = true;
            colCivilite.VisibleIndex = 0;
            // 
            // repositoryItemComboBox1
            // 
            repositoryItemComboBox1.AutoHeight = false;
            repositoryItemComboBox1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemComboBox1.Items.AddRange(new object[] { "👦Mr", "👧Mme", "autre" });
            repositoryItemComboBox1.Name = "repositoryItemComboBox1";
            // 
            // colNom
            // 
            colNom.FieldName = "Nom";
            colNom.Name = "colNom";
            colNom.Visible = true;
            colNom.VisibleIndex = 1;
            // 
            // colPrenom
            // 
            colPrenom.Caption = "Prénom";
            colPrenom.FieldName = "Prenom";
            colPrenom.Name = "colPrenom";
            colPrenom.Visible = true;
            colPrenom.VisibleIndex = 2;
            // 
            // colFonction
            // 
            colFonction.FieldName = "Fonction";
            colFonction.Name = "colFonction";
            colFonction.Visible = true;
            colFonction.VisibleIndex = 3;
            // 
            // groupControl2
            // 
            groupControl2.Controls.Add(gridContactInfo);
            groupControl2.Location = new Point(531, 4);
            groupControl2.Name = "groupControl2";
            groupControl2.Size = new Size(385, 226);
            groupControl2.TabIndex = 16;
            groupControl2.Text = "Info Contact";
            // 
            // gridContactInfo
            // 
            gridContactInfo.DataSource = BindingSourceContactInfo;
            gridContactInfo.Dock = DockStyle.Fill;
            gridContactInfo.Location = new Point(2, 29);
            gridContactInfo.MainView = gridView2;
            gridContactInfo.Name = "gridContactInfo";
            gridContactInfo.Size = new Size(381, 195);
            gridContactInfo.TabIndex = 1;
            gridContactInfo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView2 });
            // 
            // BindingSourceContactInfo
            // 
            BindingSourceContactInfo.DisplayableProperties = "This;Oid;TypeInfo;Info;Contact!Key;Contact";
            BindingSourceContactInfo.ObjectType = typeof(InfoContact);
            // 
            // gridView2
            // 
            gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTypeInfo, colInfo });
            gridView2.GridControl = gridContactInfo;
            gridView2.Name = "gridView2";
            gridView2.OptionsCustomization.AllowGroup = false;
            gridView2.OptionsDetail.EnableMasterViewMode = false;
            gridView2.OptionsMenu.EnableFooterMenu = false;
            gridView2.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            gridView2.OptionsView.ShowDetailButtons = false;
            gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // colTypeInfo
            // 
            colTypeInfo.FieldName = "TypeInfo";
            colTypeInfo.Name = "colTypeInfo";
            colTypeInfo.Visible = true;
            colTypeInfo.VisibleIndex = 0;
            // 
            // colInfo
            // 
            colInfo.FieldName = "Info";
            colInfo.Name = "colInfo";
            colInfo.Visible = true;
            colInfo.VisibleIndex = 1;
            // 
            // SocieteForm
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1012, 474);
            Controls.Add(stackPanel1);
            Controls.Add(buttonAnnuler);
            Controls.Add(buttonValider);
            Controls.Add(textVille);
            Controls.Add(textAdresse2);
            Controls.Add(textStandard);
            Controls.Add(labelVille);
            Controls.Add(labelAdresse2);
            Controls.Add(labelStandard);
            Controls.Add(textCodePostal);
            Controls.Add(textAdresse);
            Controls.Add(textNom);
            Controls.Add(labelCodePostal);
            Controls.Add(labelAdresse);
            Controls.Add(labelNom);
            Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "SocieteForm";
            Text = "f";
            Load += SocieteForm_Load;
            ((System.ComponentModel.ISupportInitialize)textNom.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textAdresse.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textCodePostal.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textVille.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textAdresse2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textStandard.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)stackPanel1).EndInit();
            stackPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)groupControl1).EndInit();
            groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridContact).EndInit();
            ((System.ComponentModel.ISupportInitialize)BindingSourceContact).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)groupControl2).EndInit();
            groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridContactInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)BindingSourceContactInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)behaviorManager1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelNom;
        private DevExpress.XtraEditors.LabelControl labelAdresse;
        private DevExpress.XtraEditors.LabelControl labelCodePostal;
        private DevExpress.XtraEditors.TextEdit textNom;
        private DevExpress.XtraEditors.TextEdit textAdresse;
        private DevExpress.XtraEditors.TextEdit textCodePostal;
        private DevExpress.XtraEditors.TextEdit textVille;
        private DevExpress.XtraEditors.TextEdit textAdresse2;
        private DevExpress.XtraEditors.TextEdit textStandard;
        private DevExpress.XtraEditors.LabelControl labelVille;
        private DevExpress.XtraEditors.LabelControl labelAdresse2;
        private DevExpress.XtraEditors.LabelControl labelStandard;
        private DevExpress.XtraEditors.SimpleButton buttonValider;
        private DevExpress.XtraEditors.SimpleButton buttonAnnuler;
        private DevExpress.Utils.Layout.StackPanel stackPanel1;
        private DevExpress.XtraGrid.GridControl gridContact;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.Xpo.XPBindingSource BindingSourceContact;
        private DevExpress.XtraGrid.Columns.GridColumn colCivilite;
        private DevExpress.XtraGrid.Columns.GridColumn colNom;
        private DevExpress.XtraGrid.Columns.GridColumn colPrenom;
        private DevExpress.XtraGrid.Columns.GridColumn colFonction;
        private DevExpress.XtraGrid.GridControl gridContactInfo;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.Xpo.XPBindingSource BindingSourceContactInfo;
        private DevExpress.XtraGrid.Columns.GridColumn colTypeInfo;
        private DevExpress.XtraGrid.Columns.GridColumn colInfo;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboBox1;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.GroupControl groupControl2;
    }
}