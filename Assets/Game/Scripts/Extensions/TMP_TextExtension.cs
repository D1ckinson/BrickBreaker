using TMPro;

namespace Assets.Game.Scripts.Extensions
{
    public static class TMP_TextExtension
    {
        public static void SetText(this TMP_Text text, int amount)
        {
            text.SetText(amount.ToString());
        }
    }
}
