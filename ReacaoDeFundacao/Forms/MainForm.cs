using ReacaoDeFundacao.Models;
using OfficeOpenXml;
using ReacaoDeFundacao.Calculation;
using ReacaoDeFundacao.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace ReacaoDeFundacao
{
    public partial class MainForm : Form
    {
        private List<ReactionData> _importedData = new List<ReactionData>();
        private List<StructureGroup> _structures = new List<StructureGroup>();
        private readonly XmlParserService _parserService;

        public MainForm()
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            InitializeComponent();
            _parserService = new XmlParserService();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            
            lstImportedNodes.SelectionMode = SelectionMode.One;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _importedData = _parserService.ParseFile(ofd.FileName);
                        UpdateImportedList();
                        MessageBox.Show($"Importado com sucesso! {_importedData.Count} registros encontrados.", "Sucesso");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao ler arquivo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateImportedList()
        {
            lstImportedNodes.Items.Clear();

            var uniqueNodes = _importedData
                                .Select(d => d.JointLabel)
                                .Distinct()
                                .OrderBy(label => label)
                                .ToList();

            foreach (var nodeName in uniqueNodes)
            {
                lstImportedNodes.Items.Add(nodeName);
            }
        }

        private void btnCreateStructure_Click(object sender, EventArgs e)
        {
            string name = txtNewStructureName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Digite um nome para a estrutura.");
                return;
            }

            if (_structures.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Já existe uma estrutura chamada '{name}'. Por favor, escolha outro nome.", "Nome Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newStruct = new StructureGroup(name);
            _structures.Add(newStruct);

            UpdateStructureCombo();
            RefreshTree();

            txtNewStructureName.Clear();
        }

        private void UpdateStructureCombo()
        {
            var currentSelection = cmbStructures.SelectedItem as StructureGroup;

            cmbStructures.Items.Clear();
            cmbStructures.DisplayMember = "Name";

            foreach (var s in _structures)
            {
                cmbStructures.Items.Add(s);
            }

            if (currentSelection != null && _structures.Contains(currentSelection))
            {
                cmbStructures.SelectedItem = currentSelection;
            }
            else if (cmbStructures.Items.Count > 0)
            {
                cmbStructures.SelectedIndex = cmbStructures.Items.Count - 1;
            }
            else
            {
                cmbStructures.Text = "";
                cmbStructures.SelectedIndex = -1;
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (lstImportedNodes.SelectedItems.Count == 0) return;

            if (cmbStructures.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma estrutura de destino no combo box.");
                return;
            }

            var targetStructure = (StructureGroup)cmbStructures.SelectedItem;

            Quadrant selectedQuadrant = Quadrant.P;
            if (rbQuadX.Checked) selectedQuadrant = Quadrant.X;
            if (rbQuadY.Checked) selectedQuadrant = Quadrant.Y;
            if (rbQuadXY.Checked) selectedQuadrant = Quadrant.XY;
            
            bool isQuadrantOccupied = targetStructure.Nodes.Any(n => n.AssignedQuadrant == selectedQuadrant);

            if (isQuadrantOccupied)
            {
                MessageBox.Show(
                    $"O Quadrante '{selectedQuadrant}' desta estrutura JÁ POSSUI um nó atribuído.\n\n" +
                    "Cada quadrante só pode ter 1 nó.\n" +
                    "Remova o nó atual da árvore antes de adicionar um novo.",
                    "Quadrante Ocupado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return; 
            }           

            var selectedNodeNames = lstImportedNodes.SelectedItems.Cast<string>().ToList();

            foreach (var nodeName in selectedNodeNames)
            {
                var relatedData = _importedData.Where(d => d.JointLabel == nodeName).ToList();

                foreach (var dataRow in relatedData)
                {
                    targetStructure.Nodes.Add(new GroupedNode(dataRow, selectedQuadrant));
                    _importedData.Remove(dataRow);
                }
            }

            UpdateImportedList();
            RefreshTree();
        }
        private void RefreshTree()
        {
            treeStructures.Nodes.Clear();

            foreach (var structure in _structures)
            {
                TreeNode structNode = new TreeNode(structure.Name);

                var groupedByQuad = structure.Nodes.GroupBy(n => n.AssignedQuadrant);

                foreach (var group in groupedByQuad)
                {
                    TreeNode quadNode = new TreeNode($"Quadrante: {group.Key}");

                    var uniqueLabels = group.Select(n => n.OriginalData.JointLabel)
                                            .Distinct()
                                            .OrderBy(l => l);

                    foreach (var label in uniqueLabels)
                    {
                        quadNode.Nodes.Add(label);
                    }

                    structNode.Nodes.Add(quadNode);
                }

                structNode.ExpandAll();
                treeStructures.Nodes.Add(structNode);
            }
        }

        private void btnSaveProject_Click(object sender, EventArgs e)
        {
            if (_structures.Count == 0 && _importedData.Count == 0)
            {
                MessageBox.Show("Não há dados para salvar.", "Aviso");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Projeto Fundação (*.json)|*.json";
                sfd.FileName = "MeuProjeto.json";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var projectState = new ProjectState
                        {
                            ImportedData = _importedData,
                            Structures = _structures
                        };

                        var options = new JsonSerializerOptions { WriteIndented = true };
                        string jsonString = JsonSerializer.Serialize(projectState, options);

                        File.WriteAllText(sfd.FileName, jsonString);

                        MessageBox.Show("Projeto salvo com sucesso!", "Sucesso");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao salvar: {ex.Message}");
                    }
                }
            }
        }

        private void btnRemoveNode_Click(object sender, EventArgs e)
        {
            if (treeStructures.SelectedNode == null)
            {
                MessageBox.Show("Selecione um nó na árvore para remover.");
                return;
            }

            if (treeStructures.SelectedNode.Level != 2)
            {
                MessageBox.Show("Por favor, selecione o NÓ específico que deseja remover (ex: C11P).");
                return;
            }

            string nodeName = treeStructures.SelectedNode.Text;
            string quadText = treeStructures.SelectedNode.Parent.Text;
            string structName = treeStructures.SelectedNode.Parent.Parent.Text;

            string quadString = quadText.Split(':')[1].Trim();
            if (!Enum.TryParse(quadString, out Quadrant targetQuad))
            {
                return;
            }

            var structure = _structures.FirstOrDefault(s => s.Name == structName);
            if (structure == null) return;

            var nodesToRemove = structure.Nodes
                .Where(n => n.OriginalData.JointLabel == nodeName && n.AssignedQuadrant == targetQuad)
                .ToList();

            if (nodesToRemove.Count == 0) return;

            foreach (var item in nodesToRemove)
            {
                structure.Nodes.Remove(item);
                _importedData.Add(item.OriginalData);
            }

            UpdateImportedList();
            RefreshTree();
        }

        private void btnRenameStructure_Click(object sender, EventArgs e)
        {
            if (cmbStructures.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma estrutura na lista para renomear.");
                return;
            }

            string newName = txtNewStructureName.Text.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Digite o NOVO NOME na caixa de texto ao lado e clique em Renomear.");
                txtNewStructureName.Focus();
                return;
            }

            var selectedStruct = (StructureGroup)cmbStructures.SelectedItem;

            if (_structures.Any(s => s.Name.Equals(newName, StringComparison.OrdinalIgnoreCase) && s != selectedStruct))
            {
                MessageBox.Show($"Já existe uma estrutura chamada '{newName}'. Por favor, escolha outro nome.", "Nome Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedStruct.Name = newName;

            UpdateStructureCombo();
            RefreshTree();

            txtNewStructureName.Clear();
            MessageBox.Show("Estrutura renomeada com sucesso!");
        }

        private void btnDeleteStructure_Click(object sender, EventArgs e)
        {
            if (cmbStructures.SelectedItem == null) return;

            var selectedStruct = (StructureGroup)cmbStructures.SelectedItem;

            var confirm = MessageBox.Show(
                $"Tem certeza que deseja EXCLUIR a estrutura '{selectedStruct.Name}'?\n\nOs nós dentro dela voltarão para a lista de importação.",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                foreach (var node in selectedStruct.Nodes)
                {
                    _importedData.Add(node.OriginalData);
                }

                _structures.Remove(selectedStruct);

                UpdateStructureCombo();
                UpdateImportedList();
                RefreshTree();
            }
        }

        private void btnLoadProject_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Projeto Fundação (*.json)|*.json";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string jsonString = File.ReadAllText(ofd.FileName);

                        var projectState = JsonSerializer.Deserialize<ProjectState>(jsonString);

                        if (projectState != null)
                        {
                            _importedData = projectState.ImportedData ?? new List<ReactionData>();
                            _structures = projectState.Structures ?? new List<StructureGroup>();

                            UpdateImportedList();
                            UpdateStructureCombo();
                            RefreshTree();

                            MessageBox.Show("Projeto carregado com sucesso!", "Sucesso");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao abrir projeto: {ex.Message}");
                    }
                }
            }
        }

        public class ProjectState
        {
            public List<ReactionData> ImportedData { get; set; }
            public List<StructureGroup> Structures { get; set; }
        }

        private void cmbStructures_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStructures.SelectedItem == null)
            {
                txtDistanciaX.Text = "";
                txtDistanciaY.Text = "";

                lblEstruturaAtual.Text = "Estrutura Atual: Nenhuma Selecionada";
                return;
            }

            var selectedStruct = (StructureGroup)cmbStructures.SelectedItem;

            txtDistanciaX.Text = selectedStruct.DistanceX.ToString();
            txtDistanciaY.Text = selectedStruct.DistanceY.ToString();

            lblEstruturaAtual.Text = $"Estrutura Atual: {selectedStruct.Name}";
        }

        private void btnConfirmarDistancia_Click(object sender, EventArgs e)
        {
            if (cmbStructures.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma estrutura primeiro.");
                return;
            }

            if (!double.TryParse(txtDistanciaX.Text, out double distX) ||
                !double.TryParse(txtDistanciaY.Text, out double distY))
            {
                MessageBox.Show("Por favor, digite valores numéricos válidos para as distâncias (use vírgula ou ponto conforme seu sistema).");
                return;
            }

            var selectedStruct = (StructureGroup)cmbStructures.SelectedItem;

            selectedStruct.DistanceX = distX;
            selectedStruct.DistanceY = distY;

            MessageBox.Show($"Geometria da estrutura '{selectedStruct.Name}' confirmada!\nX: {distX}m\nY: {distY}m", "Sucesso");
        }

        private void btnCalcularEstrutura_Click(object sender, EventArgs e)
        {
            if (cmbStructures.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma estrutura para calcular.");
                return;
            }

            var selectedStruct = (StructureGroup)cmbStructures.SelectedItem;

            if (selectedStruct.DistanceX <= 0 || selectedStruct.DistanceY <= 0)
            {
                MessageBox.Show($"A estrutura '{selectedStruct.Name}' está com distâncias inválidas (0 ou vazio).\n\n" +
                                "Por favor, preencha X e Y e clique em 'Confirmar Geometria' antes de calcular.",
                                "Dados Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var calcService = new CalculationService();
            List<FoundationRow> tableRows = calcService.ProcessStructure(selectedStruct);

            if (tableRows.Count == 0)
            {
                MessageBox.Show("Esta estrutura não possui nós associados. Adicione nós antes de calcular.", "Aviso");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Planilha Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Calculo_{selectedStruct.Name}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var excelService = new ExcelExportService();
                        excelService.GenerateExcel(sfd.FileName, selectedStruct, tableRows);

                        MessageBox.Show("Cálculo realizado e planilha gerada com sucesso!", "Sucesso");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao gerar Excel: {ex.Message}\n\nVerifique se o arquivo já não está aberto.", "Erro Crítico");
                    }
                }
            }
        }
    }
}