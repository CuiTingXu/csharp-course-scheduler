using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryIS
{
    internal class Teacher : Borrower
    {  //属性：教工号
        public string JobCode { get; set; }
        //属性：教工所在部门
        public string Department { get; set; } = string.Empty;
        //构造方法
        public Teacher()
        {
            JobCode = "";
            BookNum = Const.Number_Teacher_Borrow;
        }
        //改写基类中的Register方法，教工注册
        public override bool Register()
        {  //利用基类中的方法完成注册用户基本信息（用户名+手机号）检查
            if (!base.Register()) return false;
            if (string.IsNullOrEmpty(JobCode))
            {
                MessageBox.Show("教工号不能为空！");
                return false;
            }
            //写入数据库
            var teachList = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
            if (teachList == null)
            {
                MessageBox.Show("数据库读取失败！\n请重启程序！");
                return false;
            }
            //是否有重复记录——教工号，手机号
            var teach = teachList.Find(x=> x.JobCode == this.JobCode && x.Valid);
            if (teach != null && teach.Count() > 0)
            {
                MessageBox.Show("该教工号已注册！");
                return false;
            }
            teach = teachList.Find(x => x.CellPhone == this.CellPhone && x.Valid);
            if (teach != null && teach.Count() > 0)
            {
                MessageBox.Show("该手机号已注册！");
                return false;
            }
            var stuList = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
            var stu = stuList.Find(rec => rec.CellPhone == this.CellPhone && rec.Valid).ToList();
            if (stu != null && stu.Count > 0)
            {
                MessageBox.Show("该手机号已在【学生库】注册！");
                return false;
            }
            teachList.Insert(teachList.Count(), this);
            MessageBox.Show("注册成功！");
            return true;
        }
        //改写基类中的Cancel方法，教工注销
        public override bool Cancel()
        {  //基类中借阅记录查验
            if (!base.Cancel()) return false;
            //教工注销，到数据库中查找当前教师（教工号）对应的记录，之后更新
            var teachList = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
            if (teachList == null)
            {
                MessageBox.Show("数据库读取失败！\n请重启程序！");
                return false;
            }
            //姓名与教工号必须全部匹配，且注册借阅人有效
            var teacher = teachList.Find(tea => tea.JobCode == this.JobCode && tea.Name == this.Name && tea.Valid).ToList();
            if (teacher == null || teacher.Count == 0)
            {
                MessageBox.Show("借阅人未注册！");
                return false;
            }
            if (teacher != null && teacher.Count == 1)
            {
                int id = teacher[0].ID;
                if (MessageBox.Show("借阅人已找到，ID=【" + id.ToString() + "】\n确认要注销该借阅人？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
                teacher[0].Valid = false;
                teachList.Update(id, teacher[0]);
            }
            this.Valid = false;
            MessageBox.Show("教工注销成功！");
            return true;
        }
    }

}
