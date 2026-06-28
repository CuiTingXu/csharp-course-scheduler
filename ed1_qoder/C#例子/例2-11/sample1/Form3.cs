using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace sample1
{
    public partial class Form3 : Form
    {
        private int x = 200, y, num;  // x为字母标签块的横坐标，y为纵坐标，num为字母的ASCII值
        private int count_all = 0;  // 记录敲击键盘的次数，以此计算正确率
        private int score = 0;  // 得分，输入正确时+1
        private int grade = 1; // 级别,初始级别为1，得分每增加10分，级别加1
        Random random = new Random(); // 用于随机产生字母

        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label_Grade.Text = "级别：1级";
            label_Score.Text = "得分：0";
            label_Accuracy.Text = "正确率：";

            timer1.Start(); //启动定时器， 等价于timer1.Enabled = true;
            label_Character.Visible = true;  // 显示字母标签
            num = random.Next('A', 'Z' + 1);  // 随机产生A~Z的字母
            label_Character.Text = ((char)num).ToString();  // 将产生的字母限制在标签上

            this.Focus();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();  // 停止定时器，等价于 timer1.Enable = false;
            label_Character.Visible = false;  // 隐藏字母块
            MessageBox.Show("游戏结束!", "提示");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            label_Character.Visible = false;
            DialogResult dr = MessageBox.Show("确定要退出吗？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.OK)
                Close();

        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            count_all++; // 每次敲击键盘，计数器+1
            if (e.KeyCode.ToString() == label_Character.Text)  // 如果输入正确
            {
                label_Character.Visible = false;
                label_Character.Text = "";

                score++; // 得分+1
                label_Score.Text = "得分：" + score.ToString();

                num = random.Next('A', 'Z' + 1);  // 随机产生下一个字母
                label_Character.Visible = true;  // 显示字母标签
                label_Character.Text = ((char)num).ToString();  // 将产生的字母限制在标签上
                // 字体颜色与底色不能一致
                Color color;
                do
                    color = Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256));
                while (color == Color.Green);
                label_Character.ForeColor = color;
                x = random.Next(label_Character.Width, panel1.Width - label_Character.Width);  // 随机产生横坐标值
                y = 0;  // 纵坐标值设为0，显示在顶部
                label_Character.Location = new Point(x, y); //设置字母块位置
            }

            // 计算正确率
            string t = string.Format("{0,5:P2}", score * 1.0 / count_all);  // 正确率，保留两位小数
            label_Accuracy.Text = "准确率：" + t.ToString();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 计算等级
            if (score >= grade * 10)  // 如果得分超过某个级别对应的分值时
            {
                grade++; // 级别+1
                timer1.Interval = 100 / grade; //通过更改定时器时间间隔来提升游戏难度
                label_Grade.Text = "级别：第" + grade.ToString() + "级";
            }
            if (grade > 100)  // 如果超过100级, 则定时器时间间隔小于1，这是不允许的
            {
                timer1.Enabled = false;
                MessageBox.Show("恭喜公关！");
            }
            y += 5;// 控制字母块下落的速度
            if (y > panel1.Location.Y - label_Character.Height)  // 如果字母标签块超出了游戏区域，则游戏结束
            {
                timer1.Enabled = false;
                MessageBox.Show("游戏结束！\n得分：" + score.ToString());
                y -= 5; // 回退到原先位置，以免溢出游戏区域
            }
            label_Character.Location = new Point(x, y);

        }
    }
}
