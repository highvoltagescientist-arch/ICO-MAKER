namespace ICO_EDITOR
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            listViewImages = new System.Windows.Forms.ListView();
            contextMenuStripListView = new System.Windows.Forms.ContextMenuStrip(components);
            SaveAsPngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            DeleteImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            panel1 = new System.Windows.Forms.Panel();
            pictureBoxPreview = new PixelPerfectPictureBox();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            label1 = new System.Windows.Forms.Label();
            buttonCreateIco = new System.Windows.Forms.Button();
            checkBoxRealSize = new System.Windows.Forms.CheckBox();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            toolStripDropDownButton2 = new System.Windows.Forms.ToolStripDropDownButton();
            openIcoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            openPngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveIcoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            contextMenuStripListView.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            toolStrip1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // listViewImages
            // 
            listViewImages.AllowDrop = true;
            listViewImages.ContextMenuStrip = contextMenuStripListView;
            listViewImages.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewImages.FullRowSelect = true;
            listViewImages.Location = new System.Drawing.Point(8, 48);
            listViewImages.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            listViewImages.Name = "listViewImages";
            listViewImages.Size = new System.Drawing.Size(459, 515);
            listViewImages.TabIndex = 2;
            listViewImages.UseCompatibleStateImageBehavior = false;
            listViewImages.View = System.Windows.Forms.View.Details;
            listViewImages.SelectedIndexChanged += listViewImages_SelectedIndexChanged;
            listViewImages.DragDrop += listViewImages_DragDrop;
            listViewImages.DragEnter += listViewImages_DragEnter;
            listViewImages.KeyDown += listViewImages_KeyDown;
            listViewImages.MouseClick += listViewImages_MouseClick;
            // 
            // contextMenuStripListView
            // 
            contextMenuStripListView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { SaveAsPngToolStripMenuItem, DeleteImageToolStripMenuItem });
            contextMenuStripListView.Name = "contextMenuStrip1";
            contextMenuStripListView.Size = new System.Drawing.Size(149, 48);
            // 
            // SaveAsPngToolStripMenuItem
            // 
            SaveAsPngToolStripMenuItem.Name = "SaveAsPngToolStripMenuItem";
            SaveAsPngToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            SaveAsPngToolStripMenuItem.Text = "PNGとして保存";
            SaveAsPngToolStripMenuItem.Click += SaveAsPngToolStripMenuItem_Click;
            // 
            // DeleteImageToolStripMenuItem
            // 
            DeleteImageToolStripMenuItem.Name = "DeleteImageToolStripMenuItem";
            DeleteImageToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            DeleteImageToolStripMenuItem.Text = "削除";
            DeleteImageToolStripMenuItem.Click += DeleteImageToolStripMenuItem_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 467F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(listViewImages, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 1, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(checkBoxRealSize, 1, 0);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(4, 35);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1003, 571);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panel1.Controls.Add(pictureBoxPreview);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(475, 48);
            panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(520, 515);
            panel1.TabIndex = 3;
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.Location = new System.Drawing.Point(-1, -1);
            pictureBoxPreview.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new System.Drawing.Size(531, 545);
            pictureBoxPreview.TabIndex = 6;
            pictureBoxPreview.TabStop = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(buttonCreateIco, 1, 0);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(4, 4);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new System.Drawing.Size(467, 40);
            tableLayoutPanel2.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
            label1.Location = new System.Drawing.Point(4, 0);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(314, 40);
            label1.TabIndex = 7;
            label1.Text = "画像をドラッグ＆ドロップしてリストに追加できます。\r\n.icoをドラッグ＆ドロップすると解析できます。";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonCreateIco
            // 
            buttonCreateIco.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonCreateIco.Location = new System.Drawing.Point(326, 4);
            buttonCreateIco.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            buttonCreateIco.Name = "buttonCreateIco";
            buttonCreateIco.Size = new System.Drawing.Size(137, 32);
            buttonCreateIco.TabIndex = 8;
            buttonCreateIco.Text = "icoファイル生成";
            buttonCreateIco.UseVisualStyleBackColor = true;
            buttonCreateIco.Click += buttonCreateIco_Click;
            // 
            // checkBoxRealSize
            // 
            checkBoxRealSize.AutoSize = true;
            checkBoxRealSize.Dock = System.Windows.Forms.DockStyle.Bottom;
            checkBoxRealSize.Location = new System.Drawing.Point(475, 21);
            checkBoxRealSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            checkBoxRealSize.Name = "checkBoxRealSize";
            checkBoxRealSize.Size = new System.Drawing.Size(520, 19);
            checkBoxRealSize.TabIndex = 5;
            checkBoxRealSize.Text = "実サイズ表示";
            checkBoxRealSize.UseVisualStyleBackColor = true;
            checkBoxRealSize.CheckedChanged += checkBoxRealSize_CheckedChanged;
            // 
            // toolStrip1
            // 
            toolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripDropDownButton2, toolStripDropDownButton1 });
            toolStrip1.Location = new System.Drawing.Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            toolStrip1.Size = new System.Drawing.Size(1011, 31);
            toolStrip1.TabIndex = 5;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripDropDownButton2
            // 
            toolStripDropDownButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { openIcoToolStripMenuItem, openPngToolStripMenuItem, saveIcoToolStripMenuItem });
            toolStripDropDownButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            toolStripDropDownButton2.Name = "toolStripDropDownButton2";
            toolStripDropDownButton2.Size = new System.Drawing.Size(54, 28);
            toolStripDropDownButton2.Text = "ファイル";
            // 
            // openIcoToolStripMenuItem
            // 
            openIcoToolStripMenuItem.Name = "openIcoToolStripMenuItem";
            openIcoToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            openIcoToolStripMenuItem.Text = "icoファイルを開く";
            openIcoToolStripMenuItem.Click += openIcoToolStripMenuItem_Click;
            // 
            // openPngToolStripMenuItem
            // 
            openPngToolStripMenuItem.Name = "openPngToolStripMenuItem";
            openPngToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            openPngToolStripMenuItem.Text = "画像ファイルを追加";
            openPngToolStripMenuItem.Click += openPngToolStripMenuItem_Click;
            // 
            // saveIcoToolStripMenuItem
            // 
            saveIcoToolStripMenuItem.Name = "saveIcoToolStripMenuItem";
            saveIcoToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            saveIcoToolStripMenuItem.Text = "icoファイルとして保存";
            saveIcoToolStripMenuItem.Click += saveIcoToolStripMenuItem_Click;
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { helpToolStripMenuItem });
            toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new System.Drawing.Size(49, 28);
            toolStripDropDownButton1.Text = "ヘルプ";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            helpToolStripMenuItem.Text = "情報";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(toolStrip1, 0, 0);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel1, 0, 1);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new System.Drawing.Size(1011, 610);
            tableLayoutPanel3.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1011, 610);
            Controls.Add(tableLayoutPanel3);
            Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 128);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            Name = "Form1";
            Text = "ICO EDITOR";
            contextMenuStripListView.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListView listViewImages;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox checkBoxRealSize;
        private PixelPerfectPictureBox pictureBoxPreview;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton2;
        private System.Windows.Forms.ToolStripMenuItem openIcoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openPngToolStripMenuItem;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveIcoToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCreateIco;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripListView;
        private System.Windows.Forms.ToolStripMenuItem SaveAsPngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DeleteImageToolStripMenuItem;
    }
}