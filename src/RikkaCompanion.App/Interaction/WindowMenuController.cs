using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using WpfContextMenu = System.Windows.Controls.ContextMenu;
using WpfMenuItem = System.Windows.Controls.MenuItem;


namespace RikkaCompanion.App.Interaction
{
    public class WindowMenuController
    {
        private readonly Window _window;
        public WindowMenuController(Window window)
        {
            _window= window;
            WpfContextMenu menu = new WpfContextMenu();

            WpfMenuItem top = new WpfMenuItem() { Header = "Top" };
            WpfMenuItem hide = new WpfMenuItem() { Header = "Hide" };
            WpfMenuItem close = new WpfMenuItem() { Header = "Close" };

            //订阅菜单的点击事件
            top.Click += MenuItemClick;
            hide.Click += MenuItemClick;
            close.Click += MenuItemClick;
            menu.Items.Add(top);    
            menu.Items.Add(hide);
            menu.Items.Add(close);
            _window.ContextMenu = menu;
        }

        
        

        

        public void MenuItemClick(object sender, RoutedEventArgs e)
        {
            if (sender is WpfMenuItem menuItem)
            {
                switch (menuItem.Header.ToString())
                {
                    case "Top":
                        _window.Topmost = !_window.Topmost;
                        break;
                    case "Hide":
                        _window.Hide();
                        break;
                    case "Close":
                        _window.Close();
                        break;
                        //case "Maximize":
                        //    _window.WindowState = WindowState.Maximized;
                        //    break;
                        //case "Restore":
                        //    _window.WindowState = WindowState.Normal;
                        //    break;
                }
            }
        }
    }
    
}
