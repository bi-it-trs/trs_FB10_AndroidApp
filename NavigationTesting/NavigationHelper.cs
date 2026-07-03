using System;
using System.Collections.Generic;
using System.Text;

namespace NavigationTesting
{
    public static class NavigationHelper
    {
        public static async Task GoToPage1()
        {
            await Shell.Current.GoToAsync(nameof(Page1));
        }
        public static async Task GoToPage2()
        {
            await Shell.Current.GoToAsync(nameof(Page2));
        }
        public static async Task GoToMainPage()
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
        public static async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
