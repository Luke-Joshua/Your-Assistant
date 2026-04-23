using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class RSS_Feed : Form
    {
        public RSS_Feed()
        {
            InitializeComponent();
        }
    }

    public class Weather
    {
        public static string WeatherNow()
        {
            return "";
        }

        public static void SayWeather()
        {
            Form2.Say(WeatherNow());
        }

        public static string TomorrowsWeather()
        {
            return "";
        }

        public static void SayTomorrowsWeather()
        {
            Form2.Say(TomorrowsWeather());
        }

        public static string TemperatureNow()
        {
            return "";
        }

        public static void SayTemperature()
        {
            Form2.Say(TemperatureNow());
        }

        public static string WindSpeedNow()
        {
            return "";
        }

        public static void SayWindSpeed()
        {
            Form2.Say(WindSpeedNow());
        }

        public static void UpdateWeather(bool talk)
        {

        }
    }
}
