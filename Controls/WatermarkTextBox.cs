using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DentalScheduler.Controls   // usa tu namespace raíz
{
    /// <summary>
    /// TextBox con texto de sugerencia (placeholder) para .NET Framework 4.8
    /// </summary>
    public class WatermarkTextBox : TextBox
    {
        private const int EM_SETCUEBANNER = 0x1501;

        private string _placeholder = "";

        [Category("Appearance")]
        [Description("Texto mostrado cuando la caja está vacía.")]
        public string Placeholder
        {
            get => _placeholder;
            set
            {
                _placeholder = value ?? "";
                SetPlaceholder();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetPlaceholder();      // aplica tras crear el Handle
        }

        private void SetPlaceholder()
        {
            if (IsHandleCreated)
            {
                NativeMethods.SendMessage(Handle,
                                          EM_SETCUEBANNER,
                                          (IntPtr)1,        // mostrar también si tiene el foco
                                          _placeholder);
            }
        }

        private static class NativeMethods
        {
            [DllImport("user32.dll", CharSet = CharSet.Unicode)]
            internal static extern IntPtr SendMessage(
                IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        }
    }
}

