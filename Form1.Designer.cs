namespace Mzansi_Tech_Contractors_Payroll_Sytem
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblHours = new System.Windows.Forms.Label();
            this.lblDependents = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblGross = new System.Windows.Forms.Label();
            this.lblPAYE = new System.Windows.Forms.Label();
            this.lblUIF = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblNet = new System.Windows.Forms.Label();
            this.lblMembership = new System.Windows.Forms.Label();
            this.txtGross = new System.Windows.Forms.TextBox();
            this.txtPAYE = new System.Windows.Forms.TextBox();
            this.txtUIF = new System.Windows.Forms.TextBox();
            this.txtMembership = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtNet = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.txtDependents = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(147, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mzansi Tech Contractors";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblName.Location = new System.Drawing.Point(78, 135);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(134, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Contractor Name:";
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblHours.Location = new System.Drawing.Point(78, 197);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(115, 20);
            this.lblHours.TabIndex = 2;
            this.lblHours.Text = "Hours Worked:";
            // 
            // lblDependents
            // 
            this.lblDependents.AutoSize = true;
            this.lblDependents.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDependents.Location = new System.Drawing.Point(33, 262);
            this.lblDependents.Name = "lblDependents";
            this.lblDependents.Size = new System.Drawing.Size(179, 20);
            this.lblDependents.TabIndex = 3;
            this.lblDependents.Text = "Number of Dependents:";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(109, 316);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 42);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Calculate Net Pay";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(265, 316);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 42);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(356, 316);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 42);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblGross.Location = new System.Drawing.Point(601, 149);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(86, 20);
            this.lblGross.TabIndex = 11;
            this.lblGross.Text = "Gross Pay:";
            this.lblGross.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblPAYE
            // 
            this.lblPAYE.AutoSize = true;
            this.lblPAYE.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPAYE.Location = new System.Drawing.Point(554, 194);
            this.lblPAYE.Name = "lblPAYE";
            this.lblPAYE.Size = new System.Drawing.Size(133, 20);
            this.lblPAYE.TabIndex = 12;
            this.lblPAYE.Text = "PAYE Deduction:";
            // 
            // lblUIF
            // 
            this.lblUIF.AutoSize = true;
            this.lblUIF.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblUIF.Location = new System.Drawing.Point(555, 233);
            this.lblUIF.Name = "lblUIF";
            this.lblUIF.Size = new System.Drawing.Size(117, 20);
            this.lblUIF.TabIndex = 13;
            this.lblUIF.Text = "UIF Deduction:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotal.Location = new System.Drawing.Point(554, 327);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(133, 20);
            this.lblTotal.TabIndex = 14;
            this.lblTotal.Text = "Total Deductions:";
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblNet.Location = new System.Drawing.Point(619, 369);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(68, 20);
            this.lblNet.TabIndex = 15;
            this.lblNet.Text = "Net Pay:";
            // 
            // lblMembership
            // 
            this.lblMembership.AutoSize = true;
            this.lblMembership.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblMembership.Location = new System.Drawing.Point(555, 276);
            this.lblMembership.Name = "lblMembership";
            this.lblMembership.Size = new System.Drawing.Size(132, 20);
            this.lblMembership.TabIndex = 16;
            this.lblMembership.Text = "Membership Fee:";
            // 
            // txtGross
            // 
            this.txtGross.Location = new System.Drawing.Point(693, 146);
            this.txtGross.Name = "txtGross";
            this.txtGross.Size = new System.Drawing.Size(223, 26);
            this.txtGross.TabIndex = 17;
            // 
            // txtPAYE
            // 
            this.txtPAYE.Location = new System.Drawing.Point(693, 191);
            this.txtPAYE.Name = "txtPAYE";
            this.txtPAYE.Size = new System.Drawing.Size(223, 26);
            this.txtPAYE.TabIndex = 18;
            // 
            // txtUIF
            // 
            this.txtUIF.Location = new System.Drawing.Point(693, 233);
            this.txtUIF.Name = "txtUIF";
            this.txtUIF.Size = new System.Drawing.Size(223, 26);
            this.txtUIF.TabIndex = 19;
            // 
            // txtMembership
            // 
            this.txtMembership.Location = new System.Drawing.Point(693, 276);
            this.txtMembership.Name = "txtMembership";
            this.txtMembership.Size = new System.Drawing.Size(223, 26);
            this.txtMembership.TabIndex = 20;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(693, 324);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(223, 26);
            this.txtTotal.TabIndex = 21;
            // 
            // txtNet
            // 
            this.txtNet.Location = new System.Drawing.Point(693, 366);
            this.txtNet.Name = "txtNet";
            this.txtNet.Size = new System.Drawing.Size(223, 26);
            this.txtNet.TabIndex = 22;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(218, 129);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(223, 26);
            this.txtName.TabIndex = 23;
            // 
            // txtHours
            // 
            this.txtHours.Location = new System.Drawing.Point(218, 197);
            this.txtHours.Name = "txtHours";
            this.txtHours.Size = new System.Drawing.Size(223, 26);
            this.txtHours.TabIndex = 24;
            // 
            // txtDependents
            // 
            this.txtDependents.Location = new System.Drawing.Point(218, 259);
            this.txtDependents.Name = "txtDependents";
            this.txtDependents.Size = new System.Drawing.Size(223, 26);
            this.txtDependents.TabIndex = 25;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1120, 450);
            this.Controls.Add(this.txtDependents);
            this.Controls.Add(this.txtHours);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtNet);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtMembership);
            this.Controls.Add(this.txtUIF);
            this.Controls.Add(this.txtPAYE);
            this.Controls.Add(this.txtGross);
            this.Controls.Add(this.lblMembership);
            this.Controls.Add(this.lblNet);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblUIF);
            this.Controls.Add(this.lblPAYE);
            this.Controls.Add(this.lblGross);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.lblDependents);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Mzansi Tech Contractors Payroll System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblDependents;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.Label lblPAYE;
        private System.Windows.Forms.Label lblUIF;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.Label lblMembership;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.TextBox txtPAYE;
        private System.Windows.Forms.TextBox txtUIF;
        private System.Windows.Forms.TextBox txtMembership;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtNet;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.TextBox txtDependents;
    }
}

