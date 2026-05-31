namespace semester_project
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblPortalTitle = new System.Windows.Forms.Label();
            this.lblGroupDisplay = new System.Windows.Forms.Label();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblStudentRoll = new System.Windows.Forms.Label();
            this.lblStudentProgram = new System.Windows.Forms.Label();
            this.lblStudentEmail = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblProjectTitle = new System.Windows.Forms.Label();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.grpProjectDetails = new System.Windows.Forms.GroupBox();
            this.txtProjectDesc = new System.Windows.Forms.TextBox();
            this.lblDeadlineHeader = new System.Windows.Forms.Label();
            this.lblDeadlineDisplay = new System.Windows.Forms.Label();
            this.pnlAdvisorCard = new System.Windows.Forms.Panel();
            this.lblAdvisorHeader = new System.Windows.Forms.Label();
            this.lblAdvisorName = new System.Windows.Forms.Label();
            this.lblAdvisorEmail = new System.Windows.Forms.Label();
            this.grpSubmissions = new System.Windows.Forms.GroupBox();
            this.btnSubmitProposal = new System.Windows.Forms.Button();
            this.lblProposalStatus = new System.Windows.Forms.Label();
            this.btnSubmitDoc = new System.Windows.Forms.Button();
            this.lblDocStatus = new System.Windows.Forms.Label();
            this.lblTeamHeader = new System.Windows.Forms.Label();
            this.dgvGroupMembers = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.grpProjectDetails.SuspendLayout();
            this.pnlAdvisorCard.SuspendLayout();
            this.grpSubmissions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroupMembers)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.pnlSidebar.Controls.Add(this.lblPortalTitle);
            this.pnlSidebar.Controls.Add(this.lblGroupDisplay);
            this.pnlSidebar.Controls.Add(this.pnlProfile);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(260, 750);
            // 
            // lblPortalTitle
            // 
            this.lblPortalTitle.AutoSize = true;
            this.lblPortalTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblPortalTitle.ForeColor = System.Drawing.Color.White;
            this.lblPortalTitle.Location = new System.Drawing.Point(22, 28);
            this.lblPortalTitle.Name = "lblPortalTitle";
            this.lblPortalTitle.Size = new System.Drawing.Size(168, 32);
            this.lblPortalTitle.Text = "Student Portal";
            // 
            // lblGroupDisplay
            // 
            this.lblGroupDisplay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGroupDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(168)))), ((int)(((byte)(1)))));
            this.lblGroupDisplay.Location = new System.Drawing.Point(24, 80);
            this.lblGroupDisplay.Name = "lblGroupDisplay";
            this.lblGroupDisplay.Size = new System.Drawing.Size(210, 25);
            this.lblGroupDisplay.Text = "Group ID: ...";
            // 
            // pnlProfile
            // 
            this.pnlProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(57)))), ((int)(((byte)(82)))));
            this.pnlProfile.Controls.Add(this.lblStudentName);
            this.pnlProfile.Controls.Add(this.lblStudentRoll);
            this.pnlProfile.Controls.Add(this.lblStudentProgram);
            this.pnlProfile.Controls.Add(this.lblStudentEmail);
            this.pnlProfile.Location = new System.Drawing.Point(16, 130);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Size = new System.Drawing.Size(228, 160);
            // 
            // lblStudentName
            // 
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStudentName.ForeColor = System.Drawing.Color.White;
            this.lblStudentName.Location = new System.Drawing.Point(12, 14);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(204, 25);
            this.lblStudentName.Text = "Student Name";
            // 
            // lblStudentRoll
            // 
            this.lblStudentRoll.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStudentRoll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(226)))));
            this.lblStudentRoll.Location = new System.Drawing.Point(12, 47);
            this.lblStudentRoll.Name = "lblStudentRoll";
            this.lblStudentRoll.Size = new System.Drawing.Size(204, 20);
            this.lblStudentRoll.Text = "Roll: ...";
            // 
            // lblStudentProgram
            // 
            this.lblStudentProgram.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStudentProgram.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(226)))));
            this.lblStudentProgram.Location = new System.Drawing.Point(12, 74);
            this.lblStudentProgram.Name = "lblStudentProgram";
            this.lblStudentProgram.Size = new System.Drawing.Size(204, 20);
            this.lblStudentProgram.Text = "Program: ...";
            // 
            // lblStudentEmail
            // 
            this.lblStudentEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblStudentEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(226)))));
            this.lblStudentEmail.Location = new System.Drawing.Point(12, 102);
            this.lblStudentEmail.Name = "lblStudentEmail";
            this.lblStudentEmail.Size = new System.Drawing.Size(204, 45);
            this.lblStudentEmail.Text = "email@example.com";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblProjectTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(260, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(890, 85);
            // 
            // lblProjectTitle
            // 
            this.lblProjectTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProjectTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblProjectTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblProjectTitle.Location = new System.Drawing.Point(25, 25);
            this.lblProjectTitle.Name = "lblProjectTitle";
            this.lblProjectTitle.Size = new System.Drawing.Size(720, 40);
            this.lblProjectTitle.Text = "Project Title";
            // 
            // (logout button will be placed in sidebar at bottom)
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlMainContent.Controls.Add(this.grpProjectDetails);
            this.pnlMainContent.Controls.Add(this.pnlAdvisorCard);
            this.pnlMainContent.Controls.Add(this.grpSubmissions);
            this.pnlMainContent.Controls.Add(this.lblTeamHeader);
            this.pnlMainContent.Controls.Add(this.dgvGroupMembers);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(260, 85);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Padding = new System.Windows.Forms.Padding(25);
            this.pnlMainContent.Size = new System.Drawing.Size(890, 665);
            // 
            // grpProjectDetails
            // 
            this.grpProjectDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpProjectDetails.BackColor = System.Drawing.Color.White;
            this.grpProjectDetails.Controls.Add(this.txtProjectDesc);
            this.grpProjectDetails.Controls.Add(this.lblDeadlineHeader);
            this.grpProjectDetails.Controls.Add(this.lblDeadlineDisplay);
            this.grpProjectDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpProjectDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.grpProjectDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(84)))), ((int)(((byte)(96)))));
            this.grpProjectDetails.Location = new System.Drawing.Point(25, 20);
            this.grpProjectDetails.Name = "grpProjectDetails";
            this.grpProjectDetails.Size = new System.Drawing.Size(550, 390);
            this.grpProjectDetails.TabIndex = 0;
            this.grpProjectDetails.TabStop = false;
            this.grpProjectDetails.Text = " Project Details ";
            // 
            // txtProjectDesc
            // 
            this.txtProjectDesc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectDesc.BackColor = System.Drawing.Color.White;
            this.txtProjectDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProjectDesc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProjectDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(53)))), ((int)(((byte)(66)))));
            this.txtProjectDesc.Location = new System.Drawing.Point(20, 35);
            this.txtProjectDesc.Multiline = true;
            this.txtProjectDesc.Name = "txtProjectDesc";
            this.txtProjectDesc.ReadOnly = true;
            this.txtProjectDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProjectDesc.Size = new System.Drawing.Size(510, 295);
            // 
            // lblDeadlineHeader
            // 
            this.lblDeadlineHeader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDeadlineHeader.AutoSize = true;
            this.lblDeadlineHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDeadlineHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(94)))), ((int)(((byte)(40)))));
            this.lblDeadlineHeader.Location = new System.Drawing.Point(16, 350);
            this.lblDeadlineHeader.Name = "lblDeadlineHeader";
            this.lblDeadlineHeader.Size = new System.Drawing.Size(75, 20);
            this.lblDeadlineHeader.Text = "Deadline:";
            // 
            // lblDeadlineDisplay
            // 
            this.lblDeadlineDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDeadlineDisplay.AutoSize = true;
            this.lblDeadlineDisplay.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblDeadlineDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(53)))), ((int)(((byte)(66)))));
            this.lblDeadlineDisplay.Location = new System.Drawing.Point(95, 350);
            this.lblDeadlineDisplay.Name = "lblDeadlineDisplay";
            this.lblDeadlineDisplay.Size = new System.Drawing.Size(38, 20);
            this.lblDeadlineDisplay.Text = "N/A";
            // 
            // pnlAdvisorCard
            // 
            this.pnlAdvisorCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAdvisorCard.BackColor = System.Drawing.Color.White;
            this.pnlAdvisorCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdvisorCard.Controls.Add(this.lblAdvisorHeader);
            this.pnlAdvisorCard.Controls.Add(this.lblAdvisorName);
            this.pnlAdvisorCard.Controls.Add(this.lblAdvisorEmail);
            this.pnlAdvisorCard.Location = new System.Drawing.Point(595, 28);
            this.pnlAdvisorCard.Name = "pnlAdvisorCard";
            this.pnlAdvisorCard.Size = new System.Drawing.Size(270, 160);
            // 
            // lblAdvisorHeader
            // 
            this.lblAdvisorHeader.AutoSize = true;
            this.lblAdvisorHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAdvisorHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblAdvisorHeader.Location = new System.Drawing.Point(16, 16);
            this.lblAdvisorHeader.Name = "lblAdvisorHeader";
            this.lblAdvisorHeader.Size = new System.Drawing.Size(125, 21);
            this.lblAdvisorHeader.Text = "Project Advisor";
            // 
            // lblAdvisorName
            // 
            this.lblAdvisorName.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblAdvisorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(105)))), ((int)(((byte)(124)))));
            this.lblAdvisorName.Location = new System.Drawing.Point(16, 55);
            this.lblAdvisorName.Name = "lblAdvisorName";
            this.lblAdvisorName.Size = new System.Drawing.Size(236, 30);
            this.lblAdvisorName.Text = "Name: Not Assigned";
            // 
            // lblAdvisorEmail
            // 
            this.lblAdvisorEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAdvisorEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(125)))), ((int)(((byte)(140)))));
            this.lblAdvisorEmail.Location = new System.Drawing.Point(16, 95);
            this.lblAdvisorEmail.Name = "lblAdvisorEmail";
            this.lblAdvisorEmail.Size =  new System.Drawing.Size(236, 45);
            this.lblAdvisorEmail.Text = "Email: ...";
            // 
            // grpSubmissions
            // 
            this.grpSubmissions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSubmissions.BackColor = System.Drawing.Color.White;
            this.grpSubmissions.Controls.Add(this.btnSubmitProposal);
            this.grpSubmissions.Controls.Add(this.lblProposalStatus);
            this.grpSubmissions.Controls.Add(this.btnSubmitDoc);
            this.grpSubmissions.Controls.Add(this.lblDocStatus);
            this.grpSubmissions.Controls.Add(this.btnCheckResults);
            this.grpSubmissions.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.grpSubmissions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(84)))), ((int)(((byte)(96)))));
            this.grpSubmissions.Location = new System.Drawing.Point(595, 205);
            this.grpSubmissions.Name = "grpSubmissions";
            this.grpSubmissions.Size = new System.Drawing.Size(270, 205);
            this.grpSubmissions.TabStop = false;
            this.grpSubmissions.Text = " Submissions Portal ";
            // 
            // btnSubmitProposal
            // 
            this.btnSubmitProposal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(128)))), ((int)(((byte)(237)))));
            this.btnSubmitProposal.FlatAppearance.BorderSize = 0;
            this.btnSubmitProposal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitProposal.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmitProposal.ForeColor = System.Drawing.Color.White;
            this.btnSubmitProposal.Location = new System.Drawing.Point(16, 32);
            this.btnSubmitProposal.Name = "btnSubmitProposal";
            this.btnSubmitProposal.Size = new System.Drawing.Size(238, 34);
            this.btnSubmitProposal.Text = "Upload Proposal Document";
            this.btnSubmitProposal.UseVisualStyleBackColor = false;
            this.btnSubmitProposal.Click += new System.EventHandler(this.btnSubmitProposal_Click);
            // 
            // lblProposalStatus
            // 
            this.lblProposalStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProposalStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
            this.lblProposalStatus.Location = new System.Drawing.Point(16, 71);
            this.lblProposalStatus.Name = "lblProposalStatus";
            this.lblProposalStatus.Size = new System.Drawing.Size(238, 18);
            this.lblProposalStatus.Text = "Not submitted";
            // 
            // btnSubmitDoc
            // 
            this.btnSubmitDoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(128)))), ((int)(((byte)(237)))));
            this.btnSubmitDoc.FlatAppearance.BorderSize = 0;
            this.btnSubmitDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitDoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmitDoc.ForeColor = System.Drawing.Color.White;
            this.btnSubmitDoc.Location = new System.Drawing.Point(16, 110);
            this.btnSubmitDoc.Name = "btnSubmitDoc";
            this.btnSubmitDoc.Size = new System.Drawing.Size(238, 34);
            this.btnSubmitDoc.Text = "Upload Final Documentation";
            this.btnSubmitDoc.UseVisualStyleBackColor = false;
            this.btnSubmitDoc.Click += new System.EventHandler(this.btnSubmitDoc_Click);
            // 
            // btnCheckResults
            // 
            this.btnCheckResults = new System.Windows.Forms.Button();
            this.btnCheckResults.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnCheckResults.FlatAppearance.BorderSize = 1;
            this.btnCheckResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckResults.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCheckResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(128)))), ((int)(((byte)(237)))));
            this.btnCheckResults.Location = new System.Drawing.Point(16, 160);
            this.btnCheckResults.Name = "btnCheckResults";
            this.btnCheckResults.Size = new System.Drawing.Size(238, 34);
            this.btnCheckResults.Text = "Check Results";
            this.btnCheckResults.UseVisualStyleBackColor = false;
            // Keep the button visible and enabled so users can always check status;
            // the click handler will validate whether submissions/evaluation exist.
            this.btnCheckResults.Enabled = true;
            this.btnCheckResults.Click += new System.EventHandler(this.btnCheckResults_Click);
            // 
            // lblDocStatus
            // 
            this.lblDocStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDocStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
            this.lblDocStatus.Location = new System.Drawing.Point(16, 149);
            this.lblDocStatus.Name = "lblDocStatus";
            this.lblDocStatus.Size = new System.Drawing.Size(238, 18);
            this.lblDocStatus.Text = "Not submitted";
            // 
            // lblTeamHeader
            // 
            this.lblTeamHeader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTeamHeader.AutoSize = true;
            this.lblTeamHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTeamHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTeamHeader.Location = new System.Drawing.Point(25, 428);
            this.lblTeamHeader.Name = "lblTeamHeader";
            this.lblTeamHeader.Size = new System.Drawing.Size(200, 25);
            this.lblTeamHeader.Text = "Your Group Members";
            // 
            // dgvGroupMembers
            // 
            this.dgvGroupMembers.AllowUserToAddRows = false;
            this.dgvGroupMembers.AllowUserToDeleteRows = false;
            this.dgvGroupMembers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGroupMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGroupMembers.BackgroundColor = System.Drawing.Color.White;
            this.dgvGroupMembers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGroupMembers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGroupMembers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvGroupMembers.ColumnHeadersHeight = 40;
            this.dgvGroupMembers.EnableHeadersVisualStyles = false;
            this.dgvGroupMembers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(242)))), ((int)(((byte)(246)))));
            this.dgvGroupMembers.Location = new System.Drawing.Point(25, 465);
            this.dgvGroupMembers.Name = "dgvGroupMembers";
            this.dgvGroupMembers.ReadOnly = true;
            this.dgvGroupMembers.RowHeadersVisible = false;
            this.dgvGroupMembers.RowTemplate.Height = 35;
            this.dgvGroupMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGroupMembers.Size = new System.Drawing.Size(840, 175);
            // Configure DGV custom rendering aesthetics 
            this.dgvGroupMembers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.dgvGroupMembers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvGroupMembers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.dgvGroupMembers.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvGroupMembers.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(53)))), ((int)(((byte)(66)))));
            this.dgvGroupMembers.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(185)))), ((int)(((byte)(255)))));
            this.dgvGroupMembers.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1150, 750);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "Form4";
            this.Text = "Student Enterprise Workspace";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StudentDashboard_FormClosed);
            this.Load += new System.EventHandler(this.Form4_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlProfile.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlMainContent.PerformLayout();
            this.grpProjectDetails.ResumeLayout(false);
            this.grpProjectDetails.PerformLayout();
            this.pnlAdvisorCard.ResumeLayout(false);
            this.pnlAdvisorCard.PerformLayout();
            this.grpSubmissions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroupMembers)).EndInit();
            this.ResumeLayout(false);

            // place logout button at bottom of sidebar after all layout measured
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(77)))), ((int)(((byte)(75)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(30, this.pnlSidebar.Height - 70);
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 40);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // place logout button at bottom of sidebar after all layout measured
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(77)))), ((int)(((byte)(75)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(30, this.pnlSidebar.Height - 70);
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 40);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.pnlSidebar.Controls.Add(this.btnLogout);
        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblPortalTitle;
        private System.Windows.Forms.Label lblGroupDisplay;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblStudentEmail;
        private System.Windows.Forms.Label lblStudentProgram;
        private System.Windows.Forms.Label lblStudentRoll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblProjectTitle;
        // Note: btnLogout created dynamically at runtime after layout
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.GroupBox grpProjectDetails;
        private System.Windows.Forms.TextBox txtProjectDesc;
        private System.Windows.Forms.Label lblDeadlineHeader;
        private System.Windows.Forms.Label lblDeadlineDisplay;
        private System.Windows.Forms.Panel pnlAdvisorCard;
        private System.Windows.Forms.Label lblAdvisorHeader;
        private System.Windows.Forms.Label lblAdvisorName;
        private System.Windows.Forms.Label lblAdvisorEmail;
        private System.Windows.Forms.GroupBox grpSubmissions;
        private System.Windows.Forms.Button btnSubmitProposal;
        private System.Windows.Forms.Label lblProposalStatus;
        private System.Windows.Forms.Button btnSubmitDoc;
        private System.Windows.Forms.Label lblDocStatus;
        private System.Windows.Forms.Label lblTeamHeader;
        private System.Windows.Forms.DataGridView dgvGroupMembers;
        private System.Windows.Forms.Button btnCheckResults;
        private System.Windows.Forms.Button btnLogout;
    }
}