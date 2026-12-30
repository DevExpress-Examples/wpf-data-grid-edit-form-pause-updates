using DevExpress.Mvvm;
using DevExpress.Xpf.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace LockOnRowEdit_CodeBehind {
    public class DataItem : BindableBase {
        public int Id { get => GetValue<int>(); set => SetValue(value); }
        public string Name { get => GetValue<string>(); set => SetValue(value); }
        public int Value { get => GetValue<int>(); set => SetValue(value); }
        public bool ShouldUpdate { get => GetValue<bool>(); set => SetValue(value); }

        public DataItem(Random random, int id) {
            Id = id;
            Name = $"Item {id}";
            Value = random.Next(1, 100);
            ShouldUpdate = true;
        }
    }
    public partial class MainWindow : Window {
        List<DataItem> data;

        DispatcherTimer updateTimer;

        bool updatesLocker;

        Random random;

        public MainWindow() {
            InitializeComponent();
            random = new Random();
            grid.ItemsSource = data = new List<DataItem>(Enumerable.Range(0, 20).Select(i => new DataItem(random, i)));
            updateTimer = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(1) };
            updateTimer.Tick += UpdateRows;
            updateTimer.Start();
        }

        private void OnRowEditStarted(object sender, RowEditStartedEventArgs e) => updatesLocker = true;

        private void OnRowEditFinished(object sender, RowEditFinishedEventArgs e) => updatesLocker = false;

        void UpdateRows(object sender, EventArgs e) {
            if(!updatesLocker) {
                var row = data[random.Next(0, data.Count)];
                if(row.ShouldUpdate) {
                    row.Value = random.Next(1, 100);
                }
            }
        }
    }
}
