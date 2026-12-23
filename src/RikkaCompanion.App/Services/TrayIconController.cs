using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Forms=System.Windows.Forms;
using RikkaCompanion.App.Interaction;
using System.Drawing;

namespace RikkaCompanion.App.Services
{
    public class TrayIconController
    {
        private readonly Window _window;

        private readonly Forms.NotifyIcon _notifyIcon;//系统托盘图标对象

        public TrayIconController(Window window)
        {
            
            _window = window;
            _notifyIcon = new Forms.NotifyIcon();
            _notifyIcon.Icon = SystemIcons.Application;
            _notifyIcon.Text = "Rikka Companion";
            _notifyIcon.Visible = true;
            TrayIconMenu();

        }
        private void TrayIconMenu()
        {
            Forms.ContextMenuStrip contextMenu = new ContextMenuStrip();
            Forms.ToolStripMenuItem topItem = new ToolStripMenuItem("Top");
            Forms.ToolStripMenuItem hideItem = new ToolStripMenuItem("Hide");
            Forms.ToolStripMenuItem closeItem = new ToolStripMenuItem("Close");
            topItem.Click += (sender, e) =>
            {
                _window.Topmost = !_window.Topmost;
            };
            hideItem.Click += (sender, e) =>
            {
                _window.Hide();
            };
            closeItem.Click += (sender, e) =>
            {
                _window.Close();
            };

            contextMenu.Items.Add(topItem);
            contextMenu.Items.Add(hideItem);
            contextMenu.Items.Add(closeItem);
            _notifyIcon.ContextMenuStrip = contextMenu;
            
        }
    }
}
