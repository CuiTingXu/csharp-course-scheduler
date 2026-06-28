using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryIS
{
    internal class BorrowRecord
    {  //属性：数据库记录ID
        public int ID { get; set; } = 0;
        //属性： 图书编号
        public string BookCode { get; set; } = string.Empty;
        //属性：借阅人编码。 学生“stu_”开头；教工“teach_”开头。
        public string PersonCode { get; set; } = string.Empty;
        //属性：借阅日期
        public string BorrowDate { get; set; } = string.Empty;
        //属性：归还日期
        public string ReturnDate { get; set; } = string.Empty;
        //方法：构造方法
        public BorrowRecord() { }
    }

}
