using System.Resources;
using System.Windows.Forms;
 

namespace APP_3Phase
{
    public partial class LNGLabel : Label
    {
        private string translationKey;
        public LNGLabel()
        { 
        }

       
        public string TranslationKey
        {
            get { return translationKey; }
            set
            {
                translationKey = value;
                if (string.IsNullOrEmpty(translationKey))
                    return;
                ResourceManager resourceManager = new ResourceManager("LNGAppControl.Properties.Resources", System.Reflection.Assembly.GetExecutingAssembly());
                this.Text = resourceManager.GetString(translationKey);
            }
        } 
    }
}
