namespace TimeWPF
{
    using System;
    using System.Windows;
    using System.Windows.Controls;
    using TimeWPF.Models;

    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Time currentTime;
        private Time compareTime;

        public MainWindow()
        {
            this.InitializeComponent();
            this.currentTime = null;
            this.compareTime = null;
            this.AddLog("Программа запущена. Создайте объект Time.");
        }

        private void AddLog(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            this.txtLog.Text += $"[{timestamp}] {message}{Environment.NewLine}";
            this.txtLog.ScrollToEnd();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            this.AddLog($"ОШИБКА: {message}");
        }

        private void ShowInfo(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            this.AddLog($"ИНФОРМАЦИЯ: {message}");
        }

        private Time GetCurrentTimeOrShowError()
        {
            if (this.currentTime == null)
            {
                this.ShowError("Сначала создайте объект Time!");
                return null;
            }

            return this.currentTime;
        }

        private bool ValidateTimeInput(string hoursText, string minutesText, out byte hours, out byte minutes)
        {
            hours = 0;
            minutes = 0;

            if (string.IsNullOrWhiteSpace(hoursText) || string.IsNullOrWhiteSpace(minutesText))
            {
                this.ShowError("Поля часов и минут не могут быть пустыми");
                return false;
            }

            if (!byte.TryParse(hoursText, out hours))
            {
                this.ShowError($"Некорректный формат часов: '{hoursText}'. Введите число от 0 до 23");
                return false;
            }

            if (!byte.TryParse(minutesText, out minutes))
            {
                this.ShowError($"Некорректный формат минут: '{minutesText}'. Введите число от 0 до 59");
                return false;
            }

            try
            {
                this.currentTime = new Time(hours, minutes);
                return true;
            }
            catch (ArgumentException ex)
            {
                this.ShowError(ex.Message);
                return false;
            }
        }

        private bool ValidateCompareTimeInput(string hoursText, string minutesText, out byte hours, out byte minutes)
        {
            hours = 0;
            minutes = 0;

            if (string.IsNullOrWhiteSpace(hoursText) || string.IsNullOrWhiteSpace(minutesText))
            {
                this.ShowError("Поля часов и минут для сравнения не могут быть пустыми");
                return false;
            }

            if (!byte.TryParse(hoursText, out hours))
            {
                this.ShowError($"Некорректный формат часов для сравнения: '{hoursText}'. Введите число от 0 до 23");
                return false;
            }

            if (!byte.TryParse(minutesText, out minutes))
            {
                this.ShowError($"Некорректный формат минут для сравнения: '{minutesText}'. Введите число от 0 до 59");
                return false;
            }

            return true;
        }

        private void UpdateCreatedTimeDisplay()
        {
            if (this.currentTime != null)
            {
                this.txtCreatedTime.Text = this.currentTime.ToString();
                this.AddLog($"Текущее время установлено: {this.currentTime}");
            }
            else
            {
                this.txtCreatedTime.Text = "Не создано";
            }
        }

        private void BtnCreateTime_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                byte hours, minutes;
                if (this.ValidateTimeInput(this.txtHours.Text, this.txtMinutes.Text, out hours, out minutes))
                {
                    this.UpdateCreatedTimeDisplay();
                    this.ShowInfo($"Время {this.currentTime} успешно создано!");
                }
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnCreateDefault_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.currentTime = new Time(0, 0);
                this.txtHours.Text = "0";
                this.txtMinutes.Text = "0";
                this.UpdateCreatedTimeDisplay();
                this.ShowInfo($"Создано время по умолчанию: {this.currentTime}");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnSubtractMinutes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Time time = this.GetCurrentTimeOrShowError();
                if (time == null)
                {
                    return;
                }

                string input = this.txtSubtractMinutes.Text;
                if (string.IsNullOrWhiteSpace(input))
                {
                    this.ShowError("Введите количество минут для вычитания");
                    return;
                }

                if (!uint.TryParse(input, out uint minutesToSubtract))
                {
                    this.ShowError($"Некорректный формат: '{input}'. Введите целое положительное число");
                    return;
                }

                Time result = time.SubtractMinutes(minutesToSubtract);
                this.txtSubtractResult.Text = $"Результат: {result}";
                this.AddLog($"Вычитание {minutesToSubtract} мин: {time} - {minutesToSubtract} = {result}");
                this.ShowInfo($"Результат вычитания: {result}");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnUnaryNot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Time time = this.GetCurrentTimeOrShowError();
                if (time == null)
                {
                    return;
                }

                Time result = !time;
                this.txtUnaryResult.Text = $"Результат: {result}";
                this.AddLog($"Операция !: {time} → {result}");
                this.ShowInfo($"Обнуление времени: {result}");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnUnaryDecrement_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Time time = this.GetCurrentTimeOrShowError();
                if (time == null)
                {
                    return;
                }

                Time result = --time;
                this.txtUnaryResult.Text = $"Результат: {result}";
                this.AddLog($"Операция --: {time} → {result}");
                this.ShowInfo($"Обнуление минут: {result}");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnCastToByte_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Time time = this.GetCurrentTimeOrShowError();
                if (time == null)
                {
                    return;
                }

                byte hours = time;
                this.txtCastResult.Text = $"Результат: {hours} часов";
                this.AddLog($"Неявное приведение к byte: {time} → {hours}");
                this.ShowInfo($"Количество часов: {hours}");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnCastToBool_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Time time = this.GetCurrentTimeOrShowError();
                if (time == null)
                {
                    return;
                }

                bool isNonZero = (bool)time;
                string resultText = isNonZero ? "true (время не равно нулю)" : "false (время равно нулю)";
                this.txtCastResult.Text = $"Результат: {resultText}";
                this.AddLog($"Явное приведение к bool: {time} → {isNonZero}");
                this.ShowInfo($"Время {(isNonZero ? "не равно" : "равно")} нулю");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnCompare_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Time time1 = this.GetCurrentTimeOrShowError();
                if (time1 == null)
                {
                    return;
                }

                byte hours2, minutes2;
                if (!this.ValidateCompareTimeInput(this.txtCompareHours.Text, this.txtCompareMinutes.Text, out hours2, out minutes2))
                {
                    return;
                }

                try
                {
                    this.compareTime = new Time(hours2, minutes2);
                }
                catch (ArgumentException ex)
                {
                    this.ShowError(ex.Message);
                    return;
                }

                bool areEqual = time1 == this.compareTime;
                bool areNotEqual = time1 != this.compareTime;

                string resultText = $"{time1} и {this.compareTime}: " +
                                   $"== {areEqual}, != {areNotEqual}";
                this.txtCompareResult.Text = $"Результат: {resultText}";
                this.AddLog($"Сравнение: {time1} {(areEqual ? "==" : "!=")} {this.compareTime}");
                this.ShowInfo(resultText);
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.txtLog.Clear();
                this.AddLog("Журнал очищен");
                this.ShowInfo("Журнал успешно очищен");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }

        private void BtnResetAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.currentTime = null;
                this.compareTime = null;
                this.txtHours.Clear();
                this.txtMinutes.Clear();
                this.txtSubtractMinutes.Clear();
                this.txtSubtractResult.Text = "Результат: ";
                this.txtUnaryResult.Text = "Результат: ";
                this.txtCastResult.Text = "Результат: ";
                this.txtCompareResult.Text = "Результат: ";
                this.txtCompareHours.Clear();
                this.txtCompareMinutes.Clear();
                this.UpdateCreatedTimeDisplay();
                this.txtLog.Clear();
                this.AddLog("Все данные сброшены");
                this.ShowInfo("Все данные успешно сброшены");
            }
            catch (Exception ex)
            {
                this.ShowError($"Необработанная ошибка: {ex.Message}");
            }
        }
    }
}