
namespace ReacaoDeFundacao
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnImport = new Button();
            lstImportedNodes = new ListBox();
            txtNewStructureName = new TextBox();
            btnCreateStructure = new Button();
            cmbStructures = new ComboBox();
            groupBox1 = new GroupBox();
            btnRemoveNode = new Button();
            treeStructures = new TreeView();
            btnAssign = new Button();
            rbQuadXY = new RadioButton();
            rbQuadY = new RadioButton();
            rbQuadX = new RadioButton();
            rbQuadP = new RadioButton();
            lblEstruturaAtual = new Label();
            btnSaveProject = new Button();
            btnLoadProject = new Button();
            btnRenameStructure = new Button();
            btnDeleteStructure = new Button();
            label1 = new Label();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            txtDistanciaX = new TextBox();
            txtDistanciaY = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnConfirmarDistancia = new Button();
            btnCalcularEstrutura = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnImport
            // 
            btnImport.Font = new Font("Segoe UI", 11.25F);
            btnImport.Location = new Point(459, 191);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(124, 43);
            btnImport.TabIndex = 0;
            btnImport.Text = "Importar XML";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // lstImportedNodes
            // 
            lstImportedNodes.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstImportedNodes.FormattingEnabled = true;
            lstImportedNodes.ItemHeight = 21;
            lstImportedNodes.Location = new Point(12, 52);
            lstImportedNodes.Name = "lstImportedNodes";
            lstImportedNodes.Size = new Size(441, 256);
            lstImportedNodes.TabIndex = 1;
            // 
            // txtNewStructureName
            // 
            txtNewStructureName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNewStructureName.Location = new Point(36, 49);
            txtNewStructureName.Name = "txtNewStructureName";
            txtNewStructureName.Size = new Size(442, 29);
            txtNewStructureName.TabIndex = 0;
            // 
            // btnCreateStructure
            // 
            btnCreateStructure.Location = new Point(36, 175);
            btnCreateStructure.Name = "btnCreateStructure";
            btnCreateStructure.Size = new Size(116, 38);
            btnCreateStructure.TabIndex = 3;
            btnCreateStructure.Text = "Criar Estrutura";
            btnCreateStructure.UseVisualStyleBackColor = true;
            btnCreateStructure.Click += btnCreateStructure_Click;
            // 
            // cmbStructures
            // 
            cmbStructures.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStructures.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbStructures.FormattingEnabled = true;
            cmbStructures.Location = new Point(36, 113);
            cmbStructures.Name = "cmbStructures";
            cmbStructures.Size = new Size(442, 29);
            cmbStructures.TabIndex = 4;
            cmbStructures.SelectedIndexChanged += cmbStructures_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRemoveNode);
            groupBox1.Controls.Add(treeStructures);
            groupBox1.Controls.Add(btnAssign);
            groupBox1.Controls.Add(rbQuadXY);
            groupBox1.Controls.Add(rbQuadY);
            groupBox1.Controls.Add(rbQuadX);
            groupBox1.Controls.Add(rbQuadP);
            groupBox1.Font = new Font("Segoe UI", 11.25F);
            groupBox1.Location = new Point(12, 333);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(613, 344);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selecione o Quadrante de Destino";
            // 
            // btnRemoveNode
            // 
            btnRemoveNode.Location = new Point(9, 259);
            btnRemoveNode.Name = "btnRemoveNode";
            btnRemoveNode.Size = new Size(133, 71);
            btnRemoveNode.TabIndex = 8;
            btnRemoveNode.Text = "Remover";
            btnRemoveNode.UseVisualStyleBackColor = true;
            btnRemoveNode.Click += btnRemoveNode_Click;
            // 
            // treeStructures
            // 
            treeStructures.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            treeStructures.Location = new Point(180, 26);
            treeStructures.Name = "treeStructures";
            treeStructures.Size = new Size(427, 304);
            treeStructures.TabIndex = 6;
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(9, 174);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(133, 69);
            btnAssign.TabIndex = 4;
            btnAssign.Text = "Atribuir Nós Selecionados";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // rbQuadXY
            // 
            rbQuadXY.AutoSize = true;
            rbQuadXY.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            rbQuadXY.Location = new Point(6, 97);
            rbQuadXY.Name = "rbQuadXY";
            rbQuadXY.Size = new Size(154, 24);
            rbQuadXY.TabIndex = 3;
            rbQuadXY.TabStop = true;
            rbQuadXY.Text = "XY - Quadrante XY";
            rbQuadXY.UseVisualStyleBackColor = true;
            // 
            // rbQuadY
            // 
            rbQuadY.AutoSize = true;
            rbQuadY.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            rbQuadY.Location = new Point(6, 127);
            rbQuadY.Name = "rbQuadY";
            rbQuadY.Size = new Size(136, 24);
            rbQuadY.TabIndex = 2;
            rbQuadY.TabStop = true;
            rbQuadY.Text = "Y - Quadrante Y";
            rbQuadY.UseVisualStyleBackColor = true;
            // 
            // rbQuadX
            // 
            rbQuadX.AutoSize = true;
            rbQuadX.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            rbQuadX.Location = new Point(6, 67);
            rbQuadX.Name = "rbQuadX";
            rbQuadX.Size = new Size(136, 24);
            rbQuadX.TabIndex = 1;
            rbQuadX.TabStop = true;
            rbQuadX.Text = "X - Quadrante X";
            rbQuadX.UseVisualStyleBackColor = true;
            // 
            // rbQuadP
            // 
            rbQuadP.AutoSize = true;
            rbQuadP.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            rbQuadP.Location = new Point(6, 37);
            rbQuadP.Name = "rbQuadP";
            rbQuadP.Size = new Size(136, 24);
            rbQuadP.TabIndex = 0;
            rbQuadP.TabStop = true;
            rbQuadP.Text = "P - Quadrante P";
            rbQuadP.UseVisualStyleBackColor = true;
            // 
            // lblEstruturaAtual
            // 
            lblEstruturaAtual.AutoSize = true;
            lblEstruturaAtual.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstruturaAtual.Location = new Point(36, 253);
            lblEstruturaAtual.Name = "lblEstruturaAtual";
            lblEstruturaAtual.Size = new Size(146, 25);
            lblEstruturaAtual.TabIndex = 19;
            lblEstruturaAtual.Text = "Estrutura Atual:";
            // 
            // btnSaveProject
            // 
            btnSaveProject.Font = new Font("Segoe UI", 11.25F);
            btnSaveProject.Location = new Point(459, 52);
            btnSaveProject.Name = "btnSaveProject";
            btnSaveProject.Size = new Size(124, 43);
            btnSaveProject.TabIndex = 6;
            btnSaveProject.Text = "Salvar Projeto";
            btnSaveProject.UseVisualStyleBackColor = true;
            btnSaveProject.Click += btnSaveProject_Click;
            // 
            // btnLoadProject
            // 
            btnLoadProject.Font = new Font("Segoe UI", 11.25F);
            btnLoadProject.Location = new Point(459, 120);
            btnLoadProject.Name = "btnLoadProject";
            btnLoadProject.Size = new Size(124, 43);
            btnLoadProject.TabIndex = 7;
            btnLoadProject.Text = "Abrir Projeto";
            btnLoadProject.UseVisualStyleBackColor = true;
            btnLoadProject.Click += btnLoadProject_Click;
            // 
            // btnRenameStructure
            // 
            btnRenameStructure.Location = new Point(204, 175);
            btnRenameStructure.Name = "btnRenameStructure";
            btnRenameStructure.Size = new Size(116, 38);
            btnRenameStructure.TabIndex = 8;
            btnRenameStructure.Text = "Renomear";
            btnRenameStructure.UseVisualStyleBackColor = true;
            btnRenameStructure.Click += btnRenameStructure_Click;
            // 
            // btnDeleteStructure
            // 
            btnDeleteStructure.Location = new Point(332, 175);
            btnDeleteStructure.Name = "btnDeleteStructure";
            btnDeleteStructure.Size = new Size(146, 38);
            btnDeleteStructure.TabIndex = 9;
            btnDeleteStructure.Text = "Excluir Estrutura";
            btnDeleteStructure.UseVisualStyleBackColor = true;
            btnDeleteStructure.Click += btnDeleteStructure_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(313, 20);
            label1.TabIndex = 10;
            label1.Text = "Aperte \"Importar XML\" para importar os nós";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblEstruturaAtual);
            groupBox2.Controls.Add(txtNewStructureName);
            groupBox2.Controls.Add(cmbStructures);
            groupBox2.Controls.Add(btnDeleteStructure);
            groupBox2.Controls.Add(btnCreateStructure);
            groupBox2.Controls.Add(btnRenameStructure);
            groupBox2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(666, 21);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(513, 307);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Estruturas";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.Control;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(666, 343);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(304, 304);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // txtDistanciaX
            // 
            txtDistanciaX.Font = new Font("Segoe UI", 11.25F);
            txtDistanciaX.Location = new Point(1006, 468);
            txtDistanciaX.Name = "txtDistanciaX";
            txtDistanciaX.Size = new Size(101, 27);
            txtDistanciaX.TabIndex = 13;
            // 
            // txtDistanciaY
            // 
            txtDistanciaY.Font = new Font("Segoe UI", 11.25F);
            txtDistanciaY.Location = new Point(766, 651);
            txtDistanciaY.Name = "txtDistanciaY";
            txtDistanciaY.Size = new Size(101, 27);
            txtDistanciaY.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F);
            label2.Location = new Point(766, 681);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 15;
            label2.Text = "Abertura de Y";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F);
            label3.Location = new Point(1007, 498);
            label3.Name = "label3";
            label3.Size = new Size(101, 20);
            label3.TabIndex = 16;
            label3.Text = "Abertura de X";
            // 
            // btnConfirmarDistancia
            // 
            btnConfirmarDistancia.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConfirmarDistancia.Location = new Point(1007, 343);
            btnConfirmarDistancia.Name = "btnConfirmarDistancia";
            btnConfirmarDistancia.Size = new Size(169, 53);
            btnConfirmarDistancia.TabIndex = 17;
            btnConfirmarDistancia.Text = "Confirmar aberturas";
            btnConfirmarDistancia.UseVisualStyleBackColor = true;
            btnConfirmarDistancia.Click += btnConfirmarDistancia_Click;
            // 
            // btnCalcularEstrutura
            // 
            btnCalcularEstrutura.Font = new Font("Segoe UI", 11.25F);
            btnCalcularEstrutura.Location = new Point(1006, 592);
            btnCalcularEstrutura.Name = "btnCalcularEstrutura";
            btnCalcularEstrutura.Size = new Size(169, 53);
            btnCalcularEstrutura.TabIndex = 18;
            btnCalcularEstrutura.Text = "Calcular Estrutura";
            btnCalcularEstrutura.UseVisualStyleBackColor = true;
            btnCalcularEstrutura.Click += btnCalcularEstrutura_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1193, 708);
            Controls.Add(btnCalcularEstrutura);
            Controls.Add(btnConfirmarDistancia);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtDistanciaY);
            Controls.Add(txtDistanciaX);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Controls.Add(btnLoadProject);
            Controls.Add(btnSaveProject);
            Controls.Add(groupBox1);
            Controls.Add(lstImportedNodes);
            Controls.Add(btnImport);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reação de Fundação";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnImport;
        private ListBox lstImportedNodes;
        private TextBox txtNewStructureName;
        private Button btnCreateStructure;
        private ComboBox cmbStructures;
        private GroupBox groupBox1;
        private TreeView treeStructures;
        private Button btnAssign;
        private RadioButton rbQuadXY;
        private RadioButton rbQuadY;
        private RadioButton rbQuadX;
        private RadioButton rbQuadP;
        private Button btnSaveProject;
        private Button btnLoadProject;
        private Button btnRemoveNode;
        private Button btnRenameStructure;
        private Button btnDeleteStructure;
        private Label label1;
        private GroupBox groupBox2;
        private PictureBox pictureBox1;
        private TextBox txtDistanciaX;
        private TextBox txtDistanciaY;
        private Label label2;
        private Label label3;
        private Button btnConfirmarDistancia;
        private Button btnCalcularEstrutura;
        private Label lblEstruturaAtual;
    }
}
