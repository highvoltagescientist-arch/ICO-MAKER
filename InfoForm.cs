using System;
using System.Reflection;
using System.Windows.Forms;

namespace ICO_EDITOR
{
    public partial class InfoForm : Form
    {
        private static InfoForm _instance;

        public static void ShowSingleton()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new InfoForm();
                _instance.Show();
            }
            else
            {
                _instance.BringToFront();
                _instance.Activate();
            }
        }

        private InfoForm()
        {
            InitializeComponent();
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            labelVersion.Text = "Version: " + version;
            this.FormClosed += InfoForm_FormClosed;
        }

        private void InfoForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }

        private void InfoForm_Load(object sender, EventArgs e)
        {

        }
    }
}
