using Microsoft.Playwright;

namespace TestProject2
{
    public static class CustomUtilities
    {
        public static async Task FillText(ILocator locator, string text)
        {
            try
            {
                await locator.ClearAsync();
                await locator.FillAsync(text);
            }
            catch (Exception ex)
            {
                throw new Exception($"clear and fill failed as the element is {ex.Message}");
            }
        }
        public static async Task ClearAndFillText(this ILocator locator,string text)
        {
            try
            {
                await locator.ClearAsync();
                await locator.FillAsync(text);
            }
            catch (Exception ex)
            {
                throw new Exception($"clear and fill failed as the element is {ex.Message}");
            }
        }

        public static async Task SelectByText(this ILocator locator, string text)
        {
            try
            {
                await locator.SelectOptionAsync(new SelectOptionValue(){Label=text });
            }
            catch (Exception ex)
            {
                throw new Exception($"Select by text failed as the element{ex.Message}");
            }
        }

        public static async Task SelectByIndex(this ILocator locator, int index)
        {
            try
            {
                await locator.SelectOptionAsync(new SelectOptionValue() { Index = index });
            }
            catch (Exception ex)
            {
                throw new Exception($"select by index failed as the element is {ex.Message}");
            }
        }

        public static async Task SelectByValue(this ILocator locator, string text)
        {
            try
            {
                await locator.SelectOptionAsync(new SelectOptionValue() { Value = text }); ;
            }
            catch (Exception ex)
            {
                throw new Exception($"select by value failed as the element is {ex.Message}");
            }
        }

        public static async Task SelectByValues(this ILocator locator, IEnumerable<string> values)
        {
            try
            {
                await locator.SelectOptionAsync(values); 
            }
            catch (Exception ex)
            {
                throw new Exception($"select by value failed as the element is {ex.Message}");
            }
        }

        public static async Task Click(this ILocator locator)
        {
            try
            {
                await locator.ClickAsync(); 
            }
            catch (Exception ex)
            {
                throw new Exception($"clickin on element failed as {ex.Message}");
            }
        }

        public static async Task ClickUsingEvaluate(this ILocator locator)
        {
            try
            {
                await locator.EvaluateAsync("e=>e.click()");
            }
            catch (Exception ex)
            {
                throw new Exception($"clickin on element failed as {ex.Message}");
            }
        }
    }
}
