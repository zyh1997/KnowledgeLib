using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KnowledgeLib
{
    public partial class Form1 : Form
    {
        private List<KnowledgeItem> knowledgeBase = new List<KnowledgeItem>();
        private List<KnowledgeItem> filteredResults = new List<KnowledgeItem>();
        private string dataFilePath = "Knowledge.txt";
        private KnowledgeItem currentSelectedItem = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 加载知识库数据
            LoadKnowledgeBase();
            // 显示所有数据
            DisplayAllKnowledge();
        }

        /// <summary>
        /// 加载知识库数据
        /// </summary>
        private void LoadKnowledgeBase()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    var lines = File.ReadAllLines(dataFilePath, System.Text.Encoding.UTF8);
                    knowledgeBase.Clear();

                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var item = KnowledgeItem.FromFileFormat(line);
                        if (item != null)
                        {
                            knowledgeBase.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载知识库失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 保存知识库数据
        /// </summary>
        private void SaveKnowledgeBase()
        {
            try
            {
                var lines = knowledgeBase.Select(item => item.ToFileFormat()).ToArray();
                File.WriteAllLines(dataFilePath, lines, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存知识库失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 显示所有知识条目
        /// </summary>
        private void DisplayAllKnowledge()
        {
            filteredResults = knowledgeBase.ToList();
            UpdateResultsList();
        }

        /// <summary>
        /// 更新搜索结果列表
        /// </summary>
        private void UpdateResultsList()
        {
            lstResults.Items.Clear();
            foreach (var item in filteredResults)
            {
                lstResults.Items.Add(item);
            }
            lblCount.Text = $"共 {filteredResults.Count} 条记录";
        }

        /// <summary>
        /// 搜索按钮点击事件
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        /// <summary>
        /// 搜索框键盘事件（支持回车搜索）
        /// </summary>
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        /// <summary>
        /// 执行搜索
        /// </summary>
        private void PerformSearch()
        {
            string keyword = txtSearch.Text.Trim();
            string selectedCategory = cmbCategory.Text;

            if (string.IsNullOrEmpty(keyword) && selectedCategory == "全部")
            {
                DisplayAllKnowledge();
                return;
            }

            filteredResults = knowledgeBase.Where(item =>
            {
                bool matchKeyword = string.IsNullOrEmpty(keyword) ||
                                  item.Question.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  item.Solution.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchCategory = selectedCategory == "全部" || item.Category == selectedCategory;

                return matchKeyword && matchCategory;
            }).ToList();

            UpdateResultsList();

            if (filteredResults.Count == 0)
            {
                MessageBox.Show("未找到相关知识条目", "搜索结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 分类筛选变更事件
        /// </summary>
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerformSearch();
        }

        /// <summary>
        /// 结果列表选择变更事件
        /// </summary>
        private void lstResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstResults.SelectedItem != null)
            {
                currentSelectedItem = (KnowledgeItem)lstResults.SelectedItem;
                txtQuestion.Text = currentSelectedItem.Question;
                txtSolution.Text = currentSelectedItem.Solution;
                txtCategory.Text = currentSelectedItem.Category;
            }
        }

        /// <summary>
        /// 添加按钮点击事件
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestion.Text) || string.IsNullOrWhiteSpace(txtSolution.Text))
            {
                MessageBox.Show("问题和解决方案不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newItem = new KnowledgeItem
            {
                Id = knowledgeBase.Count > 0 ? knowledgeBase.Max(x => x.Id) + 1 : 1,
                Question = txtQuestion.Text.Trim(),
                Solution = txtSolution.Text.Trim(),
                Category = string.IsNullOrWhiteSpace(txtCategory.Text) ? "其他" : txtCategory.Text.Trim()
            };

            knowledgeBase.Add(newItem);
            SaveKnowledgeBase();
            DisplayAllKnowledge();
            ClearInputFields();

            MessageBox.Show("知识条目添加成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// 编辑按钮点击事件
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentSelectedItem == null)
            {
                MessageBox.Show("请先选择要编辑的知识条目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuestion.Text) || string.IsNullOrWhiteSpace(txtSolution.Text))
            {
                MessageBox.Show("问题和解决方案不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentSelectedItem.Question = txtQuestion.Text.Trim();
            currentSelectedItem.Solution = txtSolution.Text.Trim();
            currentSelectedItem.Category = string.IsNullOrWhiteSpace(txtCategory.Text) ? "其他" : txtCategory.Text.Trim();
            currentSelectedItem.UpdateTime = DateTime.Now;

            SaveKnowledgeBase();
            PerformSearch();

            MessageBox.Show("知识条目更新成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// 删除按钮点击事件
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentSelectedItem == null)
            {
                MessageBox.Show("请先选择要删除的知识条目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"确定要删除这条知识吗？\n\n问题：{currentSelectedItem.Question}",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                knowledgeBase.Remove(currentSelectedItem);
                SaveKnowledgeBase();
                DisplayAllKnowledge();
                ClearInputFields();
                currentSelectedItem = null;

                MessageBox.Show("知识条目删除成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 清空按钮点击事件
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            currentSelectedItem = null;
        }

        /// <summary>
        /// 清空输入字段
        /// </summary>
        private void ClearInputFields()
        {
            txtQuestion.Clear();
            txtSolution.Clear();
            txtCategory.Clear();
        }
    }
}
