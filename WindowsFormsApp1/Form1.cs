using System;
using System.Windows.Forms;
namespace proekt2_tekutova_isp_231
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string day = textBox2.Text;
            if (name == "" || day == "")
            {
                label4.Text = "Напиши имя и день недели!";
                return;
            }
            string wish = "";
            if (day.ToLower() == "понедельник")
            {
                string[] wishes = {
                    $"{name}, пусть неделя начнется хорошо!",
                    $"{name}, сил тебе",
                    $"{name}, начни уже с понедельника!!!"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else if (day.ToLower() == "вторник")
            {
                string[] wishes = {
                    $"{name}, вторник создан для новых идей!",
                    $"{name}, все твои решения сегодня пойдут на пользу",
                    $"{name}, избегай неприятных людей и событий"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else if (day.ToLower() == "среда")
            {
                string[] wishes = {
                    $"{name}, время действовать!",
                    $"{name}, сегодня будет интересный день!",
                    $"{name}, жди приятных сюрпризов)"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else if (day.ToLower() == "четверг")
            {
                string[] wishes = {
                    $"{name}, этот четверг принесет удачу!",
                    $"{name}, скоро выходные, держись родной!",
                    $"{name}, сегодня все будет супер!"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else if (day.ToLower() == "пятница")
            {
                string[] wishes = {
                    $"{name}, ура, пятница! Повод встретиться любимыми людьми!",
                    $"{name}, сегодня твой самый лучший день!",
                    $"{name}, день обещает быть интересным!"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else if (day.ToLower() == "суббота")
            {
                string[] wishes = {
                    $"{name}, в субботу лучше отдохнуть и порелаксировать!",
                    $"{name}, наслаждайся выходным, ты отлично поработал за неделю!",
                    $"{name}, посвяти день себе!"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else if (day.ToLower() == "воскресенье")
            {
                string[] wishes = {
                    $"{name}, готовься к новой неделе",
                    $"{name}, отдохни как следует!",
                    $"{name}, попробуй не думать о проблемах"
                };
                Random rnd = new Random();
                wish = wishes[rnd.Next(0, 3)];
            }
            else
            {
                wish = "Напиши правильный день недели";
            }
            label4.Text = wish;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            label4.Text = "Вселенная предсказывает...";
        }

    }
}