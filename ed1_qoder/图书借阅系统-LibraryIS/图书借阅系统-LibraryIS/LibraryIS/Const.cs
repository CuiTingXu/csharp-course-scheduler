using LiteDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryIS
{
    internal class Const
    {  //属性：数据库文件名
        public static readonly string FileName_DataBase = @"library.db";
        //属性：数据库连接 (如果不存在则创建)
        public static LiteDatabase LiteDB = new LiteDatabase(FileName_DataBase);
        //属性：借阅记录表名
        public static readonly string TableName_BorrowRecord = "BorrowRecord";
        //属性：学生表名
        public static readonly string TableName_Student = "Student";
        //属性：教师表名
        public static readonly string TableName_Teacher = "Teacher";
        //属性：图书表名
        public static readonly string TableName_Book = "Book";
        //属性：学生可借阅图书数量
        public static readonly int Number_Student_Borrow = 5;
        //属性：教工可借阅图书数量
        public static readonly int Number_Teacher_Borrow = 8;
        //方法：生成借阅人编码，前缀码——学生:stu_；教工:teach_
        public static string getBorrowerCode(Borrower borrower)
        {
            string code = string.Empty;
            if (borrower != null)
            {
                if (borrower is Student)
                    code = "stu_" + ((Student)borrower).StuCode;
                else if (borrower is Teacher)
                    code = "teach_" + ((Teacher)borrower).JobCode;
            }
            return code;
        }
        //方法：获取借阅人前缀码代表的角色
        public static int getRole(string borrowCode)
        {
            int role = 0;
            if (borrowCode.IndexOf("stu_") >= 0)
                role = 2;
            else if (borrowCode.IndexOf("teach_") >= 0)
                role = 1;
            return role;
        }
        //方法：获取借阅人编码
        public static string getRoleCode(string borrowCode)
        {
            string code = string.Empty;
            if (borrowCode.IndexOf("_") > 0)
                code = borrowCode.Substring(borrowCode.IndexOf("_") + 1);
            return code;
        }
    }

}
