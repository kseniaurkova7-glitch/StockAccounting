namespace StockAccounting.Forms
{
    /// <summary>
    /// Единообразные окна сообщений для всех форм программы.
    /// </summary>
    public static class Messages
    {
        private const string Caption = "Учет товародвижения";

        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string text)
        {
            MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowError(string text)
        {
            MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Запрос подтверждения необратимого действия.</summary>
        public static bool Confirm(string text)
        {
            DialogResult answer = MessageBox.Show(text, Caption,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            return answer == DialogResult.Yes;
        }
    }
}
