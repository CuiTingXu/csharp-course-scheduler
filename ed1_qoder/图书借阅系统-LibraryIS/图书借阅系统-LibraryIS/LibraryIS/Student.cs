using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryIS
{
    internal class Student : Borrower
    {  //属性：学号
        public string StuCode { get; set; }
        //属性：专业
        public string Major { get; set; }
        //方法：构造方法
        public Student()
        {
            StuCode = "";
            Major = "";
            BookNum = Const.Number_Student_Borrow;
        }
        //改写基类中的Register方法，学生注册
        public override bool Register()
        {
            if (!base.Register()) return false;
            if (string.IsNullOrEmpty(StuCode))
            {
                MessageBox.Show("学号不能为空！");
                return false;
            }
            //检查注册的学生是否已经注册——学号是否重复，手机号是否注册
            var students = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
            if (students == null)
            {
                MessageBox.Show("数据库读取失败！\n请重启程序！");
                return false;
            }
            if (students.Count() > 0)
            {
                var stu = students.Find(stu => stu.StuCode == this.StuCode && stu.Valid).ToList();
                if (stu != null && stu.Count > 0)
                {
                    MessageBox.Show("学号已注册！");
                    return false;
                }
                stu = students.Find(stu => stu.CellPhone == this.CellPhone && stu.Valid).ToList();
                if (stu != null && stu.Count > 0)
                {
                    MessageBox.Show("手机号已注册！");
                    return false;
                }
                var teachers = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                if (teachers != null && teachers.Count()> 0)
                {
                    var teacher = teachers.Find(tea => tea.CellPhone == this.CellPhone && tea.Valid).ToList();
                    if (teacher != null && teacher.Count > 0)
                    {
                        MessageBox.Show("手机号已在【教工库】注册！");
                        return false;
                    }
                }
            }
            students.Insert(students.Count(), this);
            MessageBox.Show("学生注册成功！");
            return true;
        }
        //改写基类中的Cancel方法，学生注销
        public override bool Cancel()
        {  //基类中借阅记录查验
            if (!base.Cancel()) return false;
            //学生注销，到数据库中查找当前学生（学号）对应的记录，之后更新
            var stuList = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
            if (stuList == null)
            {
                MessageBox.Show("数据库读取失败！\n请重启程序！");
                return false;
            }
            //姓名与学号必须全部匹配，且注册借阅人有效
            var stu = stuList.Find(stu => stu.StuCode == this.StuCode && stu.Name == this.Name && stu.Valid).ToList();
            if (stu == null || stu.Count == 0)
            {
                MessageBox.Show("借阅人未注册！");
                return false;
            }
            if (stu != null && stu.Count == 1)
            {
                int id = stu[0].ID;
                if (MessageBox.Show("借阅人已找到，ID=【" + id.ToString() + "】\n确认要注销该借阅人？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
                stu[0].Valid = false;
                stuList.Update(id, stu[0]);
            }
            this.Valid = false;
            MessageBox.Show("学生注销成功！");
            return true;
        }
    }

}
