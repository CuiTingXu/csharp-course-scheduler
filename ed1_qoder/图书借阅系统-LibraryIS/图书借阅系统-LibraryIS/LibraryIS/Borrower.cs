using LiteDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryIS
{
    internal class Borrower
    {  //属性：数据库唯一标识ID
        public int ID{ get; set; }
        //属性：姓名，可读可写
        public string Name { get; set; } = string.Empty;
        //属性：手机号码，默认值 -1
        public string CellPhone { get; set; } = "-1";
        //属性： 借阅人是否有效
        public bool Valid { get; set; } = true;
        //属性： 可借阅书的数量
        public int BookNum { get; set; } = 0;
        //方法：借书
        public string Borrow(Book book)
        {
            string result = book.Lend(this);
            return result;
        }
        //方法：构造方法 
        public Borrower() { }
        //方法：还书
        public bool Return(Book book)
        {
            bool result = book.Return();
            if (result) BookNum++;
            return result;
        }
        //方法：借阅人注册
        public virtual bool Register()
        {
            if (string.IsNullOrEmpty(Name))
            {
                MessageBox.Show("用户名不能为空！");
                return false;
            }
            if (string.IsNullOrEmpty(CellPhone))
            {
                MessageBox.Show("联系方式不能为空！");
                return false;
            }
            return true;
        }
        //方法：借阅人注销
        public virtual bool Cancel()
        {  //查阅该用户是否还有借阅的书籍
            var br = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            if (br != null)
            {
                string code = Const.getBorrowerCode(this);
                var br_list = br.Find(u => string.IsNullOrEmpty(u.ReturnDate) && u.PersonCode == code).ToList();
                if (br_list != null && br_list.Count > 0)
                { //按借阅记录中标识的BookCode，逐一从Book表中找到书名
                    List<string> borrowBooks = new List<string>();
                    var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
                    foreach (BorrowRecord item in br_list)
                    {
                        Book book = books.FindById(item.BookCode);
                        if (book != null)
                            borrowBooks.Add("书名：" + book.Title + "——借阅日期：" + item.BorrowDate);
                    }
                    MessageBox.Show("用户【" + this.Name + "】还有本书未归还，不能注销！" + borrowBooks.ToString());
                    return false;
                }
            }
            return true;
        }
        //方法：查询借阅人当前未归还的图书
        public List<Book> QueryBorrowedBook()
        {
            var borrowRecords = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            string personCode = Const.getBorrowerCode(this);
            var br_Selected = borrowRecords.Find(u => u.PersonCode == personCode && string.IsNullOrEmpty(u.ReturnDate)).ToList();
            if (br_Selected == null || br_Selected.Count == 0) { return null; }
            List<Book> borrowedBooks = new List<Book>();
            var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            foreach (BorrowRecord item in br_Selected)
            {
                string id_Book = item.BookCode;
                var query = Query.EQ("BookCode", id_Book);
                var book = books.FindOne(query);
                if (book != null)
                    borrowedBooks.Add(book);
            }
            return borrowedBooks;
        }
        //方法： 查询借阅人借阅的所有书籍
        public List<Book> QueryAllBorrowedBook()
        {
            var borrowRecords = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            string personCode = Const.getBorrowerCode(this);
            var br_Selected = borrowRecords.Find(u => u.PersonCode == personCode).ToList();
            if (br_Selected == null || br_Selected.Count == 0) { return null; }
            List<Book> borrowedBooks = new List<Book>();
            var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            foreach (BorrowRecord item in br_Selected)
            {
                string id_Book = item.BookCode;
                var query = Query.EQ("BookCode", id_Book);
                var book = books.FindOne(query);
                if (book != null)
                    borrowedBooks.Add(book);
            }
            return borrowedBooks;
        }
    }
}
