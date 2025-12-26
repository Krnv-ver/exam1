using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private static readonly TimeSpan DayStart = new TimeSpan(7, 0, 0);
        private static readonly TimeSpan DayEnd = new TimeSpan(21, 0, 0);
        private const int ThresholdDay = 2500;
        private const int ThresholdNight = 500;

        private readonly DispatcherTimer Timer = new DispatcherTimer();
        private DateTime SimTime;

        private bool Auto = true;
        private bool LightOn = false;

        private readonly Random rnd = new Random();

        private readonly ObservableCollection<LogRow> Log = new ObservableCollection<LogRow>();
        private readonly ObservableCollection<string> Events = new ObservableCollection<string>();

        public MainWindow()
        {
            InitializeComponent();

            GridLog.ItemsSource = Log;
            ListEvents.ItemsSource = Events;

            SimTime = DateTime.Now;

            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += (_, __) => Tick10Minutes();
            Timer.Start();

            AddEvent("Старт системы.");
            UpdateUiBasics();
        }

        private void Tick10Minutes()
        {
            SimTime = SimTime.AddMinutes(10);

            bool isDay = IsDay(SimTime.TimeOfDay);
            int threshold = isDay ? ThresholdDay : ThresholdNight;

            int osvVn = isDay ? rnd.Next(1500, 6000) : rnd.Next(0, 900);

            int baseUsr = isDay ? rnd.Next(800, 3500) : rnd.Next(0, 700);
            int lampBoost = LightOn ? (isDay ? 600 : 300) : 0;
            int osvUsr = Clamp(baseUsr + lampBoost, 0, 7000);

            string eventText = "—";
            if (Auto && osvUsr > threshold)
            {
                if (LightOn) 
                {
                    LightOn = false;
                    eventText = "Tsv_off (выкл по порогу)";
                    AddEvent($"{SimTime:HH:mm:ss} — Tsv_off — Превышение {threshold} лк");
                }
                else
                {
                    eventText = "Порог превышен (свет уже выкл)";
                }
            }

            Log.Insert(0, new LogRow
            {
                DateTime = SimTime.ToString("dd-MM-yyyy HH:mm:ss"),
                OsvVn = osvVn.ToString(),
                OsvUsr = osvUsr.ToString(),
                LightState = LightOn ? "ВКЛ" : "ВЫКЛ",
                EventText = eventText
            });

            if (Log.Count > 120) Log.RemoveAt(Log.Count - 1);

            TxtOsvVn.Text = $"{osvVn} лк";
            TxtOsvUsr.Text = $"{osvUsr} лк";
            TxtThreshold.Text = $"{threshold} лк";

            TxtLightState.Text = LightOn ? "ВКЛ" : "ВЫКЛ";
            TxtReason.Text = Auto ? "Причина: Авто (выкл по порогу)" : "Причина: Ручной режим";

            TxtMode.Text = isDay ? "ДЕНЬ" : "НОЧЬ";
            TxtNow.Text = SimTime.ToString("dd-MM-yyyy HH:mm:ss");
            TxtUpdated.Text = $"Данные обновлены: {DateTime.Now:HH:mm:ss}";
        }

        private static bool IsDay(TimeSpan t) => t >= DayStart && t < DayEnd;

        private static int Clamp(int v, int min, int max) => v < min ? min : (v > max ? max : v);

        private void AddEvent(string text)
        {
            Events.Insert(0, text);
            if (Events.Count > 200) Events.RemoveAt(Events.Count - 1);
        }

        private void UpdateUiBasics()
        {
            ChkAuto.IsChecked = Auto;
            TxtLightState.Text = LightOn ? "ВКЛ" : "ВЫКЛ";
            TxtReason.Text = Auto ? "Причина: Авто (выкл по порогу)" : "Причина: Ручной режим";
        }

        private void ChkAuto_Checked(object sender, RoutedEventArgs e)
        {
            Auto = true;
            AddEvent($"{SimTime:HH:mm:ss} — Авто-режим ВКЛ");
            UpdateUiBasics();
        }

        private void ChkAuto_Unchecked(object sender, RoutedEventArgs e)
        {
            Auto = false;
            AddEvent($"{SimTime:HH:mm:ss} — Авто-режим ВЫКЛ");
            UpdateUiBasics();
        }

        private void BtnOn_Click(object sender, RoutedEventArgs e)
        {
            LightOn = true;
            AddEvent($"{SimTime:HH:mm:ss} — Tsv_on — Ручное включение");
            UpdateUiBasics();
        }

        private void BtnOff_Click(object sender, RoutedEventArgs e)
        {
            LightOn = false;
            AddEvent($"{SimTime:HH:mm:ss} — Tsv_off — Ручное выключение");
            UpdateUiBasics();
        }
    }

    public class LogRow
    {
        public string DateTime { get; set; } = "";
        public string OsvVn { get; set; } = "";
        public string OsvUsr { get; set; } = "";
        public string LightState { get; set; } = "";
        public string EventText { get; set; } = "";
    }
}
