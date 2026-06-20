using System;
using System.IO;
using System.Windows.Forms;

namespace FAMS.BL
{
    public class DatabaseBackupService
    {
        public void BackupDatabase()
        {
            try
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "SQL Backup|*.bak";
                    dlg.FileName = string.Format("FAMS_Backup_{0:yyyyMMdd_HHmm}.bak", DateTime.Now);
                    if (dlg.ShowDialog() != DialogResult.OK) return;

                    // Uses sqlcmd to backup — requires SQL Server tools on machine
                    string cmd = string.Format(
                        "BACKUP DATABASE [FAMS] TO DISK='{0}' WITH FORMAT, INIT, NAME='FAMS Backup'", dlg.FileName);
                    FAMS.DL.DatabaseManager.Instance.ExecuteNonQuery(cmd);
                    MessageBox.Show("Backup created successfully!\n" + dlg.FileName,
                        "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
