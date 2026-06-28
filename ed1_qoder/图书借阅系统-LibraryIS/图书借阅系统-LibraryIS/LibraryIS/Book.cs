using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryIS
{
    internal class Book
    {  //属性：数据库内部ID
        public int ID{ get; set; } = 0;
        //属性：图书编号（图书馆内部管理编码）
        public string BookCode { get; set; } = string.Empty;
        //属性：书名
        public string Title { get; set; } = string.Empty;
        //属性：作者
        public string Author { get; set; } = string.Empty;
        //属性：单价
        public float Price { get; set; } = 0;
        //属性：内容描述
        public string Description { get; set; } = string.Empty;
        //属性：是否可借阅
        public bool IsLocked { get; set; } = false;
        //属性：最近借出日期
        public string BorrowedDate { get; set; } = string.Empty;
        //属性：图书上架日期
        public string CreatedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
        //属性：图书作废日期
        public string CancelDate { get; set; } = string.Empty;
        //方法：构造方法
        public Book() { }
        //方法：新书上架
        public bool NewBookRegister()
        {
            if (string.IsNullOrEmpty(Title)) 
            { 
                MessageBox.Show("书名不能为空！", "警示", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                return false; 
            }
            if (string.IsNullOrEmpty(Author)) 
            { 
                MessageBox.Show("作者不能为空！", "警示", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                return false; 
            }
            if (string.IsNullOrEmpty(BookCode))
            {
                MessageBox.Show("内部编码不能为空！", "警示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //查询书的编码是否在库中有重复
            var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            var selected = books.Find(u => u.BookCode == BookCode).ToList();
            if (selected != null && selected.Count >= 1)
            {
                MessageBox.Show("编号【" + BookCode + "】已在书库中存在！\n书名：《" + selected[0].Title + "》\n作者：" + selected[0].Author);
                return false;
            }
            CreatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            int id;
            if (books.Count() > 0)
                id = books.Max(u => u.ID) + 1;
            else
                id = 1;
            books.Insert(id, this);
            MessageBox.Show($"《{Title}》注册成功！");
            return true;
        }
        //方法：因损坏或丢失等原因，作废
        public bool Retire()
        {
            if (string.IsNullOrEmpty(BookCode))
            {
                MessageBox.Show("必须指定退役书的内部编码！");
                return false;
            }
            var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            var selected = books.Find(u => u.BookCode == BookCode).ToList();
            if (selected == null || selected.Count == 0)
            {
                MessageBox.Show($"在书库中未找到编码为【{BookCode}】的书");
                return false;
            }
            if (!string.IsNullOrEmpty(selected[0].CancelDate))
            {
                MessageBox.Show($"编码为【{BookCode}】的书《{selected[0].Title}》已于“{selected[0].CancelDate}”退役！");
                return false;
            }
            string code = selected[0].BookCode;
            //检查该书是否已经归还
            var br = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            var br_Selected = br.Find(u => u.BookCode == code && string.IsNullOrEmpty(u.ReturnDate)).ToList();
            if (br_Selected != null && br_Selected.Count > 0)
            {
                string personCode = br_Selected[0].PersonCode;
                code = Const.getRoleCode(personCode);
                switch (Const.getRole(personCode))
                {
                    case 1: //教工
                        var teachers = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                        var teach_Selected = teachers.Find(u => u.JobCode == code).ToList();
                        if (teach_Selected != null && teach_Selected.Count > 0)
                        {
                            MessageBox.Show($"编码为【{BookCode}】的书《{selected[0].Title}》已被借阅，尚未归还，不能退役！" + $"\n借阅人是“{teach_Selected[0].Department}”的教工【{teach_Selected[0].Name}】" + $"\n借阅时间：{br_Selected[0].BorrowDate}" + $"\n电话：{teach_Selected[0].CellPhone}");
                            return false;
                        }
                        break;
                    case 2:  //学生
                        var students = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                        var stu_Selected = students.Find(u => u.StuCode == code).ToList();
                        if (stu_Selected != null && stu_Selected.Count > 0)
                        {
                            MessageBox.Show($"编码为【{BookCode}】的书《{selected[0].Title}》已被借阅，尚未归还，不能退役！" + $"\n借阅人是“{stu_Selected[0].Major}”的学生【{stu_Selected[0].Name}】" + $"\n借阅时间：{br_Selected[0].BorrowDate}" + $"\n电话：{stu_Selected[0].CellPhone}");
                            return false;
                        }
                        break;
                    default:  //角色错误
                        MessageBox.Show("没有找到借阅人！\n请联系管理员进行处理！");
                        return false;
                }
            }
            selected[0].CancelDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            books.Update(code, selected[0]);
            //统计该书借阅次数
            if (!selected[0].IsLocked)  //是否是可借阅书籍
            {
                var records = br.Find(u => u.BookCode == code).ToList();
                int countBorrowed = records.Count;
                MessageBox.Show($"编码为【{BookCode}】的书《{selected[0].Title}》已成功退役！\n服务期限：{selected[0].CreatedDate}-{selected[0].CancelDate}\n期间共被借阅【{countBorrowed}】次！\n感谢《{selected[0].Title}》多年真诚付出！");
            }
            else
                MessageBox.Show($"编码为【{BookCode}】的书《{selected[0].Title}》已成功退役！\n服务期限：{selected[0].CreatedDate}-{selected[0].CancelDate}\n感谢《{selected[0].Title}》多年真诚付出！");
            return true;
        }
        //方法：借阅人借阅图书
        public string Lend(Borrower person)
        {
            string result = string.Empty;
            if (person == null || !person.Valid) return result;
            if (person.BookNum <= 0)
            {
                MessageBox.Show($"借阅人【{person.Name}】借阅指标已用完，可借阅量为0！");
                return result;
            }
            if (IsLocked)
            {
                MessageBox.Show("该书不可借阅！");
                return result;
            }
            if (!string.IsNullOrEmpty(BorrowedDate))
            {
                MessageBox.Show("该书已被借阅！");
                return result;
            }
            //填写借阅记录
            BorrowRecord record = new BorrowRecord();
            record.BookCode = BookCode;
            record.PersonCode = Const.getBorrowerCode(person);
            record.BorrowDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var table_BR = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            table_BR.Insert(record);
            //更新数据库中书的状态
            var table_Book = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            var record_Book = table_Book.FindById(ID);
            if (record_Book != null)
            {
                record_Book.BorrowedDate = record.BorrowDate;
                table_Book.Update(record_Book);
            }
            //修改书的借阅状态
            if (string.IsNullOrEmpty(BorrowedDate)) BorrowedDate = record.BorrowDate;
            //修改借阅人的借阅数量
            if (person is Student)  //学生借阅人
            {
                var table_Stu = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                var record_Stu = table_Stu.FindById(person.ID);
                if (record_Stu != null)
                {
                    record_Stu.BookNum--;
                    table_Stu.Update(record_Stu);
                }
            }
            else if (person is Teacher)  //教工借阅人
            {
                var table_Teach = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                var record_Teach = table_Teach.FindById(person.ID);
                if (record_Teach != null)
                {
                    record_Teach.BookNum--;
                    table_Teach.Update(record_Teach);
                }
            }
            person.BookNum--;
            return record.BorrowDate;
        }
        //方法：图书归还
        public bool Return()
        {
            bool result = false;
            //填写归还记录
            var table = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            if (table == null) return result;
            //使用 LINQ 进行多条件查询  
            var query = table.Find(u => u.BookCode == BookCode && string.IsNullOrEmpty(u.ReturnDate)).ToList();
            if (query == null) return result;
            string personCode = "";
            foreach (var record in query)
            {
                personCode = record.PersonCode;
                record.ReturnDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                table.Update(record); //更新数据库记录
            }
            //更新数据库中书的状态
            var table_Book = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            var record_ = table_Book.FindById(ID);
            if (record_ != null)
            {
                record_.BorrowedDate = string.Empty;
                table_Book.Update(record_);
            }
            if (!string.IsNullOrEmpty(BorrowedDate)) BorrowedDate = string.Empty;
            //更新借阅人可借阅书数量
            string code = Const.getRoleCode(personCode);
            switch (Const.getRole(personCode))
            {
                case 1: //教工
                    var table_Teach = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                    var record_Teach = table_Teach.Find(u => u.JobCode == code).ToList();
                    foreach (var record in record_Teach)
                    {
                        record.BookNum = record.BookNum + 1;
                        table_Teach.Update(record);
                    }
                    break;
                case 2:  //学生
                    var table_Stu = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                    var record_Stu = table_Stu.Find(u => u.StuCode == code).ToList();
                    foreach (var record in record_Stu)
                    {
                        record.BookNum = record.BookNum + 1;
                        table_Stu.Update(record);
                    }
                    break;
            }
            return true;
        }
        //方法：通过图书编号获取书名
        public string getTitle()
        {
            string result = string.Empty;
            if (string.IsNullOrEmpty(BookCode))
                MessageBox.Show("缺少书的编号！\n无法获取书名！");
            else
            {
                var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book).FindAll().ToList();
                bool flag = false;
                foreach (var book in books)
                {
                    if (book.BookCode == BookCode)
                    {
                        result = book.Title;
                        Title = book.Title;
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    MessageBox.Show($"在书库中没有编号为“{BookCode}”的书存在！\n请核实编号是否正确！");
                    Title = string.Empty;
                    return string.Empty;
                }
            }
            return result;
        }
    }

}
