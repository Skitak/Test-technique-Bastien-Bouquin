namespace Test_technique_Bastien_Bouquin
{
    partial class MainView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainView));
            buttonNouveauContact = new DevExpress.XtraEditors.SimpleButton();
            colTitle = new DevExpress.XtraGrid.Columns.GridColumn();
            colTitle1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridSplitContainer1 = new DevExpress.XtraGrid.GridSplitContainer();
            mainGrid = new DevExpress.XtraGrid.GridControl();
            infoContactXPBindingSource = new DevExpress.Xpo.XPBindingSource(components);
            xpCollection2 = new DevExpress.Xpo.XPCollection(components);
            unitOfWork2 = new DevExpress.Xpo.UnitOfWork(components);
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            colInfo = new DevExpress.XtraGrid.Columns.GridColumn();
            colTypeInfo = new DevExpress.XtraGrid.Columns.GridColumn();
            colContact = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            buttonRafraichir = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridSplitContainer1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSplitContainer1.Panel1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSplitContainer1.Panel2).BeginInit();
            gridSplitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mainGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)infoContactXPBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)xpCollection2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitOfWork2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // buttonNouveauContact
            // 
            buttonNouveauContact.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("buttonNouveauContact.ImageOptions.SvgImage");
            buttonNouveauContact.Location = new Point(861, 448);
            buttonNouveauContact.Name = "buttonNouveauContact";
            buttonNouveauContact.Size = new Size(149, 34);
            buttonNouveauContact.TabIndex = 13;
            buttonNouveauContact.Text = "Nouveau Contact";
            buttonNouveauContact.Click += buttonNouveauContact_Click;
            // 
            // colTitle
            // 
            colTitle.FieldName = "Title";
            colTitle.Name = "colTitle";
            colTitle.OptionsColumn.ReadOnly = true;
            colTitle.Visible = true;
            colTitle.VisibleIndex = 0;
            // 
            // colTitle1
            // 
            colTitle1.FieldName = "Title";
            colTitle1.Name = "colTitle1";
            // 
            // gridSplitContainer1
            // 
            gridSplitContainer1.Grid = null;
            gridSplitContainer1.Location = new Point(320, 156);
            gridSplitContainer1.Name = "gridSplitContainer1";
            gridSplitContainer1.Size = new Size(400, 200);
            gridSplitContainer1.TabIndex = 14;
            // 
            // mainGrid
            // 
            mainGrid.DataSource = infoContactXPBindingSource;
            mainGrid.Location = new Point(12, 12);
            mainGrid.MainView = gridView1;
            mainGrid.Name = "mainGrid";
            mainGrid.ShowOnlyPredefinedDetails = true;
            mainGrid.Size = new Size(998, 430);
            mainGrid.TabIndex = 14;
            mainGrid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // infoContactXPBindingSource
            // 
            infoContactXPBindingSource.DataSource = xpCollection2;
            // 
            // xpCollection2
            // 
            xpCollection2.DisplayableProperties = "TypeInfo;Info;Contact;Contact.Societe";
            xpCollection2.ObjectType = typeof(InfoContact);
            xpCollection2.Session = unitOfWork2;
            xpCollection2.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] { new DevExpress.Xpo.SortProperty("[Contact]", DevExpress.Xpo.DB.SortingDirection.Descending), new DevExpress.Xpo.SortProperty("[Contact.Societe]", DevExpress.Xpo.DB.SortingDirection.Ascending) });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colInfo, colTypeInfo, colContact, gridColumn1 });
            gridView1.GridControl = mainGrid;
            gridView1.GroupCount = 2;
            gridView1.GroupFormat = "[#image]{1} {2}";
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.AutoExpandAllGroups = true;
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsCustomization.AllowGroup = false;
            gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] { new DevExpress.XtraGrid.Columns.GridColumnSortInfo(gridColumn1, DevExpress.Data.ColumnSortOrder.Ascending), new DevExpress.XtraGrid.Columns.GridColumnSortInfo(colContact, DevExpress.Data.ColumnSortOrder.Ascending), new DevExpress.XtraGrid.Columns.GridColumnSortInfo(colInfo, DevExpress.Data.ColumnSortOrder.Ascending) });
            // 
            // colInfo
            // 
            colInfo.FieldName = "Info";
            colInfo.Name = "colInfo";
            colInfo.Visible = true;
            colInfo.VisibleIndex = 1;
            // 
            // colTypeInfo
            // 
            colTypeInfo.FieldName = "TypeInfo";
            colTypeInfo.Name = "colTypeInfo";
            colTypeInfo.Visible = true;
            colTypeInfo.VisibleIndex = 0;
            // 
            // colContact
            // 
            colContact.FieldName = "Contact";
            colContact.FilterMode = DevExpress.XtraGrid.ColumnFilterMode.DisplayText;
            colContact.Name = "colContact";
            colContact.Visible = true;
            colContact.VisibleIndex = 2;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "Société";
            gridColumn1.FieldName = "Contact.Societe";
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 2;
            // 
            // buttonRafraichir
            // 
            buttonRafraichir.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("buttonRafraichir.ImageOptions.SvgImage");
            buttonRafraichir.Location = new Point(694, 448);
            buttonRafraichir.Name = "buttonRafraichir";
            buttonRafraichir.Size = new Size(149, 34);
            buttonRafraichir.TabIndex = 15;
            buttonRafraichir.Text = "Rafraîchir";
            buttonRafraichir.Click += buttonRafraichir_Click;
            // 
            // MainView
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 495);
            Controls.Add(buttonRafraichir);
            Controls.Add(mainGrid);
            Controls.Add(buttonNouveauContact);
            Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "MainView";
            Text = "Liste";
            ((System.ComponentModel.ISupportInitialize)gridSplitContainer1.Panel1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSplitContainer1.Panel2).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSplitContainer1).EndInit();
            gridSplitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)infoContactXPBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)xpCollection2).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitOfWork2).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton buttonNouveauContact;
        private DevExpress.XtraGrid.Columns.GridColumn colTitle;
        private DevExpress.XtraGrid.Columns.GridColumn colTitle1;
        private DevExpress.XtraGrid.GridSplitContainer gridSplitContainer1;
        private DevExpress.XtraGrid.GridControl mainGrid;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.Xpo.XPBindingSource infoContactXPBindingSource;
        private DevExpress.Xpo.XPCollection xpCollection2;
        private DevExpress.Xpo.UnitOfWork unitOfWork2;
        private DevExpress.XtraGrid.Columns.GridColumn colInfo;
        private DevExpress.XtraGrid.Columns.GridColumn colTypeInfo;
        private DevExpress.XtraGrid.Columns.GridColumn colContact;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.SimpleButton buttonRafraichir;
    }
}

