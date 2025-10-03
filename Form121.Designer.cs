namespace ProductPurchaseViewer
{
    partial class Form1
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnLoadAll = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabProducts = new System.Windows.Forms.TabPage();
            this.dataGridProducts = new System.Windows.Forms.DataGridView();
            this.tabPurchases = new System.Windows.Forms.TabPage();
            this.dataGridPurchases = new System.Windows.Forms.DataGridView();
            this.tabAverage = new System.Windows.Forms.TabPage();
            this.dataGridAverage = new System.Windows.Forms.DataGridView();
            this.tabControl.SuspendLayout();
            this.tabProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProducts)).BeginInit();
            this.tabPurchases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPurchases)).BeginInit();
            this.tabAverage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAverage)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.titleLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.titleLabel.Location = new System.Drawing.Point(20, 10);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(656, 19);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "АВТОМАТИЗАЦИЯ ПРОЦЕССА ЗАКУПКИ ПРОДУКТОВ - ПРЯМОЕ ПОДКЛЮЧЕНИЕ К БАЗЕ";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Green;
            this.lblStatus.Location = new System.Drawing.Point(20, 35);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(137, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Готов к подключению...";
            // 
            // btnLoadAll
            // 
            this.btnLoadAll.BackColor = System.Drawing.Color.LightBlue;
            this.btnLoadAll.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLoadAll.Location = new System.Drawing.Point(20, 60);
            this.btnLoadAll.Name = "btnLoadAll";
            this.btnLoadAll.Size = new System.Drawing.Size(150, 35);
            this.btnLoadAll.TabIndex = 2;
            this.btnLoadAll.Text = "Загрузить все данные";
            this.btnLoadAll.UseVisualStyleBackColor = false;
            this.btnLoadAll.Click += new System.EventHandler(this.BtnLoadAll_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabProducts);
            this.tabControl.Controls.Add(this.tabPurchases);
            this.tabControl.Controls.Add(this.tabAverage);
            this.tabControl.Location = new System.Drawing.Point(20, 105);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1140, 530);
            this.tabControl.TabIndex = 3;
            // 
            // tabProducts
            // 
            this.tabProducts.Controls.Add(this.dataGridProducts);
            this.tabProducts.Location = new System.Drawing.Point(4, 22);
            this.tabProducts.Name = "tabProducts";
            this.tabProducts.Padding = new System.Windows.Forms.Padding(3);
            this.tabProducts.Size = new System.Drawing.Size(1132, 504);
            this.tabProducts.TabIndex = 0;
            this.tabProducts.Text = "📦 Таблица ПРОДУКТЫ";
            this.tabProducts.UseVisualStyleBackColor = true;
            // 
            // dataGridProducts
            // 
            this.dataGridProducts.AllowUserToAddRows = false;
            this.dataGridProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridProducts.BackgroundColor = System.Drawing.Color.White;
            this.dataGridProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridProducts.Location = new System.Drawing.Point(3, 3);
            this.dataGridProducts.Name = "dataGridProducts";
            this.dataGridProducts.ReadOnly = true;
            this.dataGridProducts.RowHeadersVisible = false;
            this.dataGridProducts.Size = new System.Drawing.Size(1126, 498);
            this.dataGridProducts.TabIndex = 0;
            // 
            // tabPurchases
            // 
            this.tabPurchases.Controls.Add(this.dataGridPurchases);
            this.tabPurchases.Location = new System.Drawing.Point(4, 22);
            this.tabPurchases.Name = "tabPurchases";
            this.tabPurchases.Padding = new System.Windows.Forms.Padding(3);
            this.tabPurchases.Size = new System.Drawing.Size(1132, 504);
            this.tabPurchases.TabIndex = 1;
            this.tabPurchases.Text = "🛒 Таблица ЗАКУПКИ";
            this.tabPurchases.UseVisualStyleBackColor = true;
            // 
            // dataGridPurchases
            // 
            this.dataGridPurchases.AllowUserToAddRows = false;
            this.dataGridPurchases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridPurchases.BackgroundColor = System.Drawing.Color.White;
            this.dataGridPurchases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridPurchases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridPurchases.Location = new System.Drawing.Point(3, 3);
            this.dataGridPurchases.Name = "dataGridPurchases";
            this.dataGridPurchases.ReadOnly = true;
            this.dataGridPurchases.RowHeadersVisible = false;
            this.dataGridPurchases.Size = new System.Drawing.Size(1126, 498);
            this.dataGridPurchases.TabIndex = 0;
            // 
            // tabAverage
            // 
            this.tabAverage.Controls.Add(this.dataGridAverage);
            this.tabAverage.Location = new System.Drawing.Point(4, 22);
            this.tabAverage.Name = "tabAverage";
            this.tabAverage.Padding = new System.Windows.Forms.Padding(3);
            this.tabAverage.Size = new System.Drawing.Size(1132, 504);
            this.tabAverage.TabIndex = 2;
            this.tabAverage.Text = "📊 Представление: СРЕДНЯЯ СУММА";
            this.tabAverage.UseVisualStyleBackColor = true;
            // 
            // dataGridAverage
            // 
            this.dataGridAverage.AllowUserToAddRows = false;
            this.dataGridAverage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridAverage.BackgroundColor = System.Drawing.Color.White;
            this.dataGridAverage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAverage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridAverage.Location = new System.Drawing.Point(3, 3);
            this.dataGridAverage.Name = "dataGridAverage";
            this.dataGridAverage.ReadOnly = true;
            this.dataGridAverage.RowHeadersVisible = false;
            this.dataGridAverage.Size = new System.Drawing.Size(1126, 498);
            this.dataGridAverage.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnLoadAll);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.titleLabel);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система учета закупок продуктов - Вариант 6";
            this.tabControl.ResumeLayout(false);
            this.tabProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProducts)).EndInit();
            this.tabPurchases.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPurchases)).EndInit();
            this.tabAverage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAverage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnLoadAll;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabProducts;
        private System.Windows.Forms.DataGridView dataGridProducts;
        private System.Windows.Forms.TabPage tabPurchases;
        private System.Windows.Forms.DataGridView dataGridPurchases;
        private System.Windows.Forms.TabPage tabAverage;
        private System.Windows.Forms.DataGridView dataGridAverage;
    }
}