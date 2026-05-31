using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace semester_project
{
    public partial class Form4 : Form
    {
        private readonly string _studentIdentifier;
        private string _currentGroupId;

        public Form4(string identifier)
        {
            InitializeComponent();
            this._studentIdentifier = identifier;
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadStudentDashboardData();
            // Defensive runtime fix: ensure the Check Results button is visible and not obscured
            try
            {
                if (this.btnCheckResults != null)
                {
                    // ensure it's part of the submissions group
                    if (this.grpSubmissions != null && !this.grpSubmissions.Controls.Contains(this.btnCheckResults))
                        this.grpSubmissions.Controls.Add(this.btnCheckResults);

                    this.btnCheckResults.Visible = true;
                    this.btnCheckResults.Enabled = true;
                    this.btnCheckResults.Size = new System.Drawing.Size(238, 34);
                    this.btnCheckResults.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
                    this.btnCheckResults.Location = new System.Drawing.Point(16, 160);
                    this.btnCheckResults.BringToFront();
                }
            }
            catch { /* if control not present for any reason, ignore */ }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                new Form2().Show();
            }
        }

        private void LoadStudentDashboardData()
        {
            var parameters = new Dictionary<string, object> { { "@ID", _studentIdentifier } };

            string query = @"
                SELECT s.Name AS StudentName, s.RollNo AS StudentRoll, s.Program AS StudentProgram, s.Email AS StudentEmail,
                       p.Title, p.Description, p.Deadline, s.GroupID, adv.Name AS AdvisorName, adv.Email AS AdvisorEmail
                FROM Students s
                LEFT JOIN Projects p ON s.GroupID = p.GroupID
                LEFT JOIN Groups g ON s.GroupID = g.GroupID
                LEFT JOIN Advisors adv ON g.AdvisorID = adv.AdvisorID
                WHERE s.RollNo = @ID OR s.Email = @ID";

            try
            {
                DataTable dt = DatabaseHelper.GetDataTable(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    _currentGroupId = row["GroupID"]?.ToString();
                    UpdateUI(row);
                    LoadTeamMembers();
                    LoadSubmissionStatus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateUI(DataRow row)
        {
            lblGroupDisplay.Text = string.IsNullOrEmpty(_currentGroupId) ? "No Group Assigned" : $"Group ID: {_currentGroupId}";
            lblProjectTitle.Text = row["Title"] != DBNull.Value ? row["Title"].ToString() : "Project Not Assigned";
            txtProjectDesc.Text = row["Description"] != DBNull.Value ? row["Description"].ToString() : "No description available.";
            lblDeadlineDisplay.Text = row["Deadline"] != DBNull.Value ? Convert.ToDateTime(row["Deadline"]).ToString("dd MMM yyyy") : "N/A";

            lblAdvisorName.Text = row["AdvisorName"] != DBNull.Value ? row["AdvisorName"].ToString() : "Unassigned";
            lblAdvisorEmail.Text = row["AdvisorEmail"] != DBNull.Value ? row["AdvisorEmail"].ToString() : "";

            try
            {
                if (row.Table.Columns.Contains("StudentName") && row["StudentName"] != DBNull.Value)
                    lblStudentName.Text = row["StudentName"].ToString();
                if (row.Table.Columns.Contains("StudentRoll") && row["StudentRoll"] != DBNull.Value)
                    lblStudentRoll.Text = $"Roll: {row["StudentRoll"]}";
                if (row.Table.Columns.Contains("StudentProgram") && row["StudentProgram"] != DBNull.Value)
                    lblStudentProgram.Text = row["StudentProgram"].ToString();
                if (row.Table.Columns.Contains("StudentEmail") && row["StudentEmail"] != DBNull.Value)
                    lblStudentEmail.Text = row["StudentEmail"].ToString();
            }
            catch { /* Non-critical; ignore */ }
        }

        private void LoadTeamMembers()
        {
            if (string.IsNullOrEmpty(_currentGroupId)) return;

            string query = "SELECT RollNo AS [Roll Number], Name AS [Name], Program AS [Program], Email AS [Email Address] FROM Students WHERE GroupID = @GID AND RollNo != @ID AND Email != @ID";
            var pars = new Dictionary<string, object> { { "@GID", _currentGroupId }, { "@ID", _studentIdentifier } };
            dgvGroupMembers.DataSource = DatabaseHelper.GetDataTable(query, pars);
        }

        private void LoadSubmissionStatus()
        {
            if (string.IsNullOrEmpty(_currentGroupId)) return;

            string query = "SELECT ProposalDate, DocumentationDate FROM Submissions WHERE GroupID = @GID";
            DataTable dt = DatabaseHelper.GetDataTable(query, new Dictionary<string, object> { { "@GID", _currentGroupId } });

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["ProposalDate"] != DBNull.Value)
                    SetStatus(lblProposalStatus, Convert.ToDateTime(dt.Rows[0]["ProposalDate"]));
                if (dt.Rows[0]["DocumentationDate"] != DBNull.Value)
                    SetStatus(lblDocStatus, Convert.ToDateTime(dt.Rows[0]["DocumentationDate"]));

                // Enable Check Results only if both proposal and documentation have been submitted
                bool hasProposal = dt.Rows[0]["ProposalDate"] != DBNull.Value;
                bool hasDoc = dt.Rows[0]["DocumentationDate"] != DBNull.Value;
                btnCheckResults.Enabled = hasProposal && hasDoc;
            }
            else
            {
                btnCheckResults.Enabled = false;
            }
        }

        private void SetStatus(Label lbl, DateTime date)
        {
            lbl.Text = "Submitted: " + date.ToString("dd-MM-yyyy hh:mm tt");
            lbl.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113); // Clean emerald green
        }

        private void btnSubmitProposal_Click(object sender, EventArgs e) => SubmitFile("ProposalPath", "ProposalDate", lblProposalStatus);
        private void btnSubmitDoc_Click(object sender, EventArgs e) => SubmitFile("DocumentationPath", "DocumentationDate", lblDocStatus);

        private void SubmitFile(string pathCol, string dateCol, Label lbl)
        {
            if (string.IsNullOrEmpty(_currentGroupId))
            {
                MessageBox.Show("Group assignment required for submissions.", "Action Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "PDF Documents|*.pdf|Word Documents|*.docx|All Files|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string checkSql = "SELECT COUNT(*) FROM Submissions WHERE GroupID=@G";
                        int count = (int)DatabaseHelper.ExecuteScalar(checkSql, new Dictionary<string, object> { { "@G", _currentGroupId } });

                        string query = count == 0
                            ? $"INSERT INTO Submissions (GroupID, {pathCol}, {dateCol}) VALUES (@G, @P, GETDATE())"
                            : $"UPDATE Submissions SET {pathCol}=@P, {dateCol}=GETDATE() WHERE GroupID=@G";

                        DatabaseHelper.ExecuteNonQuery(query, new Dictionary<string, object> { { "@G", _currentGroupId }, { "@P", ofd.FileName } });
                        SetStatus(lbl, DateTime.Now);
                        // After any submission, re-check status and update Check Results availability
                        var subDt = DatabaseHelper.GetDataTable("SELECT ProposalDate, DocumentationDate FROM Submissions WHERE GroupID=@G", new Dictionary<string, object> { { "@G", _currentGroupId } });
                        if (subDt.Rows.Count > 0)
                        {
                            bool hasProposal = subDt.Rows[0]["ProposalDate"] != DBNull.Value;
                            bool hasDoc = subDt.Rows[0]["DocumentationDate"] != DBNull.Value;
                            btnCheckResults.Enabled = hasProposal && hasDoc;
                        }
                        MessageBox.Show("File submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Submission failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCheckResults_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentGroupId))
            {
                MessageBox.Show("No group assigned to check results.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // First ensure both proposal and documentation have been submitted
                var subDt = DatabaseHelper.GetDataTable("SELECT ProposalDate, DocumentationDate FROM Submissions WHERE GroupID=@G", new Dictionary<string, object> { { "@G", _currentGroupId } });
                bool hasProposal = false;
                bool hasDoc = false;
                if (subDt.Rows.Count > 0)
                {
                    hasProposal = subDt.Rows[0]["ProposalDate"] != DBNull.Value;
                    hasDoc = subDt.Rows[0]["DocumentationDate"] != DBNull.Value;
                }

                if (!hasProposal || !hasDoc)
                {
                    MessageBox.Show("Please complete your project submissions (proposal and documentation) before checking results.", "Complete Submissions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Now check Projects table for evaluation status and grade
                var projDt = DatabaseHelper.GetDataTable("SELECT EvaluationStatus, Grade FROM Projects WHERE GroupID=@G", new Dictionary<string, object> { { "@G", _currentGroupId } });
                if (projDt.Rows.Count == 0)
                {
                    MessageBox.Show("No project record found for your group.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var prow = projDt.Rows[0];
                string evalStatus = prow.Table.Columns.Contains("EvaluationStatus") && prow["EvaluationStatus"] != DBNull.Value ? prow["EvaluationStatus"].ToString() : "Pending";
                if (!string.Equals(evalStatus, "Evaluated", StringComparison.OrdinalIgnoreCase) && !string.Equals(evalStatus, "Completed", StringComparison.OrdinalIgnoreCase) && !string.Equals(evalStatus, "Graded", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Result coming soon. Advisor has not evaluated your project yet.", "Pending Evaluation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string grade = prow.Table.Columns.Contains("Grade") && prow["Grade"] != DBNull.Value ? prow["Grade"].ToString() : "N/A";
                MessageBox.Show($"Grade: {grade}", "Evaluation Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not retrieve results: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StudentDashboard_FormClosed(object sender, FormClosedEventArgs e) => Application.Exit();
    }
}