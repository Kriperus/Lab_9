namespace TimeWPF.Models
{
    using System;

    /// <summary>
    /// Класс для представления времени с точностью до минут.
    /// </summary>
    public class Time
    {
        private byte hours;
        private byte minutes;

        /// <summary>
        /// Инициализирует новый экземпляр класса Time со значением 00:00.
        /// </summary>
        public Time()
        {
            this.hours = 0;
            this.minutes = 0;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса Time с указанными часами и минутами.
        /// </summary>
        /// <param name="hours">Часы (0-23).</param>
        /// <param name="minutes">Минуты (0-59).</param>
        /// <exception cref="ArgumentException">Выбрасывается при недопустимых значениях.</exception>
        public Time(byte hours, byte minutes)
        {
            this.Hours = hours;
            this.Minutes = minutes;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса Time из общего количества минут.
        /// </summary>
        /// <param name="totalMinutes">Общее количество минут.</param>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном значении.</exception>
        public Time(int totalMinutes)
        {
            if (totalMinutes < 0)
            {
                throw new ArgumentException("Общее количество минут не может быть отрицательным", nameof(totalMinutes));
            }

            int hoursValue = totalMinutes / 60;
            int minutesValue = totalMinutes % 60;

            if (hoursValue > 23)
            {
                hoursValue %= 24;
            }

            this.hours = (byte)hoursValue;
            this.minutes = (byte)minutesValue;
        }

        /// <summary>
        /// Получает или задает часы.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается при значении вне диапазона 0-23.</exception>
        public byte Hours
        {
            get
            {
                return this.hours;
            }

            set
            {
                if (value > 23)
                {
                    throw new ArgumentException("Часы должны быть в диапазоне 0-23", nameof(value));
                }

                this.hours = value;
            }
        }

        /// <summary>
        /// Получает или задает минуты.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается при значении вне диапазона 0-59.</exception>
        public byte Minutes
        {
            get
            {
                return this.minutes;
            }

            set
            {
                if (value > 59)
                {
                    throw new ArgumentException("Минуты должны быть в диапазоне 0-59", nameof(value));
                }

                this.minutes = value;
            }
        }

        /// <summary>
        /// Вычитает указанное количество минут из текущего времени.
        /// </summary>
        /// <param name="minutesToSubtract">Количество минут для вычитания.</param>
        /// <returns>Новый объект Time с результатом вычитания.</returns>
        public Time SubtractMinutes(uint minutesToSubtract)
        {
            int totalMinutes = (this.hours * 60) + this.minutes;
            int resultTotalMinutes = totalMinutes - (int)minutesToSubtract;

            const int MinutesInDay = 1440;

            while (resultTotalMinutes < 0)
            {
                resultTotalMinutes += MinutesInDay;
            }

            return new Time(resultTotalMinutes);
        }

        /// <summary>
        /// Возвращает строковое представление времени в формате HH:MM.
        /// </summary>
        /// <returns>Строка в формате HH:MM.</returns>
        public override string ToString()
        {
            return $"{this.hours:D2}:{this.minutes:D2}";
        }

        /// <summary>
        /// Определяет, равен ли текущий объект другому объекту Time.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если объекты равны; иначе false.</returns>
        public override bool Equals(object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
            {
                return false;
            }

            Time other = (Time)obj;
            return this == other;
        }

        /// <summary>
        /// Унарный оператор обнуления всего времени.
        /// </summary>
        /// <param name="time">Объект Time.</param>
        /// <returns>Новый объект Time со значением 00:00.</returns>
        public static Time operator !(Time time)
        {
            return new Time(0, 0);
        }

        /// <summary>
        /// Унарный оператор обнуления минут.
        /// </summary>
        /// <param name="time">Объект Time.</param>
        /// <returns>Новый объект Time с теми же часами и нулевыми минутами.</returns>
        public static Time operator --(Time time)
        {
            return new Time(time.hours, 0);
        }

        /// <summary>
        /// Неявное приведение к byte (возвращает часы).
        /// </summary>
        /// <param name="time">Объект Time.</param>
        /// <returns>Количество часов.</returns>
        public static implicit operator byte(Time time)
        {
            return time.hours;
        }

        /// <summary>
        /// Явное приведение к bool (проверяет, не равно ли время нулю).
        /// </summary>
        /// <param name="time">Объект Time.</param>
        /// <returns>True, если время не равно 00:00; иначе false.</returns>
        public static explicit operator bool(Time time)
        {
            return time.hours != 0 || time.minutes != 0;
        }

        /// <summary>
        /// Оператор сравнения на равенство.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>True, если объекты равны; иначе false.</returns>
        public static bool operator ==(Time left, Time right)
        {
            if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            {
                return true;
            }

            if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }

            return left.hours == right.hours && left.minutes == right.minutes;
        }

        /// <summary>
        /// Оператор сравнения на неравенство.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>True, если объекты не равны; иначе false.</returns>
        public static bool operator !=(Time left, Time right)
        {
            return !(left == right);
        }
    }
}