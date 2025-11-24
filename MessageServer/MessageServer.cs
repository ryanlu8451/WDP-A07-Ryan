using System.ServiceProcess;

namespace MessageServer
{
    public partial class MessageServer : ServiceBase
    {
        public MessageServer()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
        }

        protected override void OnStop()
        {
        }
    }
}
