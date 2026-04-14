using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace TY2309_97.Helper
{
    public enum DeviceState
    {
        Wait,
        Burn,
        Test,
        OK,
        NG,
        Error
    }

    public class DeviceStateHelper
    {
        public static DeviceState GetDeviceState(DependencyObject obj)
        {
            return (DeviceState)obj.GetValue(DeviceStateProperty);
        }

        public static void SetDeviceState(DependencyObject obj, DeviceState value)
        {
            obj.SetValue(DeviceStateProperty, value);
        }

        // Using a DependencyProperty as the backing store for DeviceState.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DeviceStateProperty =
            DependencyProperty.RegisterAttached("DeviceState", typeof(DeviceState), typeof(DeviceStateHelper), new PropertyMetadata());
    }

}
