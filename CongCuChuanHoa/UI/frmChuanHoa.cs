using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Catalog;       // Cho GxFilter
using ESRI.ArcGIS.CatalogUI;     // Cho IGxDialog
using ESRI.ArcGIS.DataSourcesGDB;// Cho FileGDBWorkspaceFactory
using CongCuChuanHoa.Models;
using CongCuChuanHoa.Utilities;
using CongCuChuanHoa.Engine;

namespace CongCuChuanHoa.UI
{
    public partial class frmChuanHoa : Form
    {
        private List<RuleConfig> _allRules;

        public frmChuanHoa()
        {
            InitializeComponent();

            this.tvRules.AfterCheck += TvRules_AfterCheck;

            // Đảm bảo Form và TextBox đều nhận sự kiện Drag & Drop
            this.txtGDB.DragEnter += TextBox_DragEnter;
            this.txtGDB.DragDrop += TxtGDB_DragDrop;

            this.txtExcel.DragEnter += TextBox_DragEnter;
            this.txtExcel.DragDrop += TxtExcel_DragDrop;

            lblProgress.Text = "Vui lòng chọn File GDB và File cấu hình Excel.";
        }

        #region KÉO THẢ VÀ CHỌN FILE
        private void TextBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetDataPresent("ESRI Names"))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private string GetDroppedPath(DragEventArgs e)
        {
            // Kéo từ Windows Explorer
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0) return files[0];
            }
            // Kéo từ ArcCatalog
            else if (e.Data.GetDataPresent("ESRI Names"))
            {
                try
                {
                    IEnumName enumName = e.Data.GetData("ESRI Names") as IEnumName;
                    if (enumName != null)
                    {
                        enumName.Reset();
                        IName name = enumName.Next();
                        if (name != null)
                        {
                            // Nếu kéo thả trực tiếp nguyên cả cục GDB
                            if (name is IWorkspaceName wsName)
                                return wsName.PathName;

                            // Nếu lỡ kéo thả 1 lớp (FeatureClass/Dataset) bên trong GDB
                            if (name is IDatasetName dsName)
                                return dsName.WorkspaceName.PathName;

                            return name.NameString;
                        }
                    }
                }
                catch { }
            }
            return string.Empty;
        }

        private void TxtGDB_DragDrop(object sender, DragEventArgs e)
        {
            string path = GetDroppedPath(e);
            // Chuẩn hóa đường dẫn nếu người dùng kéo file vào
            if (!string.IsNullOrEmpty(path))
            {
                txtGDB.Text = path;
            }
        }

        private void TxtExcel_DragDrop(object sender, DragEventArgs e)
        {
            string path = GetDroppedPath(e);
            if (!string.IsNullOrEmpty(path))
            {
                txtExcel.Text = path;
                LoadExcelRules(txtExcel.Text);
            }
        }

        private void btnBrowseGDB_Click(object sender, EventArgs e)
        {
            // Sử dụng hộp thoại chuẩn của ArcObjects thay vì FolderBrowserDialog
            IGxDialog gxDialog = new GxDialog();
            gxDialog.AllowMultiSelect = false;
            gxDialog.Title = "Chọn File Geodatabase (.gdb)";
            gxDialog.ObjectFilter = new GxFilterFileGeodatabases();

            if (gxDialog.DoModalOpen(0, out IEnumGxObject enumObj))
            {
                IGxObject gxObj = enumObj.Next();
                if (gxObj != null)
                {
                    txtGDB.Text = gxObj.FullName;
                }
            }
        }

        private void btnBrowseExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Chọn file cấu hình chuẩn hóa",
                Filter = "Excel Files|*.xlsx;*.xls"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtExcel.Text = ofd.FileName;
                LoadExcelRules(txtExcel.Text);
            }
        }
        #endregion

        #region XỬ LÝ TREEVIEW LUẬT
        private void LoadExcelRules(string excelPath)
        {
            try
            {
                lblProgress.Text = "Đang đọc file Excel...";
                Application.DoEvents();

                ExcelReader reader = new ExcelReader();
                _allRules = reader.LoadRulesFromExcel(excelPath);
                PopulateTreeView();

                lblProgress.Text = $"Đã tải {_allRules.Count} quy tắc. Sẵn sàng.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblProgress.Text = "Lỗi đọc file cấu hình.";
            }
        }

        private void PopulateTreeView()
        {
            tvRules.Nodes.Clear();
            if (_allRules == null || _allRules.Count == 0) return;

            var groupedRules = _allRules.GroupBy(r => r.NhomLuat).ToList();

            int groupKey = 0;
            foreach (var group in groupedRules)
            {
                int currentGroupKey = groupKey++;
                TreeNode groupNode = new TreeNode(group.Key) { Checked = true };

                int ruleKey = 0;
                foreach (var rule in group)
                {
                    int currentRuleKey = ruleKey++;
                    TreeNode ruleNode = new TreeNode(rule.TenLuat)
                    {
                        Tag = rule,
                        Checked = rule.IsSelected
                    };
                    groupNode.Nodes.Add(ruleNode);
                }
                tvRules.Nodes.Add(groupNode);
            }
            tvRules.ExpandAll();
        }

        private void TvRules_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Action != TreeViewAction.Unknown)
            {
                CheckAllChildNodes(e.Node, e.Node.Checked);
            }
        }

        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            int childKey = 0;
            foreach (TreeNode node in treeNode.Nodes)
            {
                int currentChildKey = childKey++;
                node.Checked = nodeChecked;
                if (node.Nodes.Count > 0)
                {
                    CheckAllChildNodes(node, nodeChecked);
                }
            }
        }
        #endregion

        #region THỰC THI (ENGINE)
        private IWorkspace OpenGDBWorkspace(string path)
        {
            // Sử dụng Class chuẩn của ArcObjects để kết nối FileGDB (Khắc phục lỗi Class Not Registered)
            IWorkspaceFactory workspaceFactory = new FileGDBWorkspaceFactory();
            return workspaceFactory.OpenFromFile(path, 0);
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGDB.Text) || !Directory.Exists(txtGDB.Text))
            {
                MessageBox.Show("Vui lòng chọn đường dẫn Geodatabase (.gdb) hợp lệ!", "Cảnh báo");
                return;
            }

            List<RuleConfig> selectedRules = new List<RuleConfig>();
            int nodeKey = 0;
            foreach (TreeNode groupNode in tvRules.Nodes)
            {
                int currentGroupKey = nodeKey++;
                int childKey = 0;
                foreach (TreeNode ruleNode in groupNode.Nodes)
                {
                    int currentChildKey = childKey++;
                    if (ruleNode.Checked && ruleNode.Tag is RuleConfig rule)
                    {
                        selectedRules.Add(rule);
                    }
                }
            }

            if (selectedRules.Count == 0)
            {
                MessageBox.Show("Vui lòng tick chọn ít nhất một quy tắc để thực thi!", "Cảnh báo");
                return;
            }

            try
            {
                lblProgress.Text = "Đang kết nối Geodatabase...";
                Application.DoEvents();

                IWorkspace workspace = OpenGDBWorkspace(txtGDB.Text);

                GeoprocessingEngine engine = new GeoprocessingEngine();

                btnRun.Enabled = false;
                tvRules.Enabled = false;

                engine.RunRules(selectedRules, workspace, (statusMsg) =>
                {
                    lblProgress.Text = statusMsg;
                    Application.DoEvents();
                });

                lblProgress.Text = "Đã hoàn tất toàn bộ quy trình chuẩn hóa!";
                MessageBox.Show("Đã hoàn thành quá trình chuẩn hóa Geoprocessing!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình kết nối hoặc thực thi: " + ex.Message, "Lỗi");
                lblProgress.Text = "Đã xảy ra lỗi.";
            }
            finally
            {
                btnRun.Enabled = true;
                tvRules.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}