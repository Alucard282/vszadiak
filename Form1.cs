using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Reflection.Emit;
using System.Security.Cryptography;

namespace WindowsFormsgoroscop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DateTime dtCurrent = DateTime.Now;
            CurntDate.Text = $"{dtCurrent.ToLongDateString()} {dtCurrent.ToShortDateString()} {dtCurrent.ToShortTimeString()}";
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            DateTime dtBirth = BirhDay.Value.Date;
            DateTime dtCurrent = DateTime.Today;

            if (dtBirth > dtCurrent )
            {
                MessageBox.Show("Неверная дата рождения","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(dtBirth.DayOfWeek);
            dayOfWeek = char.ToUpper(dayOfWeek[0]) + dayOfWeek.Substring(1);

            string leapText = DateTime.IsLeapYear(dtBirth.Year) ? " високосный" : " не високосный";

            int totalDays = (dtCurrent - dtBirth).Days;

            string birthdayComparison;
            int birthDay = (dtBirth.Month == 2 && dtBirth.Day == 29 && !DateTime.IsLeapYear(dtCurrent.Year)) ? 28 : dtBirth.Day;
            DateTime birthdayThisYear = new DateTime(dtCurrent.Year, dtBirth.Month, birthDay);

            if (birthdayThisYear == dtCurrent)
            {
                birthdayComparison = " 🎉Сегодня ваш день рождения🎉";
            }
            else if (birthdayThisYear > dtCurrent)
            {
                int daysLeft = (birthdayThisYear - dtCurrent).Days;
                birthdayComparison = $" до следующего дня рождения осталось дней: {daysLeft}";
            }
            else
            {
                int daysPassed = (dtCurrent - birthdayThisYear).Days;
                birthdayComparison = $" с прошедшего дня рождения прошло дней: {daysPassed}";
            }
            int year = dtCurrent.Year - dtBirth.Year;
            int month = dtCurrent.Month - dtBirth.Month;
            int day = dtCurrent.Day - dtBirth.Day;

            if (day < 0)
            {
                month--;
                DateTime prevMonth = dtCurrent.AddMonths(-1);
                totalDays += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
            }
            if(month<0)
            {
                year--;
                month += 12;
            }

            string zodiacName = GetZodiacSign(dtBirth, out string zodiacDescription);

            textBox1.Text = $" День недели рождения: {dayOfWeek}\n" +
                          $" Год рождения ({dtBirth.Year}): {leapText}\n" +
                          $" Всего прожито дней: {totalDays}\n" +
                          $" {birthdayComparison}\n" +
                          $" Возраст: {year} лет, {month} мес., {day} дн.\n\n" +
                          $" Знак Зодиака: {zodiacName}\n" +
                          $" Характеристика: {zodiacDescription}";
        }

        private string GetZodiacSign(DateTime date, out string description)
        {
            int d = date.Day;
            int m = date.Month;
            string pathCurDir = Environment.CurrentDirectory + @"\images\";
            string pathPhotoCapricorn = pathCurDir + "Capricorn" + ".jpg";
            string pathPhotoAries = pathCurDir + "Aries" + ".jpg";
            string pathPhotoLeo = pathCurDir + "Leo" + ".png";
            string pathPhotoVirgo = pathCurDir + "Virgo" + ".png";
            string pathPhotoTaurus = pathCurDir + "Taurus" + ".jpg";
            string pathPhotoGemini = pathCurDir + "Gemini" + ".png";
            string pathPhotoCancer = pathCurDir + "Cancer" + ".jpg";
            string pathPhotoLibra = pathCurDir + "Libra" + ".png";
            string pathPhotoScorpio = pathCurDir + "Scorpio" + ".png";
            string pathPhotoAquarius = pathCurDir + "Aquarius" + ".png";
            string pathPhotoPisces = pathCurDir + "Pisces" + ".jpg";
            string pathPhotoSagittarius = pathCurDir + "Sagittarius" + ".jpg";

            if ((m == 3 && d >= 21) || (m == 4 && d <= 20))
            {
                description = " Энергичный, решительный, прирожденный лидер.";
                pictureBoxZodiak.Load(pathPhotoAries);
                return " Овен";
            }
            if ((m == 4 && d >= 21) || (m == 5 && d <= 21))
            {
                description = " Надежный, терпеливый, ценит комфорт и стабильность.";
                pictureBoxZodiak.Load(pathPhotoTaurus);
                return " Телец";
            }
            if ((m == 5 && d >= 22) || (m == 6 && d <= 21))
            {
                description = " Общительный, любознательный, легко адаптируется.";
                pictureBoxZodiak.Load(pathPhotoGemini);
                return " Близнецы";
            }
            if ((m == 6 && d >= 22) || (m == 7 && d <= 22))
            {
                description = " Чувствительный, заботливый, обладает развитой интуицией.";
                pictureBoxZodiak.Load(pathPhotoCancer);
                return " Рак";
            }
            if ((m == 7 && d >= 23) || (m == 8 && d <= 21))
            {
                description = " Харизматичный, великодушный, любит быть в центре внимания.";
                pictureBoxZodiak.Load(pathPhotoLeo);
                return " Лев";
            }
            if ((m == 8 && d >= 22) || (m == 9 && d <= 23))
            {
                description = " Внимательный к деталям, практичный, трудолюбивый.";
                pictureBoxZodiak.Load(pathPhotoVirgo);
                return " Дева";
            }
            if ((m == 9 && d >= 24) || (m == 10 && d <= 23))
            {
                description = " Дипломатичный, стремится к гармонии и справедливости.";
                pictureBoxZodiak.Load(pathPhotoLibra);
                return " Весы";
            }
            if ((m == 10 && d >= 24) || (m == 11 && d <= 22))
            {
                description = " Страстный, проницательный, обладает сильной волей.";
                pictureBoxZodiak.Load(pathPhotoScorpio);
                return " Скорпион";
            }
            if ((m == 11 && d >= 23) || (m == 12 && d <= 22))
            {
                description = " Оптимистичный, свободолюбивый, любит приключения.";
                pictureBoxZodiak.Load(pathPhotoSagittarius);
                return " Стрелец";
            }
            if ((m == 12 && d >= 23) || (m == 1 && d <= 20))
            {
                description = " Целеустремленный, дисциплинированный, ответственный.";
                pictureBoxZodiak.Load(pathPhotoCapricorn);
                return " Козерог";
            }
            if ((m == 1 && d >= 21) || (m == 2 && d <= 19))
            {
                description = " Оригинальный, независимый, гуманный изобретатель.";
                pictureBoxZodiak.Load(pathPhotoAquarius);
                return " Водолей";
            }

            description = " Мечтательный, творческий, чуткий и отзывчивый.";
            pictureBoxZodiak.Load(pathPhotoPisces);
            return " Рыбы";
        }
    }
}
