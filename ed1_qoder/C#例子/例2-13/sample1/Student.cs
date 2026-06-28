using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace sample1
{
    class Student
    {
        string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        string _sex; // 性别

        public string Sex
        {
            get { return _sex; }
            set { _sex = value; }
        }

        int _age; // 年龄

        public int Age
        {
            get { return _age; }
            set { _age = value; }
        }

        string _people; // 民族 请自行封装

        public string People
        {
            get { return _people; }
            set { _people = value; }
        }

        string _cellphone; // 手机号 请自行封装

        public string Cellphone
        {
            get { return _cellphone; }
            set { _cellphone = value; }
        }

        string _description; // 个人描述 请自行封装

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

    }
}
