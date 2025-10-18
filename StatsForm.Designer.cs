namespace JournalingApp
{
    partial class StatsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTotalJournals = new System.Windows.Forms.Label();
            this.lblLastEntryDate = new System.Windows.Forms.Label();
            this.chartMood = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartMood)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotalJournals
            // 
            this.lblTotalJournals.AutoSize = true;
            this.lblTotalJournals.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalJournals.Location = new System.Drawing.Point(21, 22);
            this.lblTotalJournals.Name = "lblTotalJournals";
            this.lblTotalJournals.Size = new System.Drawing.Size(130, 25);
            this.lblTotalJournals.TabIndex = 11;
            this.lblTotalJournals.Text = "Total Journals";
            // 
            // lblLastEntryDate
            // 
            this.lblLastEntryDate.AutoSize = true;
            this.lblLastEntryDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastEntryDate.Location = new System.Drawing.Point(21, 76);
            this.lblLastEntryDate.Name = "lblLastEntryDate";
            this.lblLastEntryDate.Size = new System.Drawing.Size(117, 25);
            this.lblLastEntryDate.TabIndex = 12;
            this.lblLastEntryDate.Text = "Last Activity";
            // 
            // chartMood
            // 
            this.chartMood.BackColor = System.Drawing.Color.Silver;
            this.chartMood.BorderlineColor = System.Drawing.Color.Silver;
            chartArea1.Name = "ChartArea1";
            this.chartMood.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartMood.Legends.Add(legend1);
            this.chartMood.Location = new System.Drawing.Point(12, 128);
            this.chartMood.Name = "chartMood";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartMood.Series.Add(series1);
            this.chartMood.Size = new System.Drawing.Size(1540, 664);
            this.chartMood.TabIndex = 13;
            this.chartMood.Text = "Chart Mood";
            // 
            // StatsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(1935, 1200);
            this.Controls.Add(this.chartMood);
            this.Controls.Add(this.lblLastEntryDate);
            this.Controls.Add(this.lblTotalJournals);
            this.Name = "StatsForm";
            this.Text = "Stats Form";
            this.Load += new System.EventHandler(this.StatsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartMood)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalJournals;
        private System.Windows.Forms.Label lblLastEntryDate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMood;
    }
}