using System;
using System.Windows;
using System.IO;
using System.Configuration;

namespace DailyPlanner
{
    public partial class App : Application
    {
        private const string ThemeSettingKey = "ApplicationTheme";

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 从配置文件加载主题
            string themePath = LoadThemeSetting();

            if (!string.IsNullOrEmpty(themePath))
            {
                try
                {
                    var themeUri = new Uri(themePath, UriKind.Relative);

                    // 检查主题文件是否存在
                    if (File.Exists(themeUri.OriginalString))
                    {
                        var theme = new ResourceDictionary { Source = themeUri };
                        Current.Resources.MergedDictionaries.Add(theme);
                    }
                    else
                    {
                        // 如果主题文件不存在，使用默认主题
                        LoadDefaultTheme();
                    }
                }
                catch (Exception ex)
                {
                    // 如果主题加载失败，使用默认主题
                    Console.WriteLine($"加载主题失败: {ex.Message}");
                    LoadDefaultTheme();
                }
            }
            else
            {
                // 如果没有保存的主题设置，使用默认主题
                LoadDefaultTheme();
            }
        }

        private string LoadThemeSetting()
        {
            try
            {
                // 使用应用程序配置文件保存主题设置
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);
                if (config.AppSettings.Settings[ThemeSettingKey] != null)
                {
                    return config.AppSettings.Settings[ThemeSettingKey].Value;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取主题设置失败: {ex.Message}");
            }
            return null;
        }

        public static void SaveThemeSetting(string themePath)
        {
            try
            {
                // 使用应用程序配置文件保存主题设置
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);

                if (config.AppSettings.Settings[ThemeSettingKey] == null)
                {
                    config.AppSettings.Settings.Add(ThemeSettingKey, themePath);
                }
                else
                {
                    config.AppSettings.Settings[ThemeSettingKey].Value = themePath;
                }

                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存主题设置失败: {ex.Message}");
            }
        }

        private void LoadDefaultTheme()
        {
            try
            {
                // 默认使用浅色主题
                var defaultThemeUri = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
                var defaultTheme = new ResourceDictionary { Source = defaultThemeUri };
                Current.Resources.MergedDictionaries.Add(defaultTheme);

                // 保存默认主题设置
                SaveThemeSetting(defaultThemeUri.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载默认主题失败: {ex.Message}");
            }
        }
    }
}