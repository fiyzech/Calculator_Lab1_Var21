
namespace System.Windows.Forms
{
    public enum MessageBoxButtons { OK }
    public enum MessageBoxIcon { Error }

    public static class MessageBox
    {
        public static object Show(string text, string caption,
                                  MessageBoxButtons buttons, MessageBoxIcon icon) => null;
    }
}
