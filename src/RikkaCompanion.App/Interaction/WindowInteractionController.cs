using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace RikkaCompanion.App.Interaction
{
    public class WindowInteractionController
    {
        private readonly Window _window;

        public WindowInteractionController(Window window)
        {
            _window = window;
            _window.MouseLeftButtonDown +=OnMouseLeftButtonDown;
        }

        private void OnMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                _window.DragMove();
            }
        }
    }
}
