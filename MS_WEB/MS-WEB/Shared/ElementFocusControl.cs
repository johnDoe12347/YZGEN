using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MS_WEB.Shared
{
    public static class ElementFocusControl
    {
        public static async Task ArrowKeyHandle(KeyboardEventArgs e, List<ElementReference> buttonGroup, int currentIndex = 0)
        {

            if (buttonGroup.All(b => b.Context == null) || !(currentIndex < buttonGroup.Count))
                return;

            int newIndex = currentIndex;

            if (e.Key == "ArrowRight")
            {
                newIndex = (currentIndex + 1) % buttonGroup.Count;
            }
            else if (e.Key == "ArrowLeft")
            {
                newIndex = (currentIndex - 1 + buttonGroup.Count) % buttonGroup.Count;
            }

            if (newIndex != currentIndex)
            {
                await buttonGroup[newIndex].FocusAsync();
            }
            
        }
    }
}
