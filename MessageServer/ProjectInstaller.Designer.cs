namespace MessageServer
{
    partial class ProjectInstaller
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.A07ServiceProcessInstaller = new System.ServiceProcess.ServiceProcessInstaller();
            this.A07ServiceInstaller = new System.ServiceProcess.ServiceInstaller();
            // 
            // A07ServiceProcessInstaller
            // 
            this.A07ServiceProcessInstaller.Account = System.ServiceProcess.ServiceAccount.LocalSystem;
            this.A07ServiceProcessInstaller.Password = null;
            this.A07ServiceProcessInstaller.Username = null;
            // 
            // A07ServiceInstaller
            // 
            this.A07ServiceInstaller.ServiceName = "A07Service";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.A07ServiceInstaller,
            this.A07ServiceProcessInstaller});

        }

        #endregion

        private System.ServiceProcess.ServiceProcessInstaller A07ServiceProcessInstaller;
        private System.ServiceProcess.ServiceInstaller A07ServiceInstaller;
    }
}